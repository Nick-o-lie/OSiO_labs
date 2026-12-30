namespace KeyboardTrainer
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private ComboBox _cmbLevel;
        private ComboBox _cmbAlphabet;
        private TrackBar _tbSpeed;
        private Label _lblErrors;
        private Label _lblScore;
        private Button _btnStart;
        private DoubleBufferedPanel _gamePanel;
        private System.Windows.Forms.Timer _renderTimer;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            _cmbLevel = new ComboBox();
            _cmbAlphabet = new ComboBox();
            _tbSpeed = new TrackBar();
            _lblErrors = new Label();
            _lblScore = new Label();
            _btnStart = new Button();
            _gamePanel = new DoubleBufferedPanel();
            _renderTimer = new System.Windows.Forms.Timer(components);
            panel1 = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)_tbSpeed).BeginInit();
            panel1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // _cmbLevel
            // 
            _cmbLevel.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbLevel.Items.AddRange(new object[] { "Новичок", "Любитель", "Мастер" });
            _cmbLevel.Location = new Point(9, 8);
            _cmbLevel.Name = "_cmbLevel";
            _cmbLevel.Size = new Size(120, 23);
            _cmbLevel.TabIndex = 0;
            _cmbLevel.SelectedIndexChanged += CmbLevel_SelectedIndexChanged;
            _cmbLevel.KeyPress += ComboBox_KeyPress;
            // 
            // _cmbAlphabet
            // 
            _cmbAlphabet.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbAlphabet.Items.AddRange(new object[] { "Латиница", "Кириллица" });
            _cmbAlphabet.Location = new Point(149, 8);
            _cmbAlphabet.Name = "_cmbAlphabet";
            _cmbAlphabet.Size = new Size(120, 23);
            _cmbAlphabet.TabIndex = 1;
            _cmbAlphabet.SelectedIndexChanged += CmbAlphabet_SelectedIndexChanged;
            _cmbAlphabet.KeyPress += ComboBox_KeyPress;
            // 
            // _tbSpeed
            // 
            _tbSpeed.Location = new Point(293, 6);
            _tbSpeed.Minimum = 1;
            _tbSpeed.Name = "_tbSpeed";
            _tbSpeed.Size = new Size(200, 45);
            _tbSpeed.TabIndex = 2;
            _tbSpeed.Value = 3;
            _tbSpeed.ValueChanged += TbSpeed_ValueChanged;
            // 
            // _lblErrors
            // 
            _lblErrors.AutoSize = true;
            _lblErrors.Location = new Point(499, 11);
            _lblErrors.Name = "_lblErrors";
            _lblErrors.Size = new Size(66, 15);
            _lblErrors.TabIndex = 3;
            _lblErrors.Text = "Ошибки: 0";
            // 
            // _lblScore
            // 
            _lblScore.AutoSize = true;
            _lblScore.Location = new Point(595, 11);
            _lblScore.Name = "_lblScore";
            _lblScore.Size = new Size(45, 15);
            _lblScore.TabIndex = 4;
            _lblScore.Text = "Счёт: 0";
            // 
            // _btnStart
            // 
            _btnStart.Location = new Point(658, 7);
            _btnStart.Name = "_btnStart";
            _btnStart.Size = new Size(80, 23);
            _btnStart.TabIndex = 5;
            _btnStart.Text = "Старт";
            _btnStart.Click += BtnStart_Click;
            // 
            // _gamePanel
            // 
            _gamePanel.BackColor = Color.White;
            _gamePanel.BorderStyle = BorderStyle.FixedSingle;
            _gamePanel.Dock = DockStyle.Fill;
            _gamePanel.Location = new Point(3, 50);
            _gamePanel.Name = "_gamePanel";
            _gamePanel.Size = new Size(748, 547);
            _gamePanel.TabIndex = 6;
            _gamePanel.Paint += GamePanel_Paint;
            // 
            // _renderTimer
            // 
            _renderTimer.Interval = 30;
            _renderTimer.Tick += RenderTimer_Tick;
            // 
            // panel1
            // 
            panel1.Controls.Add(_cmbAlphabet);
            panel1.Controls.Add(_cmbLevel);
            panel1.Controls.Add(_tbSpeed);
            panel1.Controls.Add(_btnStart);
            panel1.Controls.Add(_lblErrors);
            panel1.Controls.Add(_lblScore);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(748, 41);
            panel1.TabIndex = 7;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(panel1, 0, 0);
            tableLayoutPanel1.Controls.Add(_gamePanel, 0, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 47F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(754, 600);
            tableLayoutPanel1.TabIndex = 8;
            // 
            // MainForm
            // 
            ClientSize = new Size(754, 600);
            Controls.Add(tableLayoutPanel1);
            KeyPreview = true;
            MinimumSize = new Size(770, 200);
            Name = "MainForm";
            Text = "Клавиатурный тренажёр";
            Load += MainForm_Load;
            KeyPress += MainForm_KeyPress;
            ((System.ComponentModel.ISupportInitialize)_tbSpeed).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }
        private Panel panel1;
        private TableLayoutPanel tableLayoutPanel1;
    }
}