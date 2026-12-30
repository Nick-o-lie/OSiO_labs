namespace MazeSolver
{
    public partial class MainForm : Form
    {
        private const int CellSize = 30;
        private const int Rows = 15;
        private const int Cols = 20;

        private int[,] _maze = new int[Rows, Cols]; // 0 - свободно, 1 - стена, 2 - путь, 3 - старт, 4 - финиш
        private Point _start = new Point(1, 1);
        private Point _finish = new Point(Cols - 2, Rows - 2);
        private volatile bool _solving = false;
        private volatile bool _pauseRequested = false;
        private Thread _solverThread;

        public MainForm()
        {
            InitializeComponent();
            GenerateMaze(this, EventArgs.Empty);
        }

        private void GenerateMaze(object? sender, EventArgs e)
        {
            if (_solving) return;
            var rand = new Random();

            for (int r = 0; r < Rows; r++)
                for (int c = 0; c < Cols; c++)
                    _maze[r, c] = 0;

            // Случайные стены
            for (int r = 0; r < Rows; r++)
                for (int c = 0; c < Cols; c++)
                    if (rand.Next(100) < 25 && !(r == _start.Y && c == _start.X) && !(r == _finish.Y && c == _finish.X))
                        _maze[r, c] = 1;

            _maze[_start.Y, _start.X] = 3;
            _maze[_finish.Y, _finish.X] = 4;

            _mazePanel.Invalidate();
        }

        private void StartSolving(object? sender, EventArgs e)
        {
            if (_solving) return;
            _solving = true;
            _pauseRequested = false;
            _btnSolve.Enabled = false;

            _solverThread = new Thread(SolveMaze) { IsBackground = true };
            _solverThread.Start();
        }

        private void TogglePause(object? sender, EventArgs e)
        {
            if (!_solving) return;
            _pauseRequested = !_pauseRequested;
        }

        // Поиск пути (BFS) в отдельном потоке с визуализацией
        private void SolveMaze()
        {
            var queue = new Queue<Point>();
            var visited = new bool[Rows, Cols];
            var parent = new Point[Rows, Cols];

            queue.Enqueue(_start);
            visited[_start.Y, _start.X] = true;

            bool found = false;
            int[] dx = { -1, 1, 0, 0 };
            int[] dy = { 0, 0, -1, 1 };

            // Показываем стартовую позицию
            _maze[_start.Y, _start.X] = 3;
            SafeInvalidate();
            Thread.Sleep(200);

            while (queue.Count > 0 && !found)
            {
                WaitIfPaused();

                var current = queue.Dequeue();

                // Помечаем текущую клетку как "обрабатываемую" (5)
                // Не трогаем старт и финиш
                if (!(current.X == _start.X && current.Y == _start.Y) &&
                    !(current.X == _finish.X && current.Y == _finish.Y))
                {
                    _maze[current.Y, current.X] = 5; // обрабатывается
                }

                for (int i = 0; i < 4; i++)
                {
                    int nx = current.X + dx[i];
                    int ny = current.Y + dy[i];

                    if (nx >= 0 && nx < Cols && ny >= 0 && ny < Rows &&
                        !visited[ny, nx] && _maze[ny, nx] != 1)
                    {
                        visited[ny, nx] = true;
                        parent[ny, nx] = current;
                        queue.Enqueue(new Point(nx, ny));

                        // Помечаем как "в очереди" (6), если это не финиш
                        if (!(nx == _finish.X && ny == _finish.Y))
                        {
                            _maze[ny, nx] = 6; // в очереди
                        }
                        SafeInvalidate();

                        if (nx == _finish.X && ny == _finish.Y)
                        {
                            found = true;
                            break;
                        }
                    }
                }

                // После обработки помечаем как "посещённую" (2)
                if (!(current.X == _start.X && current.Y == _start.Y) &&
                    !(current.X == _finish.X && current.Y == _finish.Y) &&
                    _maze[current.Y, current.X] == 5)
                {
                    _maze[current.Y, current.X] = 2; // посещена
                    SafeInvalidate();
                }

                Thread.Sleep(30);
            }

            if (found)
            {
                // Сначала отмечаем финиш как достигнутый
                SafeInvalidate();
                Thread.Sleep(300);

                // Восстанавливаем путь
                var path = new List<Point>();
                var step = _finish;
                while (step != _start)
                {
                    path.Add(step);
                    step = parent[step.Y, step.X];
                }
                path.Reverse();

                // Анимируем построение пути
                for (int i = 0; i < path.Count; i++)
                {
                    WaitIfPaused();

                    // Сохраняем номер шага: 10 + i
                    if (!(path[i].X == _finish.X && path[i].Y == _finish.Y))
                    {
                        _maze[path[i].Y, path[i].X] = 10 + i;
                    }
                    SafeInvalidate();
                    Thread.Sleep(60);
                }
            }
            else
            {
                // Путь не найден - мигаем финишем
                for (int i = 0; i < 4; i++)
                {
                    _maze[_finish.Y, _finish.X] = (i % 2 == 0) ? 0 : 4;
                    SafeInvalidate();
                    Thread.Sleep(200);
                }
                _maze[_finish.Y, _finish.X] = 4;
                SafeInvalidate();
            }

            _solving = false;
            _pauseRequested = false;
            _btnSolve.Invoke((Action)(() => _btnSolve.Enabled = true));
        }

        private void WaitIfPaused()
        {
            while (_pauseRequested && _solving)
            {
                Thread.Sleep(50);
            }
        }

        private void SafeInvalidate()
        {
            try
            {
                if (_mazePanel.IsHandleCreated && !_mazePanel.IsDisposed)
                    _mazePanel.Invoke((Action)(() => _mazePanel.Invalidate()));
            }
            catch (ObjectDisposedException) { }
            catch (InvalidOperationException) { }
        }

        private void MazePanel_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            for (int r = 0; r < Rows; r++)
            {
                for (int c = 0; c < Cols; c++)
                {
                    var rect = new Rectangle(c * CellSize, r * CellSize, CellSize, CellSize);
                    Brush brush = Brushes.White;

                    switch (_maze[r, c])
                    {
                        case 1: brush = Brushes.Black; break;             // стена
                        case 2: brush = Brushes.LightGray; break;          // посещена (закрыта)
                        case 3: brush = Brushes.Green; break;              // старт
                        case 4: brush = Brushes.Red; break;                // финиш
                        case 5: brush = Brushes.Orange; break;             // обрабатывается (текущая)
                        case 6: brush = Brushes.Khaki; break;              // в очереди (открыта)
                        default:
                            if (_maze[r, c] >= 10)
                                brush = Brushes.LightBlue;                  // путь
                            break;
                    }

                    g.FillRectangle(brush, rect);
                    g.DrawRectangle(Pens.Gray, rect);

                    if (_maze[r, c] >= 10)
                    {
                        using (var font = new Font("Arial", 8))
                        {
                            g.DrawString((_maze[r, c] - 9).ToString(), font,
                                Brushes.Black, rect.X + 8, rect.Y + 8);
                        }
                    }
                }
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _solving = false;
            _pauseRequested = false;
            base.OnFormClosing(e);
        }
    }
}