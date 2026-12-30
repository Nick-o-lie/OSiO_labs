namespace OSiO_8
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
            tabSector = new TabPage();
            gridHex = new DataGridView();
            panelSector = new Panel();
            lblDrive = new Label();
            cbDrives = new ComboBox();
            lblSectorNum = new Label();
            numSector = new NumericUpDown();
            btnSector = new Button();
            tabBPB = new TabPage();
            gridBPB = new DataGridView();
            panelBPB = new Panel();
            btnBR = new Button();
            btnBrCopy = new Button();
            btnFSInfo = new Button();
            tabFAT = new TabPage();
            gridFATChain = new DataGridView();
            panelFATb = new Panel();
            lblChain = new Label();
            numChainCluster = new NumericUpDown();
            btnChain = new Button();
            lblClusterView = new Label();
            numCluster = new NumericUpDown();
            btnCluster = new Button();
            panelFATa = new Panel();
            lblFATEntries = new Label();
            numFATEntries = new NumericUpDown();
            lblFATOffset = new Label();
            numFATOffset = new NumericUpDown();
            btnFATInfo = new Button();
            btnFATEntries = new Button();
            tcTabs.SuspendLayout();
            tabSector.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridHex).BeginInit();
            panelSector.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numSector).BeginInit();
            tabBPB.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridBPB).BeginInit();
            panelBPB.SuspendLayout();
            tabFAT.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridFATChain).BeginInit();
            panelFATb.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numChainCluster).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numCluster).BeginInit();
            panelFATa.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numFATEntries).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numFATOffset).BeginInit();
            SuspendLayout();
            // 
            // tcTabs
            // 
            tcTabs.Controls.Add(tabSector);
            tcTabs.Controls.Add(tabBPB);
            tcTabs.Controls.Add(tabFAT);
            tcTabs.Dock = DockStyle.Fill;
            tcTabs.Location = new Point(0, 0);
            tcTabs.Name = "tcTabs";
            tcTabs.SelectedIndex = 0;
            tcTabs.Size = new Size(1234, 700);
            tcTabs.TabIndex = 0;
            // 
            // tabSector
            // 
            tabSector.Controls.Add(gridHex);
            tabSector.Controls.Add(panelSector);
            tabSector.Location = new Point(4, 24);
            tabSector.Name = "tabSector";
            tabSector.Size = new Size(1226, 672);
            tabSector.TabIndex = 0;
            tabSector.Text = "Чтение сектора";
            // 
            // gridHex
            // 
            gridHex.AllowUserToAddRows = false;
            gridHex.AllowUserToDeleteRows = false;
            gridHex.AllowUserToResizeRows = false;
            gridHex.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            gridHex.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridHex.Dock = DockStyle.Fill;
            gridHex.Location = new Point(0, 36);
            gridHex.Name = "gridHex";
            gridHex.ReadOnly = true;
            gridHex.RowHeadersVisible = false;
            gridHex.Size = new Size(1226, 636);
            gridHex.TabIndex = 0;
            // 
            // panelSector
            // 
            panelSector.Controls.Add(lblDrive);
            panelSector.Controls.Add(cbDrives);
            panelSector.Controls.Add(lblSectorNum);
            panelSector.Controls.Add(numSector);
            panelSector.Controls.Add(btnSector);
            panelSector.Dock = DockStyle.Top;
            panelSector.Location = new Point(0, 0);
            panelSector.Name = "panelSector";
            panelSector.Size = new Size(1226, 36);
            panelSector.TabIndex = 1;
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
            // lblSectorNum
            // 
            lblSectorNum.AutoSize = true;
            lblSectorNum.Location = new Point(124, 10);
            lblSectorNum.Name = "lblSectorNum";
            lblSectorNum.Size = new Size(94, 15);
            lblSectorNum.TabIndex = 2;
            lblSectorNum.Text = "Номер сектора:";
            // 
            // numSector
            // 
            numSector.Location = new Point(232, 7);
            numSector.Maximum = new decimal(new int[] { 999999999, 0, 0, 0 });
            numSector.Name = "numSector";
            numSector.Size = new Size(130, 23);
            numSector.TabIndex = 3;
            // 
            // btnSector
            // 
            btnSector.Location = new Point(374, 5);
            btnSector.Name = "btnSector";
            btnSector.Size = new Size(110, 27);
            btnSector.TabIndex = 4;
            btnSector.Text = "Читать";
            btnSector.UseVisualStyleBackColor = true;
            btnSector.Click += btnSector_Click;
            // 
            // tabBPB
            // 
            tabBPB.Controls.Add(gridBPB);
            tabBPB.Controls.Add(panelBPB);
            tabBPB.Location = new Point(4, 24);
            tabBPB.Name = "tabBPB";
            tabBPB.Size = new Size(1226, 672);
            tabBPB.TabIndex = 1;
            tabBPB.Text = "BR и FSInfo";
            // 
            // gridBPB
            // 
            gridBPB.AllowUserToAddRows = false;
            gridBPB.AllowUserToDeleteRows = false;
            gridBPB.AllowUserToResizeRows = false;
            gridBPB.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            gridBPB.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridBPB.Dock = DockStyle.Fill;
            gridBPB.Location = new Point(0, 36);
            gridBPB.Name = "gridBPB";
            gridBPB.ReadOnly = true;
            gridBPB.RowHeadersVisible = false;
            gridBPB.Size = new Size(1226, 636);
            gridBPB.TabIndex = 0;
            // 
            // panelBPB
            // 
            panelBPB.Controls.Add(btnBR);
            panelBPB.Controls.Add(btnBrCopy);
            panelBPB.Controls.Add(btnFSInfo);
            panelBPB.Dock = DockStyle.Top;
            panelBPB.Location = new Point(0, 0);
            panelBPB.Name = "panelBPB";
            panelBPB.Size = new Size(1226, 36);
            panelBPB.TabIndex = 1;
            // 
            // btnBR
            // 
            btnBR.Location = new Point(8, 5);
            btnBR.Name = "btnBR";
            btnBR.Size = new Size(140, 27);
            btnBR.TabIndex = 0;
            btnBR.Text = "BR (сектор 0)";
            btnBR.UseVisualStyleBackColor = true;
            btnBR.Click += btnBR_Click;
            // 
            // btnBrCopy
            // 
            btnBrCopy.Location = new Point(158, 5);
            btnBrCopy.Name = "btnBrCopy";
            btnBrCopy.Size = new Size(170, 27);
            btnBrCopy.TabIndex = 1;
            btnBrCopy.Text = "Резервная копия BR";
            btnBrCopy.UseVisualStyleBackColor = true;
            btnBrCopy.Click += btnBrCopy_Click;
            // 
            // btnFSInfo
            // 
            btnFSInfo.Location = new Point(338, 5);
            btnFSInfo.Name = "btnFSInfo";
            btnFSInfo.Size = new Size(90, 27);
            btnFSInfo.TabIndex = 2;
            btnFSInfo.Text = "FSInfo";
            btnFSInfo.UseVisualStyleBackColor = true;
            btnFSInfo.Click += btnFSInfo_Click;
            // 
            // tabFAT
            // 
            tabFAT.Controls.Add(gridFATChain);
            tabFAT.Controls.Add(panelFATb);
            tabFAT.Controls.Add(panelFATa);
            tabFAT.Location = new Point(4, 24);
            tabFAT.Name = "tabFAT";
            tabFAT.Size = new Size(1226, 672);
            tabFAT.TabIndex = 2;
            tabFAT.Text = "FAT и кластеры";
            // 
            // gridFATChain
            // 
            gridFATChain.AllowUserToAddRows = false;
            gridFATChain.AllowUserToDeleteRows = false;
            gridFATChain.AllowUserToResizeRows = false;
            gridFATChain.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            gridFATChain.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridFATChain.Dock = DockStyle.Fill;
            gridFATChain.Location = new Point(0, 66);
            gridFATChain.Name = "gridFATChain";
            gridFATChain.ReadOnly = true;
            gridFATChain.RowHeadersVisible = false;
            gridFATChain.Size = new Size(1226, 606);
            gridFATChain.TabIndex = 0;
            // 
            // panelFATb
            // 
            panelFATb.Controls.Add(lblChain);
            panelFATb.Controls.Add(numChainCluster);
            panelFATb.Controls.Add(btnChain);
            panelFATb.Controls.Add(lblClusterView);
            panelFATb.Controls.Add(numCluster);
            panelFATb.Controls.Add(btnCluster);
            panelFATb.Dock = DockStyle.Top;
            panelFATb.Location = new Point(0, 36);
            panelFATb.Name = "panelFATb";
            panelFATb.Size = new Size(1226, 30);
            panelFATb.TabIndex = 2;
            // 
            // lblChain
            // 
            lblChain.AutoSize = true;
            lblChain.Location = new Point(8, 8);
            lblChain.Name = "lblChain";
            lblChain.Size = new Size(138, 15);
            lblChain.TabIndex = 0;
            lblChain.Text = "Первый кластер файла:";
            // 
            // numChainCluster
            // 
            numChainCluster.Location = new Point(152, 4);
            numChainCluster.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numChainCluster.Name = "numChainCluster";
            numChainCluster.Size = new Size(90, 23);
            numChainCluster.TabIndex = 1;
            // 
            // btnChain
            // 
            btnChain.Location = new Point(252, 2);
            btnChain.Name = "btnChain";
            btnChain.Size = new Size(160, 27);
            btnChain.TabIndex = 2;
            btnChain.Text = "Цепочка кластеров";
            btnChain.UseVisualStyleBackColor = true;
            btnChain.Click += btnChain_Click;
            // 
            // lblClusterView
            // 
            lblClusterView.AutoSize = true;
            lblClusterView.Location = new Point(430, 8);
            lblClusterView.Name = "lblClusterView";
            lblClusterView.Size = new Size(201, 15);
            lblClusterView.TabIndex = 3;
            lblClusterView.Text = "Кластер (для просмотра секторов):";
            // 
            // numCluster
            // 
            numCluster.Location = new Point(637, 4);
            numCluster.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numCluster.Name = "numCluster";
            numCluster.Size = new Size(90, 23);
            numCluster.TabIndex = 4;
            // 
            // btnCluster
            // 
            btnCluster.Location = new Point(737, 2);
            btnCluster.Name = "btnCluster";
            btnCluster.Size = new Size(150, 27);
            btnCluster.TabIndex = 5;
            btnCluster.Text = "Секторы кластера";
            btnCluster.UseVisualStyleBackColor = true;
            btnCluster.Click += btnCluster_Click;
            // 
            // panelFATa
            // 
            panelFATa.Controls.Add(lblFATEntries);
            panelFATa.Controls.Add(numFATEntries);
            panelFATa.Controls.Add(lblFATOffset);
            panelFATa.Controls.Add(numFATOffset);
            panelFATa.Controls.Add(btnFATInfo);
            panelFATa.Controls.Add(btnFATEntries);
            panelFATa.Dock = DockStyle.Top;
            panelFATa.Location = new Point(0, 0);
            panelFATa.Name = "panelFATa";
            panelFATa.Size = new Size(1226, 36);
            panelFATa.TabIndex = 1;
            // 
            // lblFATEntries
            // 
            lblFATEntries.AutoSize = true;
            lblFATEntries.Location = new Point(299, 9);
            lblFATEntries.Name = "lblFATEntries";
            lblFATEntries.Size = new Size(128, 15);
            lblFATEntries.TabIndex = 0;
            lblFATEntries.Text = "Записей FAT показать:";
            // 
            // numFATEntries
            // 
            numFATEntries.Location = new Point(439, 6);
            numFATEntries.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numFATEntries.Name = "numFATEntries";
            numFATEntries.Size = new Size(80, 23);
            numFATEntries.TabIndex = 1;
            numFATEntries.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // lblFATOffset
            // 
            lblFATOffset.AutoSize = true;
            lblFATOffset.Location = new Point(530, 9);
            lblFATOffset.Name = "lblFATOffset";
            lblFATOffset.Size = new Size(127, 15);
            lblFATOffset.TabIndex = 4;
            lblFATOffset.Text = "Начиная от (кластер):";
            // 
            // numFATOffset
            // 
            numFATOffset.Location = new Point(663, 6);
            numFATOffset.Maximum = new decimal(new int[] { 999999999, 0, 0, 0 });
            numFATOffset.Name = "numFATOffset";
            numFATOffset.Size = new Size(80, 23);
            numFATOffset.TabIndex = 5;
            // 
            // btnFATInfo
            // 
            btnFATInfo.Location = new Point(3, 3);
            btnFATInfo.Name = "btnFATInfo";
            btnFATInfo.Size = new Size(160, 27);
            btnFATInfo.TabIndex = 2;
            btnFATInfo.Text = "Информация о FAT";
            btnFATInfo.UseVisualStyleBackColor = true;
            btnFATInfo.Click += btnFATInfo_Click;
            // 
            // btnFATEntries
            // 
            btnFATEntries.Location = new Point(173, 3);
            btnFATEntries.Name = "btnFATEntries";
            btnFATEntries.Size = new Size(120, 27);
            btnFATEntries.TabIndex = 3;
            btnFATEntries.Text = "Записи FAT";
            btnFATEntries.UseVisualStyleBackColor = true;
            btnFATEntries.Click += btnFATEntries_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1234, 700);
            Controls.Add(tcTabs);
            Name = "Form1";
            Text = "ПЗ 8 — FAT32";
            FormClosed += Form1_FormClosed;
            tcTabs.ResumeLayout(false);
            tabSector.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridHex).EndInit();
            panelSector.ResumeLayout(false);
            panelSector.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numSector).EndInit();
            tabBPB.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridBPB).EndInit();
            panelBPB.ResumeLayout(false);
            tabFAT.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridFATChain).EndInit();
            panelFATb.ResumeLayout(false);
            panelFATb.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numChainCluster).EndInit();
            ((System.ComponentModel.ISupportInitialize)numCluster).EndInit();
            panelFATa.ResumeLayout(false);
            panelFATa.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numFATEntries).EndInit();
            ((System.ComponentModel.ISupportInitialize)numFATOffset).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tcTabs;
        private System.Windows.Forms.TabPage tabSector;
        private System.Windows.Forms.TabPage tabBPB;
        private System.Windows.Forms.TabPage tabFAT;
        private System.Windows.Forms.DataGridView gridHex;
        private System.Windows.Forms.DataGridView gridBPB;
        private System.Windows.Forms.DataGridView gridFATChain;
        private System.Windows.Forms.Panel panelSector;
        private System.Windows.Forms.Label lblDrive;
        private System.Windows.Forms.ComboBox cbDrives;
        private System.Windows.Forms.Label lblSectorNum;
        private System.Windows.Forms.NumericUpDown numSector;
        private System.Windows.Forms.Button btnSector;
        private System.Windows.Forms.Panel panelBPB;
        private System.Windows.Forms.Button btnBR;
        private System.Windows.Forms.Button btnBrCopy;
        private System.Windows.Forms.Button btnFSInfo;
        private System.Windows.Forms.Panel panelFATa;
        private System.Windows.Forms.Label lblFATEntries;
        private System.Windows.Forms.NumericUpDown numFATEntries;
        private System.Windows.Forms.Label lblFATOffset;
        private System.Windows.Forms.NumericUpDown numFATOffset;
        private System.Windows.Forms.Button btnFATInfo;
        private System.Windows.Forms.Button btnFATEntries;
        private System.Windows.Forms.Panel panelFATb;
        private System.Windows.Forms.Label lblChain;
        private System.Windows.Forms.NumericUpDown numChainCluster;
        private System.Windows.Forms.Button btnChain;
        private System.Windows.Forms.Label lblClusterView;
        private System.Windows.Forms.NumericUpDown numCluster;
        private System.Windows.Forms.Button btnCluster;
    }
}
