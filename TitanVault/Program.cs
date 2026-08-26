using SQLitePCL;
using System;
using System.Windows.Forms;
using TitanVault.Forms;

namespace TitanVault.WinForms
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            string userDataFile = "users.json";
            bool isFirstRun = !File.Exists(userDataFile);

            if (isFirstRun)
            {
                using (var welcomeForm = new WelcomeForm())
                {
                    welcomeForm.ShowDialog();
                }
            }

            Application.Run(new MainForm());
        }
    }
}