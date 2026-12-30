namespace _3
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
            _btnStart = new Button();
            button2 = new Button();
            numericUpDown1 = new NumericUpDown();
            label1 = new Label();
            panel1 = new DoubleBufferedPanel();
            label2 = new Label();
            label3 = new Label();
            passengerNumericUpDown1 = new NumericUpDown();
            passengerNumericUpDown2 = new NumericUpDown();
            trackBar1 = new TrackBar();
            trackBar2 = new TrackBar();
            label4 = new Label();
            label5 = new Label();
            passengerLabel1 = new Label();
            passengerLabel2 = new Label();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)passengerNumericUpDown1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)passengerNumericUpDown2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBar1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBar2).BeginInit();
            SuspendLayout();
            // 
            // _btnStart
            // 
            _btnStart.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            _btnStart.Location = new Point(596, 224);
            _btnStart.Name = "_btnStart";
            _btnStart.Size = new Size(75, 23);
            _btnStart.TabIndex = 3;
            _btnStart.Text = "Start";
            _btnStart.UseVisualStyleBackColor = true;
            _btnStart.Click += _btnStart_Click;
            // 
            // button2
            // 
            button2.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button2.Location = new Point(677, 224);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 4;
            button2.Text = "Finish";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // numericUpDown1
            // 
            numericUpDown1.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            numericUpDown1.Location = new Point(472, 230);
            numericUpDown1.Maximum = new decimal(new int[] { 60000, 0, 0, 0 });
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(86, 23);
            numericUpDown1.TabIndex = 5;
            numericUpDown1.Value = new decimal(new int[] { 1000, 0, 0, 0 });
            numericUpDown1.ValueChanged += numericUpDown1_ValueChanged;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Location = new Point(436, 212);
            label1.Name = "label1";
            label1.Size = new Size(150, 15);
            label1.TabIndex = 6;
            label1.Text = "Временной интервал (мс)";
            // 
            // panel1
            // 
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(597, 200);
            panel1.TabIndex = 7;
            panel1.Paint += panel1_Paint;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Location = new Point(221, 212);
            label2.Name = "label2";
            label2.Size = new Size(209, 15);
            label2.TabIndex = 8;
            label2.Text = "Вероятности появления пассажиров";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.Location = new Point(12, 212);
            label3.Name = "label3";
            label3.Size = new Size(193, 15);
            label3.TabIndex = 9;
            label3.Text = "Скорость движения автомобилей";
            // 
            // passengerNumericUpDown1
            // 
            passengerNumericUpDown1.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            passengerNumericUpDown1.Location = new Point(262, 230);
            passengerNumericUpDown1.Name = "passengerNumericUpDown1";
            passengerNumericUpDown1.Size = new Size(50, 23);
            passengerNumericUpDown1.TabIndex = 10;
            passengerNumericUpDown1.Value = new decimal(new int[] { 100, 0, 0, 0 });
            passengerNumericUpDown1.ValueChanged += passengerNumericUpDown1_ValueChanged;
            // 
            // passengerNumericUpDown2
            // 
            passengerNumericUpDown2.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            passengerNumericUpDown2.Location = new Point(342, 230);
            passengerNumericUpDown2.Name = "passengerNumericUpDown2";
            passengerNumericUpDown2.Size = new Size(50, 23);
            passengerNumericUpDown2.TabIndex = 11;
            passengerNumericUpDown2.Value = new decimal(new int[] { 100, 0, 0, 0 });
            passengerNumericUpDown2.ValueChanged += passengerNumericUpDown2_ValueChanged;
            // 
            // trackBar1
            // 
            trackBar1.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            trackBar1.Location = new Point(12, 230);
            trackBar1.Minimum = 1;
            trackBar1.Name = "trackBar1";
            trackBar1.Size = new Size(88, 45);
            trackBar1.TabIndex = 12;
            trackBar1.Value = 1;
            trackBar1.Scroll += trackBar1_Scroll;
            // 
            // trackBar2
            // 
            trackBar2.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            trackBar2.Location = new Point(117, 230);
            trackBar2.Minimum = 1;
            trackBar2.Name = "trackBar2";
            trackBar2.Size = new Size(88, 45);
            trackBar2.TabIndex = 13;
            trackBar2.Value = 1;
            trackBar2.Scroll += trackBar2_Scroll;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(603, 55);
            label4.Name = "label4";
            label4.Size = new Size(75, 15);
            label4.TabIndex = 14;
            label4.Text = "Пассажиры:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(603, 172);
            label5.Name = "label5";
            label5.Size = new Size(75, 15);
            label5.TabIndex = 15;
            label5.Text = "Пассажиры:";
            // 
            // passengerLabel1
            // 
            passengerLabel1.AutoSize = true;
            passengerLabel1.Location = new Point(679, 54);
            passengerLabel1.Name = "passengerLabel1";
            passengerLabel1.Size = new Size(13, 15);
            passengerLabel1.TabIndex = 16;
            passengerLabel1.Text = "0";
            // 
            // passengerLabel2
            // 
            passengerLabel2.AutoSize = true;
            passengerLabel2.Location = new Point(679, 172);
            passengerLabel2.Name = "passengerLabel2";
            passengerLabel2.Size = new Size(13, 15);
            passengerLabel2.TabIndex = 17;
            passengerLabel2.Text = "0";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(764, 269);
            Controls.Add(passengerLabel2);
            Controls.Add(passengerLabel1);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(trackBar2);
            Controls.Add(trackBar1);
            Controls.Add(passengerNumericUpDown2);
            Controls.Add(passengerNumericUpDown1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(panel1);
            Controls.Add(label1);
            Controls.Add(numericUpDown1);
            Controls.Add(button2);
            Controls.Add(_btnStart);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainForm";
            Text = "Синхронизация через Event";
            FormClosing += MainForm_FormClosing;
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ((System.ComponentModel.ISupportInitialize)passengerNumericUpDown1).EndInit();
            ((System.ComponentModel.ISupportInitialize)passengerNumericUpDown2).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBar1).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBar2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button _btnStart;
        private Button button2;
        private NumericUpDown numericUpDown1;
        private Label label1;
        private DoubleBufferedPanel panel1;
        private Label label2;
        private Label label3;
        private NumericUpDown passengerNumericUpDown1;
        private NumericUpDown passengerNumericUpDown2;
        private TrackBar trackBar1;
        private TrackBar trackBar2;
        private Label label4;
        private Label label5;
        private Label passengerLabel1;
        private Label passengerLabel2;
    }
}
