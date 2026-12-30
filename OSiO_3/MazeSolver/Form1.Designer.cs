namespace MazeSolver
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private DoubleBufferedPanel _mazePanel;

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
            _mazePanel = new DoubleBufferedPanel();
            _btnGenerate = new Button();
            _btnSolve = new Button();
            SuspendLayout();
            // 
            // _mazePanel
            // 
            _mazePanel.BackColor = Color.White;
            _mazePanel.BorderStyle = BorderStyle.FixedSingle;
            _mazePanel.Location = new Point(10, 50);
            _mazePanel.Name = "_mazePanel";
            _mazePanel.Size = new Size(600, 450);
            _mazePanel.TabIndex = 0;
            _mazePanel.Paint += MazePanel_Paint;
            // 
            // _btnGenerate
            // 
            _btnGenerate.Location = new Point(10, 10);
            _btnGenerate.Name = "_btnGenerate";
            _btnGenerate.Size = new Size(120, 23);
            _btnGenerate.TabIndex = 1;
            _btnGenerate.Text = "Сгенерировать";
            _btnGenerate.UseVisualStyleBackColor = true;
            _btnGenerate.Click += GenerateMaze;
            // 
            // _btnSolve
            // 
            _btnSolve.Location = new Point(140, 10);
            _btnSolve.Name = "_btnSolve";
            _btnSolve.Size = new Size(120, 23);
            _btnSolve.TabIndex = 2;
            _btnSolve.Text = "Найти путь";
            _btnSolve.UseVisualStyleBackColor = true;
            _btnSolve.Click += StartSolving;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(621, 509);
            Controls.Add(_btnSolve);
            Controls.Add(_btnGenerate);
            Controls.Add(_mazePanel);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainForm";
            Text = "Лабиринт — Черепашка";
            ResumeLayout(false);
        }

        #endregion

        private Button _btnGenerate;
        private Button _btnSolve;
    }
}
