// Program.cs — Entry point for the WinForms GUI application.

using System;
using System.Windows.Forms;
using TenderAlertSystem.Forms;

namespace TenderAlertSystem
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.Run(new MainForm());
        }
    }
}
