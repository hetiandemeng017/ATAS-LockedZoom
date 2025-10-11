using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using InputInterceptorNS;

namespace ATAS_LockZoom_Winform_
{
    public partial class Form1 : Form
    {
        NotifyIcon trayIcon;
        ContextMenuStrip trayMenu;

        // 🔹 配置文件路径
        readonly string configPath = "config.txt";

        // 全局钩子及对象
        const int VK_TILDE = 0xC0; // ~键虚拟码
        const int VK_ESCAPE = 0x1B;
        const int WM_MOUSEWHEEL = 0x020A;
        const int WHEEL_DELTA = 120;

        [StructLayout(LayoutKind.Sequential)] struct POINT { public int X, Y; }
        [StructLayout(LayoutKind.Sequential)]
        struct MSLLHOOKSTRUCT { public POINT pt; public int mouseData, flags, time; public IntPtr dwExtraInfo; }
        [StructLayout(LayoutKind.Sequential)]
        struct MSG { public IntPtr hwnd; public uint message; public IntPtr wParam, lParam; public uint time; public POINT pt; }

        delegate IntPtr MouseProc(int nCode, IntPtr wParam, IntPtr lParam);
        [DllImport("user32.dll")] static extern IntPtr SetWindowsHookEx(int idHook, MouseProc lpfn, IntPtr hMod, uint threadId);
        [DllImport("user32.dll")] static extern bool UnhookWindowsHookEx(IntPtr hhk);
        [DllImport("user32.dll")] static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);
        [DllImport("user32.dll")] static extern short GetAsyncKeyState(int vKey);
        [DllImport("user32.dll")] static extern sbyte GetMessage(out MSG lpMsg, IntPtr hWnd, uint min, uint max);
        [DllImport("kernel32.dll")] static extern IntPtr GetModuleHandle(string lpModuleName);

        IntPtr hook = IntPtr.Zero;
        MouseProc proc;
        KeyboardHook keyboard;
        MouseHook mouse;

        bool oneDown = false;
        int scrollSum = 0;
        Thread keyThread;
        Thread msgThread;
        volatile bool running = false;

        // 动态参数
        static double SCROLL_MULTIPLIER = 2;
        static int STEP_DELAY_MS = 1;
        static double ASPECT_RATIO = 2;

        public Form1()
        {
            InitializeComponent();

            // 初始化托盘菜单
            trayMenu = new ContextMenuStrip();
            trayMenu.Items.Add("显示窗口", null, (s, e) => RestoreFromTray());
            trayMenu.Items.Add("退出程序", null, (s, e) => Application.Exit());

            // 初始化托盘图标
            trayIcon = new NotifyIcon();
            trayIcon.Text = "ATAS LockZoom";
            trayIcon.Icon = new Icon("icon.ico"); //trayIcon.Icon = SystemIcons.Application;  // 你也可以换成自己的 .ico 文件
            trayIcon.ContextMenuStrip = trayMenu;
            trayIcon.Visible = false;
            trayIcon.DoubleClick += (s, e) => RestoreFromTray();

            // 监听窗口最小化事件
            this.Resize += Form1_Resize;


            // ✅ 启动时读取上次保存的配置
            LoadConfig();

            // ✅ 实时保存每次修改
            txtMultiplier.TextChanged += (s, e) => SaveConfig();
            txtDelay.TextChanged += (s, e) => SaveConfig();
            txtAspect.TextChanged += (s, e) => SaveConfig();
        }
        void HideToTray()
        {
            this.Hide();
            this.ShowInTaskbar = false;
            trayIcon.Visible = true;
            Log("🟡 已最小化到系统托盘。");
        }

