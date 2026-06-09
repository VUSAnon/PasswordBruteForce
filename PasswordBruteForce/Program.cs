using System;
using System.Windows.Forms;

namespace PasswordBruteForce
{
    // Application entry point: starts the WinForms UI.
    internal static class Program
    {
        // WinForms requires a single-threaded apartment (clipboard, dialogs, COM controls).
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
