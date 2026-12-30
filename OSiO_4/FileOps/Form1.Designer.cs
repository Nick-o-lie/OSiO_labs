namespace FileOps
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
            _log = new TextBox();
            _btnRun = new Button();
            _btnGetCurrentDir = new Button();
            _btnCreateDir = new Button();
            _btnRemoveDir = new Button();
            _btnListDir = new Button();
            _btnDeleteFile = new Button();
            _btnCreateFileWrite = new Button();
            _btnReadAll = new Button();
            _btnReadPart = new Button();
            _btnAppend = new Button();
            _btnSetAttributes = new Button();
            _btnGetAttributes = new Button();
            _btnSetFileTime = new Button();
            _btnRename = new Button();
            _btnMove = new Button();
            _btnCopy = new Button();
            _btnSetVolLabel = new Button();
            _btnGetVolInfo = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            label13 = new Label();
            label14 = new Label();
            _txtPath = new TextBox();
            _txtFile = new TextBox();
            _txtDest = new TextBox();
            _txtText = new TextBox();
            _txtPosition = new TextBox();
            _txtCount = new TextBox();
            _txtAttributes = new TextBox();
            _txtNewTime = new TextBox();
            _txtVolume = new TextBox();
            _txtLabel = new TextBox();
            SuspendLayout();
            // 
            // _log
            // 
            _log.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _log.Font = new Font("Consolas", 9F);
            _log.Location = new Point(10, 48);
            _log.Multiline = true;
            _log.Name = "_log";
            _log.ReadOnly = true;
            _log.ScrollBars = ScrollBars.Vertical;
            _log.Size = new Size(452, 501);
            _log.TabIndex = 0;
            // 
            // _btnRun
            // 
            _btnRun.Location = new Point(10, 10);
            _btnRun.Name = "_btnRun";
            _btnRun.Size = new Size(220, 32);
            _btnRun.TabIndex = 1;
            _btnRun.Text = "Выполнить все операции";
            _btnRun.UseVisualStyleBackColor = true;
            _btnRun.Click += _btnRun_Click;
            // 
            // _btnGetCurrentDir
            // 
            _btnGetCurrentDir.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnGetCurrentDir.Location = new Point(703, 10);
            _btnGetCurrentDir.Name = "_btnGetCurrentDir";
            _btnGetCurrentDir.Size = new Size(119, 23);
            _btnGetCurrentDir.TabIndex = 2;
            _btnGetCurrentDir.Text = "Текущий каталог";
            _btnGetCurrentDir.UseVisualStyleBackColor = true;
            _btnGetCurrentDir.Click += _btnGetCurrentDir_Click;
            // 
            // _btnCreateDir
            // 
            _btnCreateDir.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnCreateDir.Location = new Point(703, 39);
            _btnCreateDir.Name = "_btnCreateDir";
            _btnCreateDir.Size = new Size(119, 23);
            _btnCreateDir.TabIndex = 3;
            _btnCreateDir.Text = "Создать каталог";
            _btnCreateDir.UseVisualStyleBackColor = true;
            _btnCreateDir.Click += _btnCreateDir_Click;
            // 
            // _btnRemoveDir
            // 
            _btnRemoveDir.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnRemoveDir.Location = new Point(703, 68);
            _btnRemoveDir.Name = "_btnRemoveDir";
            _btnRemoveDir.Size = new Size(119, 23);
            _btnRemoveDir.TabIndex = 4;
            _btnRemoveDir.Text = "Удалить каталог";
            _btnRemoveDir.UseVisualStyleBackColor = true;
            _btnRemoveDir.Click += _btnRemoveDir_Click;
            // 
            // _btnListDir
            // 
            _btnListDir.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnListDir.Location = new Point(703, 97);
            _btnListDir.Name = "_btnListDir";
            _btnListDir.Size = new Size(119, 23);
            _btnListDir.TabIndex = 5;
            _btnListDir.Text = "Содерж. каталога";
            _btnListDir.UseVisualStyleBackColor = true;
            _btnListDir.Click += _btnListDir_Click;
            // 
            // _btnDeleteFile
            // 
            _btnDeleteFile.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnDeleteFile.Location = new Point(703, 126);
            _btnDeleteFile.Name = "_btnDeleteFile";
            _btnDeleteFile.Size = new Size(119, 23);
            _btnDeleteFile.TabIndex = 6;
            _btnDeleteFile.Text = "Удалить файл";
            _btnDeleteFile.UseVisualStyleBackColor = true;
            _btnDeleteFile.Click += _btnDeleteFile_Click;
            // 
            // _btnCreateFileWrite
            // 
            _btnCreateFileWrite.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnCreateFileWrite.Location = new Point(703, 155);
            _btnCreateFileWrite.Name = "_btnCreateFileWrite";
            _btnCreateFileWrite.Size = new Size(119, 23);
            _btnCreateFileWrite.TabIndex = 7;
            _btnCreateFileWrite.Text = "Создать+запись";
            _btnCreateFileWrite.UseVisualStyleBackColor = true;
            _btnCreateFileWrite.Click += _btnCreateFileWrite_Click;
            // 
            // _btnReadAll
            // 
            _btnReadAll.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnReadAll.Location = new Point(703, 184);
            _btnReadAll.Name = "_btnReadAll";
            _btnReadAll.Size = new Size(119, 23);
            _btnReadAll.TabIndex = 8;
            _btnReadAll.Text = "Прочитать всё";
            _btnReadAll.UseVisualStyleBackColor = true;
            _btnReadAll.Click += _btnReadAll_Click;
            // 
            // _btnReadPart
            // 
            _btnReadPart.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnReadPart.Location = new Point(703, 213);
            _btnReadPart.Name = "_btnReadPart";
            _btnReadPart.Size = new Size(119, 23);
            _btnReadPart.TabIndex = 9;
            _btnReadPart.Text = "Прочитать часть";
            _btnReadPart.UseVisualStyleBackColor = true;
            _btnReadPart.Click += _btnReadPart_Click;
            // 
            // _btnAppend
            // 
            _btnAppend.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnAppend.Location = new Point(703, 242);
            _btnAppend.Name = "_btnAppend";
            _btnAppend.Size = new Size(119, 23);
            _btnAppend.TabIndex = 10;
            _btnAppend.Text = "Дописать";
            _btnAppend.UseVisualStyleBackColor = true;
            _btnAppend.Click += _btnAppend_Click;
            // 
            // _btnSetAttributes
            // 
            _btnSetAttributes.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnSetAttributes.Location = new Point(703, 271);
            _btnSetAttributes.Name = "_btnSetAttributes";
            _btnSetAttributes.Size = new Size(119, 23);
            _btnSetAttributes.TabIndex = 11;
            _btnSetAttributes.Text = "Уст. атрибуты";
            _btnSetAttributes.UseVisualStyleBackColor = true;
            _btnSetAttributes.Click += _btnSetAttributes_Click;
            // 
            // _btnGetAttributes
            // 
            _btnGetAttributes.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnGetAttributes.Location = new Point(703, 300);
            _btnGetAttributes.Name = "_btnGetAttributes";
            _btnGetAttributes.Size = new Size(119, 23);
            _btnGetAttributes.TabIndex = 12;
            _btnGetAttributes.Text = "Чит. атрибуты";
            _btnGetAttributes.UseVisualStyleBackColor = true;
            _btnGetAttributes.Click += _btnGetAttributes_Click;
            // 
            // _btnSetFileTime
            // 
            _btnSetFileTime.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnSetFileTime.Location = new Point(703, 329);
            _btnSetFileTime.Name = "_btnSetFileTime";
            _btnSetFileTime.Size = new Size(119, 23);
            _btnSetFileTime.TabIndex = 13;
            _btnSetFileTime.Text = "Уст. дату";
            _btnSetFileTime.UseVisualStyleBackColor = true;
            _btnSetFileTime.Click += _btnSetFileTime_Click;
            // 
            // _btnRename
            // 
            _btnRename.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnRename.Location = new Point(703, 358);
            _btnRename.Name = "_btnRename";
            _btnRename.Size = new Size(119, 23);
            _btnRename.TabIndex = 14;
            _btnRename.Text = "Переименовать";
            _btnRename.UseVisualStyleBackColor = true;
            _btnRename.Click += _btnRename_Click;
            // 
            // _btnMove
            // 
            _btnMove.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnMove.Location = new Point(703, 387);
            _btnMove.Name = "_btnMove";
            _btnMove.Size = new Size(119, 23);
            _btnMove.TabIndex = 15;
            _btnMove.Text = "Переместить";
            _btnMove.UseVisualStyleBackColor = true;
            _btnMove.Click += _btnMove_Click;
            // 
            // _btnCopy
            // 
            _btnCopy.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnCopy.Location = new Point(703, 413);
            _btnCopy.Name = "_btnCopy";
            _btnCopy.Size = new Size(119, 23);
            _btnCopy.TabIndex = 16;
            _btnCopy.Text = "Копировать";
            _btnCopy.UseVisualStyleBackColor = true;
            _btnCopy.Click += _btnCopy_Click;
            // 
            // _btnSetVolLabel
            // 
            _btnSetVolLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnSetVolLabel.Location = new Point(703, 440);
            _btnSetVolLabel.Name = "_btnSetVolLabel";
            _btnSetVolLabel.Size = new Size(119, 23);
            _btnSetVolLabel.TabIndex = 17;
            _btnSetVolLabel.Text = "Уст. метку тома";
            _btnSetVolLabel.UseVisualStyleBackColor = true;
            _btnSetVolLabel.Click += _btnSetVolLabel_Click;
            // 
            // _btnGetVolInfo
            // 
            _btnGetVolInfo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _btnGetVolInfo.Location = new Point(703, 469);
            _btnGetVolInfo.Name = "_btnGetVolInfo";
            _btnGetVolInfo.Size = new Size(119, 23);
            _btnGetVolInfo.TabIndex = 18;
            _btnGetVolInfo.Text = "Инфо о томе";
            _btnGetVolInfo.UseVisualStyleBackColor = true;
            _btnGetVolInfo.Click += _btnGetVolInfo_Click;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Location = new Point(508, 13);
            label1.Name = "label1";
            label1.Size = new Size(83, 15);
            label1.TabIndex = 19;
            label1.Text = "Путь/каталог:";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Location = new Point(523, 71);
            label2.Name = "label2";
            label2.Size = new Size(68, 15);
            label2.TabIndex = 20;
            label2.Text = "Приёмник:";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.Location = new Point(497, 130);
            label3.Name = "label3";
            label3.Size = new Size(94, 15);
            label3.TabIndex = 21;
            label3.Text = "Позиция (байт):";
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label4.AutoSize = true;
            label4.Location = new Point(468, 188);
            label4.Name = "label4";
            label4.Size = new Size(123, 15);
            label4.TabIndex = 22;
            label4.Text = "Атрибуты (0x.. / dec):";
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label5.AutoSize = true;
            label5.Location = new Point(527, 246);
            label5.Name = "label5";
            label5.Size = new Size(64, 15);
            label5.TabIndex = 23;
            label5.Text = "Том (C:\\\\):";
            // 
            // label10
            // 
            label10.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label10.AutoSize = true;
            label10.Location = new Point(489, 43);
            label10.Name = "label10";
            label10.Size = new Size(102, 15);
            label10.TabIndex = 28;
            label10.Text = "Файл (источник):";
            // 
            // label11
            // 
            label11.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label11.AutoSize = true;
            label11.Location = new Point(552, 101);
            label11.Name = "label11";
            label11.Size = new Size(39, 15);
            label11.TabIndex = 29;
            label11.Text = "Текст:";
            // 
            // label12
            // 
            label12.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label12.AutoSize = true;
            label12.Location = new Point(514, 158);
            label12.Name = "label12";
            label12.Size = new Size(77, 15);
            label12.TabIndex = 30;
            label12.Text = "Кол-во байт:";
            // 
            // label13
            // 
            label13.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label13.AutoSize = true;
            label13.Location = new Point(468, 216);
            label13.Name = "label13";
            label13.Size = new Size(123, 15);
            label13.TabIndex = 31;
            label13.Text = "Новая дата создания:";
            // 
            // label14
            // 
            label14.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label14.AutoSize = true;
            label14.Location = new Point(517, 275);
            label14.Name = "label14";
            label14.Size = new Size(74, 15);
            label14.TabIndex = 32;
            label14.Text = "Метка тома:";
            // 
            // _txtPath
            // 
            _txtPath.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _txtPath.Location = new Point(597, 10);
            _txtPath.Name = "_txtPath";
            _txtPath.Size = new Size(100, 23);
            _txtPath.TabIndex = 33;
            // 
            // _txtFile
            // 
            _txtFile.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _txtFile.Location = new Point(597, 39);
            _txtFile.Name = "_txtFile";
            _txtFile.Size = new Size(100, 23);
            _txtFile.TabIndex = 34;
            // 
            // _txtDest
            // 
            _txtDest.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _txtDest.Location = new Point(597, 68);
            _txtDest.Name = "_txtDest";
            _txtDest.Size = new Size(100, 23);
            _txtDest.TabIndex = 35;
            // 
            // _txtText
            // 
            _txtText.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _txtText.Location = new Point(597, 98);
            _txtText.Name = "_txtText";
            _txtText.Size = new Size(100, 23);
            _txtText.TabIndex = 36;
            // 
            // _txtPosition
            // 
            _txtPosition.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _txtPosition.Location = new Point(597, 126);
            _txtPosition.Name = "_txtPosition";
            _txtPosition.Size = new Size(100, 23);
            _txtPosition.TabIndex = 37;
            // 
            // _txtCount
            // 
            _txtCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _txtCount.Location = new Point(597, 155);
            _txtCount.Name = "_txtCount";
            _txtCount.Size = new Size(100, 23);
            _txtCount.TabIndex = 38;
            // 
            // _txtAttributes
            // 
            _txtAttributes.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _txtAttributes.Location = new Point(597, 184);
            _txtAttributes.Name = "_txtAttributes";
            _txtAttributes.Size = new Size(100, 23);
            _txtAttributes.TabIndex = 39;
            // 
            // _txtNewTime
            // 
            _txtNewTime.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _txtNewTime.Location = new Point(597, 213);
            _txtNewTime.Name = "_txtNewTime";
            _txtNewTime.Size = new Size(100, 23);
            _txtNewTime.TabIndex = 40;
            // 
            // _txtVolume
            // 
            _txtVolume.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _txtVolume.Location = new Point(597, 242);
            _txtVolume.Name = "_txtVolume";
            _txtVolume.Size = new Size(100, 23);
            _txtVolume.TabIndex = 41;
            // 
            // _txtLabel
            // 
            _txtLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _txtLabel.Location = new Point(597, 271);
            _txtLabel.Name = "_txtLabel";
            _txtLabel.Size = new Size(100, 23);
            _txtLabel.TabIndex = 42;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(834, 561);
            Controls.Add(_txtLabel);
            Controls.Add(_txtVolume);
            Controls.Add(_txtNewTime);
            Controls.Add(_txtAttributes);
            Controls.Add(_txtCount);
            Controls.Add(_txtPosition);
            Controls.Add(_txtText);
            Controls.Add(_txtDest);
            Controls.Add(_txtFile);
            Controls.Add(_txtPath);
            Controls.Add(label14);
            Controls.Add(label13);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(_btnGetVolInfo);
            Controls.Add(_btnSetVolLabel);
            Controls.Add(_btnCopy);
            Controls.Add(_btnMove);
            Controls.Add(_btnRename);
            Controls.Add(_btnSetFileTime);
            Controls.Add(_btnGetAttributes);
            Controls.Add(_btnSetAttributes);
            Controls.Add(_btnAppend);
            Controls.Add(_btnReadPart);
            Controls.Add(_btnReadAll);
            Controls.Add(_btnCreateFileWrite);
            Controls.Add(_btnDeleteFile);
            Controls.Add(_btnListDir);
            Controls.Add(_btnRemoveDir);
            Controls.Add(_btnCreateDir);
            Controls.Add(_btnGetCurrentDir);
            Controls.Add(_btnRun);
            Controls.Add(_log);
            Name = "MainForm";
            Text = "Файловые операции (Win32 API)";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox _log;
        private Button _btnRun;
        private Button _btnGetCurrentDir;
        private Button _btnCreateDir;
        private Button _btnRemoveDir;
        private Button _btnListDir;
        private Button _btnDeleteFile;
        private Button _btnCreateFileWrite;
        private Button _btnReadAll;
        private Button _btnReadPart;
        private Button _btnAppend;
        private Button _btnSetAttributes;
        private Button _btnGetAttributes;
        private Button _btnSetFileTime;
        private Button _btnRename;
        private Button _btnMove;
        private Button _btnCopy;
        private Button _btnSetVolLabel;
        private Button _btnGetVolInfo;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label10;
        private Label label11;
        private Label label12;
        private Label label13;
        private Label label14;
        private TextBox _txtPath;
        private TextBox _txtFile;
        private TextBox _txtDest;
        private TextBox _txtText;
        private TextBox _txtPosition;
        private TextBox _txtCount;
        private TextBox _txtAttributes;
        private TextBox _txtNewTime;
        private TextBox _txtVolume;
        private TextBox _txtLabel;
    }
}
