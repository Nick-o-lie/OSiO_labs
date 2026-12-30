namespace _2
{
    public partial class Form1 : Form
    {

        bool stopThreads = false;
        int count1 = 0;
        int count2 = 0;
        readonly Random random = new();
        readonly System.Windows.Forms.Timer timer;
        readonly Thread thread1, thread2;
        public Form1()
        {
            thread1 = new Thread(new ThreadStart(thread1Work))
            {
                Priority = ThreadPriority.Lowest
            };
            thread2 = new Thread(new ThreadStart(thread2Work))
            {
                Priority = ThreadPriority.Lowest
            };
            timer = new System.Windows.Forms.Timer
            {
                Interval = 1000
            };
            timer.Tick += onTimer;
            timer.Start();
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (thread1.ThreadState != ThreadState.Running)
            {
                thread1.Start();
            }
            ((Button)sender).Enabled = false;
        }
        private void button2_Click(object sender, EventArgs e)
        {
            if (thread2.ThreadState != ThreadState.Running)
            {
                thread2.Start();
            }
            ((Button)sender).Enabled = false;
        }

        private void thread1Work()
        {
            while (!stopThreads)
            {
                int total = 0;
                for (int i = 0; i < 10; i++)
                {
                    total += random.Next();
                }
#pragma warning disable IDE0059 // Ненужное присваивание значения
                int average = total / 10;
#pragma warning restore IDE0059 // Ненужное присваивание значения
                count1++;
            }
        }

        private void thread2Work()
        {
            while (!stopThreads)
            {
                int total = 0;
                for (int i = 0; i < 10; i++)
                {
                    total += random.Next();
                }
#pragma warning disable IDE0059 // Ненужное присваивание значения
                int average = total / 10;
#pragma warning restore IDE0059 // Ненужное присваивание значения
                count2++;
            }
        }

        private void onTimer(object? sender, EventArgs e)
        {
            if (thread1.ThreadState == ThreadState.Running || thread2.ThreadState == ThreadState.Running)
            {
                textBox1.Text = count1.ToString();
                count1 = 0;
                textBox2.Text = count2.ToString();
                count2 = 0;
            }
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            int value = ((TrackBar)sender).Value;
            thread1.Priority = (ThreadPriority)value;
        }

        private void trackBar2_Scroll(object sender, EventArgs e)
        {
            int value = ((TrackBar)sender).Value;
            thread2.Priority = (ThreadPriority)value;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            stopThreads = true;
            while (thread1.ThreadState == ThreadState.Running || thread2.ThreadState == ThreadState.Running)
            {
                Thread.Sleep(100);
            }
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
