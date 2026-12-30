using System;
using System.Windows.Forms;

namespace PE11
{
    static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            var form = new MainForm();
            if (args.Length > 0)
            {
                string path = args[0];
                form.Shown += delegate { form.OpenFile(path); };
            }
            Application.Run(form);
        }
    }
}
