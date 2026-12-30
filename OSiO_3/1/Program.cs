using System.Diagnostics;

namespace _1
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // 1 = Bitmask for Core 0 only (00000001)
            // 2 = Core 1 only (00000010)
            // 4 = Core 2 only (00000100)
            Process.GetCurrentProcess().ProcessorAffinity = (IntPtr)1;
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}