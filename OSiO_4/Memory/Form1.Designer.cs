namespace Memory
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            _log = new TextBox();
            _btnSystemInfo = new Button();
            _btnMemoryStatus = new Button();
            _btnVirtualQuery = new Button();
            SuspendLayout();
            // 
            // _log
            // 
            _log.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _log.Font = new Font("Consolas", 9F);
            _log.Location = new Point(10, 50);
            _log.Multiline = true;
            _log.Name = "_log";
            _log.ReadOnly = true;
            _log.ScrollBars = ScrollBars.Vertical;
            _log.Size = new Size(812, 499);
            _log.TabIndex = 0;
            // 
            // _btnSystemInfo
            // 
            _btnSystemInfo.Location = new Point(12, 12);
            _btnSystemInfo.Name = "_btnSystemInfo";
            _btnSystemInfo.Size = new Size(132, 23);
            _btnSystemInfo.TabIndex = 1;
            _btnSystemInfo.Text = "GetSystemInfo";
            _btnSystemInfo.UseVisualStyleBackColor = true;
            _btnSystemInfo.Click += _btnSystemInfo_Click;
            // 
            // _btnMemoryStatus
            // 
            _btnMemoryStatus.Location = new Point(161, 12);
            _btnMemoryStatus.Name = "_btnMemoryStatus";
            _btnMemoryStatus.Size = new Size(132, 23);
            _btnMemoryStatus.TabIndex = 2;
            _btnMemoryStatus.Text = "GlobalMemoryStatus";
            _btnMemoryStatus.UseVisualStyleBackColor = true;
            _btnMemoryStatus.Click += _btnMemoryStatus_Click;
            // 
            // _btnVirtualQuery
            // 
            _btnVirtualQuery.Location = new Point(311, 12);
            _btnVirtualQuery.Name = "_btnVirtualQuery";
            _btnVirtualQuery.Size = new Size(132, 23);
            _btnVirtualQuery.TabIndex = 3;
            _btnVirtualQuery.Text = "VirtualQuery";
            _btnVirtualQuery.UseVisualStyleBackColor = true;
            _btnVirtualQuery.Click += _btnVirtualQuery_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(834, 561);
            Controls.Add(_btnVirtualQuery);
            Controls.Add(_btnMemoryStatus);
            Controls.Add(_btnSystemInfo);
            Controls.Add(_log);
            Name = "MainForm";
            Text = "Работа с памятью (Win32 API)";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox _log;
        private Button _btnSystemInfo;
        private Button _btnMemoryStatus;
        private Button _btnVirtualQuery;
    }
}
