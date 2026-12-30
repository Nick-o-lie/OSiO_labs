using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace KeyboardTrainer
{
    public partial class MainForm : Form
    {
        // »„Ó‚ÓÂ ÒÓÒÚÓˇÌËÂ
        private List<FallingLetter> _letters = new List<FallingLetter>();
        private object _lock = new object();
        private volatile bool _gameRunning = false;
        private int _errors = 0;
        private int _score = 0;
        private int _fallSpeed = 3;
        private string _alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private int _maxLetters = 1;
        private readonly Font _letterFont = new Font("Arial", 24, FontStyle.Bold);

        public MainForm()
        {
            InitializeComponent();
        }
        private void MainForm_Load(object sender, EventArgs e)
        {
            _cmbLevel.SelectedIndex = 0;
            _cmbAlphabet.SelectedIndex = 0;
        }

        private void StartGame()
        {
            lock (_lock) { _letters.Clear(); }
            _errors = 0;
            _score = 0;
            _gameRunning = true;
            _btnStart.Enabled = false;
            _renderTimer.Start();

            new Thread(LetterGenerator) { IsBackground = true }.Start();
            new Thread(LetterMover) { IsBackground = true }.Start();
        }

        private void LetterGenerator()
        {
            var rand = new Random();
            while (_gameRunning)
            {
                lock (_lock)
                {
                    if (_letters.Count < _maxLetters)
                    {
                        _letters.Add(new FallingLetter
                        {
                            Character = _alphabet[rand.Next(_alphabet.Length)],
                            X = rand.Next(50, _gamePanel.Width - 50),
                            Y = 0
                        });
                    }
                }
                Thread.Sleep(500);
            }
        }

        private void LetterMover()
        {
            while (_gameRunning)
            {
                lock (_lock)
                {
                    for (int i = _letters.Count - 1; i >= 0; i--)
                    {
                        _letters[i].Y += _fallSpeed;

                        if (_letters[i].Y > _gamePanel.Height)
                        {
                            _letters.RemoveAt(i);
                            _errors++;
                            UpdateLabelsSafe();
                        }
                    }
                }
                Thread.Sleep(50);
            }
        }

        private void GamePanel_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.Clear(Color.White);
            lock (_lock)
            {
                foreach (var letter in _letters)
                {
                    e.Graphics.DrawString(
                        letter.Character.ToString(),
                        _letterFont,
                        Brushes.Black,
                        letter.X, letter.Y);
                }
            }
        }

        private void RenderTimer_Tick(object sender, EventArgs e)
        {
            if (!_gameRunning) return;
            _gamePanel.Invalidate();
        }

        private void MainForm_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!_gameRunning) return;

            char pressed = char.ToUpper(e.KeyChar);
            bool hit = false;

            lock (_lock)
            {
                for (int i = _letters.Count - 1; i >= 0; i--)
                {
                    if (_letters[i].Character == pressed)
                    {
                        _letters.RemoveAt(i);
                        _score++;
                        hit = true;
                        break;
                    }
                }
            }

            if (!hit && char.IsLetter(pressed))
            {
                _errors++;
            }
            UpdateLabelsSafe();
        }

        private void UpdateLabelsSafe()
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke((Action)UpdateLabelsSafe);
                return;
            }
            _lblErrors.Text = $"Œ¯Ë·ÍË: {_errors}";
            _lblScore.Text = $"—˜∏Ú: {_score}";
        }

        // --- Handlers that used to be lambdas in SetupUI ---

        private void BtnStart_Click(object sender, EventArgs e) => StartGame();

        private void CmbLevel_SelectedIndexChanged(object sender, EventArgs e)
        {
            _maxLetters = _cmbLevel.SelectedIndex + 1;
        }

        private void CmbAlphabet_SelectedIndexChanged(object sender, EventArgs e)
        {
            _alphabet = _cmbAlphabet.SelectedIndex == 0
                ? "ABCDEFGHIJKLMNOPQRSTUVWXYZ"
                : "¿¡¬√ƒ≈∆«»… ÀÃÕŒœ–—“”‘’÷◊ÿŸ⁄€‹›ﬁﬂ";
        }

        private void TbSpeed_ValueChanged(object sender, EventArgs e)
        {
            _fallSpeed = _tbSpeed.Value;
        }

        // Shared handler: prevent typing into the combo boxes
        private void ComboBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _gameRunning = false;
            _renderTimer.Stop();
            base.OnFormClosing(e);
        }
    }

    public class FallingLetter
    {
        public char Character { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
    }
}