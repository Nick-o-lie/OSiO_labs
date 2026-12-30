namespace OSiO_6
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
            getSystemInfoButton = new Button();
            globalMemoryStatusButton = new Button();
            virtualQueryButton = new Button();
            outputTextBox = new TextBox();
            SuspendLayout();
            // 
            // getSystemInfoButton
            // 
            getSystemInfoButton.Location = new Point(9, 10);
            getSystemInfoButton.Name = "getSystemInfoButton";
            getSystemInfoButton.Size = new Size(137, 23);
            getSystemInfoButton.TabIndex = 0;
            getSystemInfoButton.Text = "GetSystemInfo()";
            getSystemInfoButton.UseVisualStyleBackColor = true;
            getSystemInfoButton.Click += getSystemInfoButton_Click;
            // 
            // globalMemoryStatusButton
            // 
            globalMemoryStatusButton.Location = new Point(152, 10);
            globalMemoryStatusButton.Name = "globalMemoryStatusButton";
            globalMemoryStatusButton.Size = new Size(137, 23);
            globalMemoryStatusButton.TabIndex = 1;
            globalMemoryStatusButton.Text = "GlobalMemoryStatus()";
            globalMemoryStatusButton.UseVisualStyleBackColor = true;
            globalMemoryStatusButton.Click += globalMemoryStatusButton_Click;
            // 
            // virtualQueryButton
            // 
            virtualQueryButton.Location = new Point(295, 10);
            virtualQueryButton.Name = "virtualQueryButton";
            virtualQueryButton.Size = new Size(137, 23);
            virtualQueryButton.TabIndex = 2;
            virtualQueryButton.Text = "VirtualQuery()";
            virtualQueryButton.UseVisualStyleBackColor = true;
            virtualQueryButton.Click += virtualQueryButton_Click;
            // 
            // outputTextBox
            // 
            outputTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            outputTextBox.Location = new Point(0, 39);
            outputTextBox.Multiline = true;
            outputTextBox.Name = "outputTextBox";
            outputTextBox.ScrollBars = ScrollBars.Both;
            outputTextBox.Size = new Size(800, 411);
            outputTextBox.TabIndex = 3;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(outputTextBox);
            Controls.Add(virtualQueryButton);
            Controls.Add(globalMemoryStatusButton);
            Controls.Add(getSystemInfoButton);
            MinimumSize = new Size(455, 153);
            Name = "MainForm";
            Text = "Исследование виртуальной памяти ОС Windows";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button getSystemInfoButton;
        private Button globalMemoryStatusButton;
        private Button virtualQueryButton;
        private TextBox outputTextBox;
    }
}
