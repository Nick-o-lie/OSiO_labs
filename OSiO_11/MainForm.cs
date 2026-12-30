using System;
using System.IO;
using System.Windows.Forms;

namespace PE11
{
    public partial class MainForm : Form
    {
        private const string NoFileText = "Файл не выбран.\r\nВыберите файл в меню «Файл» → «Открыть...» (Ctrl+O).";
        private PeReader data;

        public MainForm()
        {
            InitializeComponent();
        }

        private void openMenuItem_Click(object sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                OpenFile(openFileDialog.FileName);
            }
        }

        private void exitMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void aboutMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(this,
                "Анализатор PE-файлов.\nВыберите файл в меню «Файл» → «Открыть...» (Ctrl+O).",
                "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public void OpenFile(string path)
        {
            data = null;
            fileLabel.Text = NoFileText;
            ClearGrid();
            try
            {
                data = PeReader.Read(path);
                fileLabel.Text = "Файл: " + Path.GetFileName(path) + "\r\n" + data.Summary;
                ShowSheet(0);
            }
            catch (NotPeFileException ex)
            {
                fileLabel.Text = ex.Message;
                MessageBox.Show(this, ex.Message, "Проверка файла",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                fileLabel.Text = "Ошибка: " + ex.Message;
                MessageBox.Show(this, "Не удалось проанализировать файл.\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void sheetButton_Click(object sender, EventArgs e)
        {
            Button button = sender as Button;
            if (button == null || data == null || button.Tag == null)
            {
                return;
            }

            int index;
            if (int.TryParse(button.Tag.ToString(), out index))
            {
                ShowSheet(index);
            }
        }

        private void ClearGrid()
        {
            dataGridView.Rows.Clear();
            dataGridView.Columns.Clear();
        }

        private void ShowSheet(int index)
        {
            ClearGrid();
            if (data == null || index < 0 || index >= data.Sheets.Count)
            {
                return;
            }

            Sheet sheet = data.Sheets[index];
            for (int i = 0; i < sheet.Columns.Length; i++)
            {
                dataGridView.Columns.Add("column" + i, sheet.Columns[i]);
            }

            foreach (string[] row in sheet.Rows)
            {
                dataGridView.Rows.Add((object[])row);
            }
        }
    }
}
