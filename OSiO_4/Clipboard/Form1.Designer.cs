namespace Clipboard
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
            _listFormats = new ListBox();
            _lblCount = new Label();
            _btnRefresh = new Button();
            SuspendLayout();
            // 
            // _listFormats
            // 
            _listFormats.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _listFormats.Font = new Font("Consolas", 10F);
            _listFormats.FormattingEnabled = true;
            _listFormats.ItemHeight = 15;
            _listFormats.Location = new Point(10, 50);
            _listFormats.Name = "_listFormats";
            _listFormats.Size = new Size(562, 394);
            _listFormats.TabIndex = 0;
            // 
            // _lblCount
            // 
            _lblCount.AutoSize = true;
            _lblCount.Location = new Point(10, 15);
            _lblCount.Name = "_lblCount";
            _lblCount.Size = new Size(169, 15);
            _lblCount.TabIndex = 1;
            _lblCount.Text = "Всего форматов доступно: —";
            // 
            // _btnRefresh
            // 
            _btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnRefresh.Location = new Point(452, 12);
            _btnRefresh.Name = "_btnRefresh";
            _btnRefresh.Size = new Size(120, 30);
            _btnRefresh.TabIndex = 2;
            _btnRefresh.Text = "Обновить";
            _btnRefresh.UseVisualStyleBackColor = true;
            _btnRefresh.Click += _btnRefresh_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(584, 461);
            Controls.Add(_btnRefresh);
            Controls.Add(_lblCount);
            Controls.Add(_listFormats);
            Name = "MainForm";
            Text = "Определение форматов буфера обмена";
            Load += MainForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox _listFormats;
        private Label _lblCount;
        private Button _btnRefresh;
    }
}
