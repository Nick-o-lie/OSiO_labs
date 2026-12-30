using System.Diagnostics;
using ThreadState = System.Threading.ThreadState;

namespace _3
{
    public partial class Form1 : Form
    {
        bool[] threadStop = { false, false, false };
        ManualResetEventSlim[] _pauseEvents = new ManualResetEventSlim[3];
        Thread[] threads = new Thread[3];
        PictureBox[] picturesRight = new PictureBox[3];
        PictureBox[] picturesLeft = new PictureBox[3];
        int[] picturePositionsRight = { 0, 0, 0 };
        int[] picturePositionsLeft = { 0, 0, 0 };
        Thread repaintThread;
        bool stopRepaint = false;
        private readonly object _uiLock = new();
        public Form1()
        {
            InitializeComponent();
            picturesRight[0] = pictureBox1;
            picturesRight[1] = pictureBox2;
            picturesRight[2] = pictureBox3;
            picturesLeft[0] = pictureBox4;
            picturesLeft[1] = pictureBox5;
            picturesLeft[2] = pictureBox6;
            for (int i = 0; i < threads.Length; i++)
            {
                int currentId = i;
                threads[i] = new Thread(() => StartMoving(currentId, picturesRight[currentId], picturesLeft[currentId]))
                {
                    Priority = ThreadPriority.Lowest
                };
                _pauseEvents[i] = new ManualResetEventSlim(true);
            }
            for (int i = 0; i < picturePositionsLeft.Length; i++)
            {
                picturePositionsLeft[i] = panel1.Width;
            }
            repaintThread = new Thread(new ThreadStart(Repaint));
        }

        public void Repaint()
        {
            while (!stopRepaint)
            {
                for (int i = 0; i < picturesRight.Length; i++)
                {
                    this.Invoke(MovePicture, picturesRight[i], picturePositionsRight[i]);
                    this.Invoke(MovePicture, picturesLeft[i], picturePositionsLeft[i]);
                }
                Thread.Sleep(16);
            }
        }

        public void MovePicture(PictureBox picture, int i)
        {
            picture.Location = new Point(i, picture.Location.Y);
        }

        public static void OccupyCoreMicroseconds(double microseconds)
        {
            // ¬ычисление количества тиков остановки
            long ticksToWait = (long)(microseconds * (Stopwatch.Frequency / 1000000.0));
            long startTimestamp = Stopwatch.GetTimestamp();

            while (Stopwatch.GetTimestamp() - startTimestamp < ticksToWait)
            {
                // Thread.SpinWait(1) говорит процессору (через PAUSE)
                // выполнить маленький цикл в основном потоке.
                // ѕри этом поток остаЄтс€ активным и планировщик продолжает работать
                Thread.SpinWait(1);
            }
        }

        public void StartMoving(int threadIndex, PictureBox pictureRight, PictureBox pictureLeft)
        {
            int i = 0;
            while (!threadStop[threadIndex])
            {
                for (; i < panel1.Width; i++)
                {
                    _pauseEvents[threadIndex].Wait();
                    picturePositionsRight[threadIndex] = i;
                    OccupyCoreMicroseconds(1000.0);
                }
                for (; i > -pictureLeft.Width; i--)
                {
                    _pauseEvents[threadIndex].Wait();
                    picturePositionsLeft[threadIndex] = i;
                    OccupyCoreMicroseconds(1000.0);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (threads[0].ThreadState == ThreadState.Unstarted)
            {
                threads[0].Start();
            }
            _pauseEvents[0].Set();
            if (repaintThread.ThreadState == ThreadState.Unstarted)
            {
                repaintThread.Start();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (threads[1].ThreadState == ThreadState.Unstarted)
            {
                threads[1].Start();
            }
            _pauseEvents[1].Set();
            if (repaintThread.ThreadState == ThreadState.Unstarted)
            {
                repaintThread.Start();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (threads[2].ThreadState == ThreadState.Unstarted)
            {
                threads[2].Start();
            }
            _pauseEvents[2].Set();
            if (repaintThread.ThreadState == ThreadState.Unstarted)
            {
                repaintThread.Start();
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            stopRepaint = true;
            for (int i = 0; i < threadStop.Length; i++)
            {
                _pauseEvents[i].Set();
                threadStop[i] = true;
            }
            for (int i = 0; i < threads.Length; i++)
            {
                while (threads[i].ThreadState == ThreadState.Running)
                {
                    Thread.Sleep(100);
                }
            }
            while (repaintThread.ThreadState == ThreadState.Running)
                Thread.Sleep(100);
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            int value = ((TrackBar)sender).Value;
            threads[0].Priority = (ThreadPriority)value;
        }

        private void trackBar2_Scroll(object sender, EventArgs e)
        {
            int value = ((TrackBar)sender).Value;
            threads[1].Priority = (ThreadPriority)value;
        }

        private void trackBar3_Scroll(object sender, EventArgs e)
        {
            int value = ((TrackBar)sender).Value;
            threads[2].Priority = (ThreadPriority)value;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            _pauseEvents[0].Reset();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            _pauseEvents[1].Reset();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            _pauseEvents[2].Reset();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
