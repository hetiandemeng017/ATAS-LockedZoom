namespace ATAS_LockZoom_Winform_
{
    partial class Form1
    {
        /// <summary>
        /// 清理资源
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 释放资源
        /// </summary>
        /// <param name="disposing">true 表示释放托管资源</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成代码

        /// <summary>
        /// 初始化界面
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            label1 = new Label();
            txtMultiplier = new TextBox();
            label2 = new Label();
            txtDelay = new TextBox();
            label3 = new Label();
            txtAspect = new TextBox();
            btnStart = new Button();
            btnStop = new Button();
            txtLog = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(35, 34);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(100, 24);
            label1.TabIndex = 0;
            label1.Text = "滚轮倍乘：";
            // 
            // txtMultiplier
            // 
            txtMultiplier.Location = new Point(145, 30);
            txtMultiplier.Margin = new Padding(5, 4, 5, 4);
            txtMultiplier.Name = "txtMultiplier";
            txtMultiplier.Size = new Size(92, 30);
            txtMultiplier.TabIndex = 1;
            txtMultiplier.Text = "2";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(314, 34);
            label2.Margin = new Padding(5, 0, 5, 0);
            label2.Name = "label2";
            label2.Size = new Size(119, 24);
            label2.TabIndex = 2;
            label2.Text = "步间隔(ms)：";
            // 
            // txtDelay
            // 
            txtDelay.Location = new Point(443, 31);
            txtDelay.Margin = new Padding(5, 4, 5, 4);
            txtDelay.Name = "txtDelay";
            txtDelay.Size = new Size(92, 30);
            txtDelay.TabIndex = 3;
            txtDelay.Text = "1";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(585, 34);
            label3.Margin = new Padding(5, 0, 5, 0);
            label3.Name = "label3";
            label3.Size = new Size(169, 24);
            label3.TabIndex = 4;
            label3.Text = "高宽比(Shift更强)：";
            // 
            // txtAspect
            // 
            txtAspect.Location = new Point(764, 31);
            txtAspect.Margin = new Padding(5, 4, 5, 4);
            txtAspect.Name = "txtAspect";
            txtAspect.Size = new Size(92, 30);
            txtAspect.TabIndex = 5;
            txtAspect.Text = "2";
            // 
            // btnStart
            // 
            btnStart.BackColor = Color.LightGreen;
            btnStart.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold);
            btnStart.Location = new Point(898, 25);
            btnStart.Margin = new Padding(5, 4, 5, 4);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(175, 42);
            btnStart.TabIndex = 6;
            btnStart.Text = "开始监听(~+滚轮)";
            btnStart.UseVisualStyleBackColor = false;
            btnStart.Click += btnStart_Click;
            // 
            // btnStop
            // 
            btnStop.BackColor = Color.LightCoral;
            btnStop.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold);
            btnStop.Location = new Point(1083, 24);
            btnStop.Margin = new Padding(5, 4, 5, 4);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(175, 42);
            btnStop.TabIndex = 7;
            btnStop.Text = "停止";
            btnStop.UseVisualStyleBackColor = false;
            btnStop.Click += btnStop_Click;
            // 
            // txtLog
            // 
            txtLog.BackColor = Color.Black;
            txtLog.ForeColor = Color.Lime;
            txtLog.Location = new Point(39, 92);
            txtLog.Margin = new Padding(5, 4, 5, 4);
            txtLog.Multiline = true;
            txtLog.Name = "txtLog";
            txtLog.ReadOnly = true;
            txtLog.ScrollBars = ScrollBars.Vertical;
            txtLog.Size = new Size(1231, 464);
            txtLog.TabIndex = 8;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1320, 593);
            Controls.Add(txtLog);
            Controls.Add(btnStop);
            Controls.Add(btnStart);
            Controls.Add(txtAspect);
            Controls.Add(label3);
            Controls.Add(txtDelay);
            Controls.Add(label2);
            Controls.Add(txtMultiplier);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(5, 4, 5, 4);
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ATAS LockZoom GUI";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtMultiplier;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtDelay;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtAspect;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.TextBox txtLog;
    }
}