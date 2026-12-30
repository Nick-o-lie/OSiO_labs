namespace OSiO_9
{
    partial class Form1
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
            tcTabs = new TabControl();
            tabBoot = new TabPage();
            splitBoot = new SplitContainer();
            gridBoot = new DataGridView();
            gridHex = new DataGridView();
            panelBoot = new Panel();
            btnBoot = new Button();
            tabMft = new TabPage();
            gridRecord = new DataGridView();
            gridRuns = new DataGridView();
            panelMft = new Panel();
            lblRecord = new Label();
            numRecord = new NumericUpDown();
            btnRecord = new Button();
            panelTop = new Panel();
            lblDrive = new Label();
            cbDrives = new ComboBox();
            tcTabs.SuspendLayout();
            tabBoot.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitBoot).BeginInit();
            splitBoot.Panel1.SuspendLayout();
            splitBoot.Panel2.SuspendLayout();
            splitBoot.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridBoot).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridHex).BeginInit();
            panelBoot.SuspendLayout();
            tabMft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridRecord).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridRuns).BeginInit();
            panelMft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numRecord).BeginInit();
            panelTop.SuspendLayout();
            SuspendLayout();
            // 
            // tcTabs
            // 
            tcTabs.Controls.Add(tabBoot);
            tcTabs.Controls.Add(tabMft);
            tcTabs.Dock = DockStyle.Fill;
            tcTabs.Location = new Point(0, 36);
            tcTabs.Name = "tcTabs";
            tcTabs.SelectedIndex = 0;
            tcTabs.Size = new Size(1234, 664);
            tcTabs.TabIndex = 1;
            // 
            // tabBoot
            // 
            tabBoot.Controls.Add(splitBoot);
            tabBoot.Controls.Add(panelBoot);
            tabBoot.Location = new Point(4, 24);
            tabBoot.Name = "tabBoot";
            tabBoot.Size = new Size(1226, 636);
            tabBoot.TabIndex = 0;
            tabBoot.Text = "Загрузочный сектор";
            // 
            // splitBoot
            // 
            splitBoot.Dock = DockStyle.Fill;
            splitBoot.Location = new Point(0, 36);
            splitBoot.Name = "splitBoot";
            splitBoot.Panel1.Controls.Add(gridBoot);
            splitBoot.Panel2.Controls.Add(gridHex);
            splitBoot.Size = new Size(1226, 600);
            splitBoot.SplitterDistance = 700;
            splitBoot.TabIndex = 0;
            // 
            // gridBoot
            // 
            gridBoot.AllowUserToAddRows = false;
            gridBoot.AllowUserToDeleteRows = false;
            gridBoot.AllowUserToResizeRows = false;
            gridBoot.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            gridBoot.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridBoot.Dock = DockStyle.Fill;
            gridBoot.Location = new Point(0, 0);
            gridBoot.Name = "gridBoot";
            gridBoot.ReadOnly = true;
            gridBoot.RowHeadersVisible = false;
            gridBoot.Size = new Size(700, 600);
            gridBoot.TabIndex = 0;
            // 
            // gridHex
            // 
            gridHex.AllowUserToAddRows = false;
            gridHex.AllowUserToDeleteRows = false;
            gridHex.AllowUserToResizeRows = false;
            gridHex.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            gridHex.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridHex.Dock = DockStyle.Fill;
            gridHex.Location = new Point(0, 0);
            gridHex.Name = "gridHex";
            gridHex.ReadOnly = true;
            gridHex.RowHeadersVisible = false;
            gridHex.Size = new Size(522, 600);
            gridHex.TabIndex = 0;
            // 
            // panelBoot
            // 
            panelBoot.Controls.Add(btnBoot);
            panelBoot.Dock = DockStyle.Top;
            panelBoot.Location = new Point(0, 0);
            panelBoot.Name = "panelBoot";
            panelBoot.Size = new Size(1226, 36);
            panelBoot.TabIndex = 1;
            // 
            // btnBoot
            // 
            btnBoot.Location = new Point(8, 5);
            btnBoot.Name = "btnBoot";
            btnBoot.Size = new Size(190, 27);
            btnBoot.TabIndex = 0;
            btnBoot.Text = "Читать загрузочный сектор";
            btnBoot.UseVisualStyleBackColor = true;
            btnBoot.Click += btnBoot_Click;
            // 
            // tabMft
            // 
            tabMft.Controls.Add(gridRecord);
            tabMft.Controls.Add(gridRuns);
            tabMft.Controls.Add(panelMft);
            tabMft.Location = new Point(4, 24);
            tabMft.Name = "tabMft";
            tabMft.Size = new Size(1226, 636);
            tabMft.TabIndex = 1;
            tabMft.Text = "Запись MFT";
            // 
            // gridRecord
            // 
            gridRecord.AllowUserToAddRows = false;
            gridRecord.AllowUserToDeleteRows = false;
            gridRecord.AllowUserToResizeRows = false;
            gridRecord.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            gridRecord.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridRecord.Dock = DockStyle.Fill;
            gridRecord.Location = new Point(0, 36);
            gridRecord.Name = "gridRecord";
            gridRecord.ReadOnly = true;
            gridRecord.RowHeadersVisible = false;
            gridRecord.Size = new Size(1226, 380);
            gridRecord.TabIndex = 0;
            // 
            // gridRuns
            // 
            gridRuns.AllowUserToAddRows = false;
            gridRuns.AllowUserToDeleteRows = false;
            gridRuns.AllowUserToResizeRows = false;
            gridRuns.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            gridRuns.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridRuns.Dock = DockStyle.Bottom;
            gridRuns.Location = new Point(0, 416);
            gridRuns.Name = "gridRuns";
            gridRuns.ReadOnly = true;
            gridRuns.RowHeadersVisible = false;
            gridRuns.Size = new Size(1226, 220);
            gridRuns.TabIndex = 1;
            // 
            // panelMft
            // 
            panelMft.Controls.Add(lblRecord);
            panelMft.Controls.Add(numRecord);
            panelMft.Controls.Add(btnRecord);
            panelMft.Dock = DockStyle.Top;
            panelMft.Location = new Point(0, 0);
            panelMft.Name = "panelMft";
            panelMft.Size = new Size(1226, 36);
            panelMft.TabIndex = 2;
            // 
            // lblRecord
            // 
            lblRecord.AutoSize = true;
            lblRecord.Location = new Point(8, 10);
            lblRecord.Name = "lblRecord";
            lblRecord.Size = new Size(110, 15);
            lblRecord.TabIndex = 0;
            lblRecord.Text = "Номер записи MFT:";
            // 
            // numRecord
            // 
            numRecord.Location = new Point(124, 7);
            numRecord.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            numRecord.Name = "numRecord";
            numRecord.Size = new Size(100, 23);
            numRecord.TabIndex = 1;
            // 
            // btnRecord
            // 
            btnRecord.Location = new Point(240, 5);
            btnRecord.Name = "btnRecord";
            btnRecord.Size = new Size(150, 27);
            btnRecord.TabIndex = 2;
            btnRecord.Text = "Читать запись";
            btnRecord.UseVisualStyleBackColor = true;
            btnRecord.Click += btnRecord_Click;
            // 
            // panelTop
            // 
            panelTop.Controls.Add(lblDrive);
            panelTop.Controls.Add(cbDrives);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1234, 36);
            panelTop.TabIndex = 0;
            // 
            // lblDrive
            // 
            lblDrive.AutoSize = true;
            lblDrive.Location = new Point(8, 10);
            lblDrive.Name = "lblDrive";
            lblDrive.Size = new Size(37, 15);
            lblDrive.TabIndex = 0;
            lblDrive.Text = "Диск:";
            // 
            // cbDrives
            // 
            cbDrives.DropDownStyle = ComboBoxStyle.DropDownList;
            cbDrives.Location = new Point(50, 6);
            cbDrives.Name = "cbDrives";
            cbDrives.Size = new Size(60, 23);
            cbDrives.TabIndex = 1;
            cbDrives.SelectedIndexChanged += cbDrives_SelectedIndexChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1234, 700);
            Controls.Add(tcTabs);
            Controls.Add(panelTop);
            Name = "Form1";
            Text = "ПЗ 9 — NTFS";
            FormClosed += Form1_FormClosed;
            tcTabs.ResumeLayout(false);
            tabBoot.ResumeLayout(false);
            splitBoot.Panel1.ResumeLayout(false);
            splitBoot.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitBoot).EndInit();
            splitBoot.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridBoot).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridHex).EndInit();
            panelBoot.ResumeLayout(false);
            tabMft.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridRecord).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridRuns).EndInit();
            panelMft.ResumeLayout(false);
            panelMft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numRecord).EndInit();
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tcTabs;
        private System.Windows.Forms.TabPage tabBoot;
        private System.Windows.Forms.TabPage tabMft;
        private System.Windows.Forms.SplitContainer splitBoot;
        private System.Windows.Forms.DataGridView gridBoot;
        private System.Windows.Forms.DataGridView gridHex;
        private System.Windows.Forms.DataGridView gridRecord;
        private System.Windows.Forms.DataGridView gridRuns;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblDrive;
        private System.Windows.Forms.ComboBox cbDrives;
        private System.Windows.Forms.Panel panelBoot;
        private System.Windows.Forms.Button btnBoot;
        private System.Windows.Forms.Panel panelMft;
        private System.Windows.Forms.Label lblRecord;
        private System.Windows.Forms.NumericUpDown numRecord;
        private System.Windows.Forms.Button btnRecord;
    }
}
