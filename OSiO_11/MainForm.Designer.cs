namespace PE11
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.mainMenu = new System.Windows.Forms.MenuStrip();
            this.fileMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.leftPanel = new System.Windows.Forms.Panel();
            this.dosButton = new System.Windows.Forms.Button();
            this.peHeaderButton = new System.Windows.Forms.Button();
            this.optionalHeaderButton = new System.Windows.Forms.Button();
            this.directoriesButton = new System.Windows.Forms.Button();
            this.sectionsButton = new System.Windows.Forms.Button();
            this.sectionTableButton = new System.Windows.Forms.Button();
            this.fileLabel = new System.Windows.Forms.Label();
            this.dataGridView = new System.Windows.Forms.DataGridView();
            this.mainMenu.SuspendLayout();
            this.leftPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // mainMenu
            // 
            this.mainMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileMenuItem,
            this.helpMenuItem});
            this.mainMenu.Location = new System.Drawing.Point(0, 0);
            this.mainMenu.Name = "mainMenu";
            this.mainMenu.Size = new System.Drawing.Size(984, 24);
            this.mainMenu.TabIndex = 0;
            this.mainMenu.Text = "mainMenu";
            // 
            // fileMenuItem
            // 
            this.fileMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.openMenuItem,
            this.exitMenuItem});
            this.fileMenuItem.Name = "fileMenuItem";
            this.fileMenuItem.Size = new System.Drawing.Size(48, 20);
            this.fileMenuItem.Text = "Файл";
            // 
            // openMenuItem
            // 
            this.openMenuItem.Name = "openMenuItem";
            this.openMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O)));
            this.openMenuItem.Size = new System.Drawing.Size(172, 22);
            this.openMenuItem.Text = "Открыть...";
            this.openMenuItem.Click += new System.EventHandler(this.openMenuItem_Click);
            // 
            // exitMenuItem
            // 
            this.exitMenuItem.Name = "exitMenuItem";
            this.exitMenuItem.Size = new System.Drawing.Size(172, 22);
            this.exitMenuItem.Text = "Выход";
            this.exitMenuItem.Click += new System.EventHandler(this.exitMenuItem_Click);
            // 
            // helpMenuItem
            // 
            this.helpMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.aboutMenuItem});
            this.helpMenuItem.Name = "helpMenuItem";
            this.helpMenuItem.Size = new System.Drawing.Size(65, 20);
            this.helpMenuItem.Text = "Справка";
            // 
            // aboutMenuItem
            // 
            this.aboutMenuItem.Name = "aboutMenuItem";
            this.aboutMenuItem.Size = new System.Drawing.Size(149, 22);
            this.aboutMenuItem.Text = "О программе";
            this.aboutMenuItem.Click += new System.EventHandler(this.aboutMenuItem_Click);
            // 
            // openFileDialog
            // 
            this.openFileDialog.Filter = "Все файлы (*.*)|*.*|Исполняемые файлы (*.exe;*.dll)|*.exe;*.dll";
            this.openFileDialog.Title = "Выбор файла для анализа";
            // 
            // leftPanel
            // 
            this.leftPanel.Controls.Add(this.fileLabel);
            this.leftPanel.Controls.Add(this.sectionTableButton);
            this.leftPanel.Controls.Add(this.sectionsButton);
            this.leftPanel.Controls.Add(this.directoriesButton);
            this.leftPanel.Controls.Add(this.optionalHeaderButton);
            this.leftPanel.Controls.Add(this.peHeaderButton);
            this.leftPanel.Controls.Add(this.dosButton);
            this.leftPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.leftPanel.Location = new System.Drawing.Point(0, 24);
            this.leftPanel.Name = "leftPanel";
            this.leftPanel.Size = new System.Drawing.Size(200, 637);
            this.leftPanel.TabIndex = 1;
            // 
            // dosButton
            // 
            this.dosButton.Location = new System.Drawing.Point(10, 12);
            this.dosButton.Name = "dosButton";
            this.dosButton.Size = new System.Drawing.Size(180, 30);
            this.dosButton.TabIndex = 0;
            this.dosButton.Tag = "0";
            this.dosButton.Text = "DOS-заголовок";
            this.dosButton.UseVisualStyleBackColor = true;
            this.dosButton.Click += new System.EventHandler(this.sheetButton_Click);
            // 
            // peHeaderButton
            // 
            this.peHeaderButton.Location = new System.Drawing.Point(10, 50);
            this.peHeaderButton.Name = "peHeaderButton";
            this.peHeaderButton.Size = new System.Drawing.Size(180, 30);
            this.peHeaderButton.TabIndex = 1;
            this.peHeaderButton.Tag = "1";
            this.peHeaderButton.Text = "Обязательная часть PE";
            this.peHeaderButton.UseVisualStyleBackColor = true;
            this.peHeaderButton.Click += new System.EventHandler(this.sheetButton_Click);
            // 
            // optionalHeaderButton
            // 
            this.optionalHeaderButton.Location = new System.Drawing.Point(10, 88);
            this.optionalHeaderButton.Name = "optionalHeaderButton";
            this.optionalHeaderButton.Size = new System.Drawing.Size(180, 30);
            this.optionalHeaderButton.TabIndex = 2;
            this.optionalHeaderButton.Tag = "2";
            this.optionalHeaderButton.Text = "Опциональная часть PE";
            this.optionalHeaderButton.UseVisualStyleBackColor = true;
            this.optionalHeaderButton.Click += new System.EventHandler(this.sheetButton_Click);
            // 
            // directoriesButton
            // 
            this.directoriesButton.Location = new System.Drawing.Point(10, 126);
            this.directoriesButton.Name = "directoriesButton";
            this.directoriesButton.Size = new System.Drawing.Size(180, 30);
            this.directoriesButton.TabIndex = 3;
            this.directoriesButton.Tag = "3";
            this.directoriesButton.Text = "Каталоги данных";
            this.directoriesButton.UseVisualStyleBackColor = true;
            this.directoriesButton.Click += new System.EventHandler(this.sheetButton_Click);
            // 
            // sectionsButton
            // 
            this.sectionsButton.Location = new System.Drawing.Point(10, 164);
            this.sectionsButton.Name = "sectionsButton";
            this.sectionsButton.Size = new System.Drawing.Size(180, 30);
            this.sectionsButton.TabIndex = 4;
            this.sectionsButton.Tag = "4";
            this.sectionsButton.Text = "Список разделов";
            this.sectionsButton.UseVisualStyleBackColor = true;
            this.sectionsButton.Click += new System.EventHandler(this.sheetButton_Click);
            // 
            // sectionTableButton
            // 
            this.sectionTableButton.Location = new System.Drawing.Point(10, 202);
            this.sectionTableButton.Name = "sectionTableButton";
            this.sectionTableButton.Size = new System.Drawing.Size(180, 30);
            this.sectionTableButton.TabIndex = 5;
            this.sectionTableButton.Tag = "5";
            this.sectionTableButton.Text = "Таблица разделов";
            this.sectionTableButton.UseVisualStyleBackColor = true;
            this.sectionTableButton.Click += new System.EventHandler(this.sheetButton_Click);
            // 
            // fileLabel
            // 
            this.fileLabel.Location = new System.Drawing.Point(10, 246);
            this.fileLabel.Name = "fileLabel";
            this.fileLabel.Size = new System.Drawing.Size(180, 140);
            this.fileLabel.TabIndex = 6;
            this.fileLabel.Text = "Файл не выбран.\r\nВыберите файл в меню «Файл» → «Открыть...» (Ctrl+O).";
            // 
            // dataGridView
            // 
            this.dataGridView.AllowUserToAddRows = false;
            this.dataGridView.AllowUserToDeleteRows = false;
            this.dataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView.Location = new System.Drawing.Point(200, 24);
            this.dataGridView.MultiSelect = false;
            this.dataGridView.Name = "dataGridView";
            this.dataGridView.ReadOnly = true;
            this.dataGridView.RowHeadersVisible = false;
            this.dataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView.Size = new System.Drawing.Size(784, 637);
            this.dataGridView.TabIndex = 2;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 661);
            this.Controls.Add(this.dataGridView);
            this.Controls.Add(this.leftPanel);
            this.Controls.Add(this.mainMenu);
            this.MainMenuStrip = this.mainMenu;
            this.Name = "MainForm";
            this.Text = "Анализатор PE-файлов";
            this.mainMenu.ResumeLayout(false);
            this.mainMenu.PerformLayout();
            this.leftPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip mainMenu;
        private System.Windows.Forms.ToolStripMenuItem fileMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutMenuItem;
        private System.Windows.Forms.OpenFileDialog openFileDialog;
        private System.Windows.Forms.Panel leftPanel;
        private System.Windows.Forms.Button dosButton;
        private System.Windows.Forms.Button peHeaderButton;
        private System.Windows.Forms.Button optionalHeaderButton;
        private System.Windows.Forms.Button directoriesButton;
        private System.Windows.Forms.Button sectionsButton;
        private System.Windows.Forms.Button sectionTableButton;
        private System.Windows.Forms.Label fileLabel;
        private System.Windows.Forms.DataGridView dataGridView;
    }
}