        void RestoreFromTray()
        {
            this.Show();
            this.WindowState = FormWindowState.Normal;
            this.ShowInTaskbar = true;
            trayIcon.Visible = false;
            this.BringToFront();
        }
        private void Form1_Resize(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Minimized)
            {
                HideToTray();
            }
        }


        private void btnStart_Click(object sender, EventArgs e)
        {
            if (running) return;

            if (!double.TryParse(txtMultiplier.Text, out double multiplier)) multiplier = 2;
            if (!int.TryParse(txtDelay.Text, out int delay)) delay = 1;
            if (!double.TryParse(txtAspect.Text, out double aspect)) aspect = 2;

            SCROLL_MULTIPLIER = multiplier;
            STEP_DELAY_MS = delay;
            ASPECT_RATIO = aspect;

            try
            {
                InputInterceptor.Initialize();
                keyboard = new KeyboardHook();
                mouse = new MouseHook();
                proc = HookCallback;
                hook = SetWindowsHookEx(14, proc, GetModuleHandle(null), 0);
                running = true;

                keyThread = new Thread(KeyPoller) { IsBackground = true };
                keyThread.Start();

                msgThread = new Thread(() =>
                {
                    MSG msg;
                    while (running && GetMessage(out msg, IntPtr.Zero, 0, 0) != 0) { }
                })
                { IsBackground = true };
                msgThread.Start();

                Log($"✅ 监听启动成功（倍乘={multiplier}, 延迟={delay}, 高宽比={aspect}）");
                HideToTray(); // 启动后自动隐藏到托盘
            }
            catch (Exception ex)
            {
                Log($"❌ 启动失败: {ex.Message}");
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            Cleanup();
        }

        void Cleanup()
        {
            if (!running) return;
            running = false;

            try
            {
                if (hook != IntPtr.Zero) UnhookWindowsHookEx(hook);
                InputInterceptor.Dispose();
                hook = IntPtr.Zero;
            }
            catch { }

            Log("🟥 已停止监听。");
        }

        IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0 && wParam.ToInt32() == WM_MOUSEWHEEL && oneDown)
            {
                var data = Marshal.PtrToStructure<MSLLHOOKSTRUCT>(lParam);
                short delta = (short)((data.mouseData >> 16) & 0xFFFF);
                scrollSum += delta;
                return (IntPtr)1; // 屏蔽原始滚轮
            }
            return CallNextHookEx(hook, nCode, wParam, lParam);
        }

        void KeyPoller()
        {
            bool prev = false;
            while (running)
            {
                bool cur = (GetAsyncKeyState(VK_TILDE) & 0x8000) != 0;
                if ((GetAsyncKeyState(VK_ESCAPE) & 0x8000) != 0) Cleanup();

                if (cur && !prev) { oneDown = true; scrollSum = 0; }
                else if (!cur && prev)
                {
                    oneDown = false;
                    int total = scrollSum;
                    if (total != 0) new Thread(() => Release(total)).Start();
                }
                prev = cur;
                Thread.Sleep(5);
            }
        }

        void Release(int total)
        {
            int baseSteps = (int)Math.Round(Math.Abs(total) / (double)WHEEL_DELTA);
            if (baseSteps <= 0) return;

            bool up = total > 0;
            int stepsCtrl = Math.Max(1, (int)Math.Round(baseSteps * SCROLL_MULTIPLIER));
            int stepsShift = Math.Max(1, (int)Math.Round(baseSteps * SCROLL_MULTIPLIER * ASPECT_RATIO));
            int totalSteps = Math.Max(stepsCtrl, stepsShift);
            short oneNotch = 1;
            bool useCtrl = true;

            Log($"交替执行: Ctrl={stepsCtrl}, Shift={stepsShift}");

            for (int i = 0; i < totalSteps; i++)
            {
                if (useCtrl && i < stepsCtrl)
                {
                    keyboard.SimulateKeyUp(KeyCode.LeftShift);
                    keyboard.SimulateKeyDown(KeyCode.Control);
                    if (up) mouse.SimulateScrollUp(oneNotch);
                    else mouse.SimulateScrollDown(oneNotch);
                }
                else if (!useCtrl && i < stepsShift)
                {
                    keyboard.SimulateKeyUp(KeyCode.Control);
                    keyboard.SimulateKeyDown(KeyCode.LeftShift);
                    if (up) mouse.SimulateScrollUp(oneNotch);
                    else mouse.SimulateScrollDown(oneNotch);
                }
                if (STEP_DELAY_MS > 0) Thread.Sleep(STEP_DELAY_MS);
                useCtrl = !useCtrl;
            }

            keyboard.SimulateKeyUp(KeyCode.Control);
            keyboard.SimulateKeyUp(KeyCode.LeftShift);
            Log($"完成 {(up ? "↑" : "↓")} 滚动 {totalSteps} 轮");
        }

        void Log(string msg)
        {
            if (txtLog.InvokeRequired)
            {
                txtLog.Invoke(new Action(() => Log(msg)));
                return;
            }
            txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {msg}\r\n");
        }

        // ✅ 配置保存与读取
        void LoadConfig()
        {
            try
            {
                if (!File.Exists(configPath)) return;
                foreach (var line in File.ReadAllLines(configPath))
                {
                    var parts = line.Split('=', StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length != 2) continue;
                    string key = parts[0].Trim(), val = parts[1].Trim();
                    if (key.Equals("SCROLL_MULTIPLIER", StringComparison.OrdinalIgnoreCase))
                        txtMultiplier.Text = val;
                    else if (key.Equals("STEP_DELAY_MS", StringComparison.OrdinalIgnoreCase))
                        txtDelay.Text = val;
                    else if (key.Equals("ASPECT_RATIO", StringComparison.OrdinalIgnoreCase))
                        txtAspect.Text = val;
                }
                Log("✅ 已读取上次参数。");
            }
            catch (Exception ex)
            {
                Log("⚠️ 读取配置失败: " + ex.Message);
            }
        }

        void SaveConfig()
        {
            try
            {
                string[] lines =
                {
                    $"SCROLL_MULTIPLIER={txtMultiplier.Text}",
                    $"STEP_DELAY_MS={txtDelay.Text}",
                    $"ASPECT_RATIO={txtAspect.Text}"
                };
                File.WriteAllLines(configPath, lines);
                //Log("💾 参数已保存。"); // 静默保存，不打断日志
            }
            catch (Exception ex)
            {
                Log("⚠️ 保存配置失败: " + ex.Message);
            }
        }
    }
}
