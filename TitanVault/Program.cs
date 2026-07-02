using System;
using System.Windows.Forms;
using SQLitePCL;

namespace TitanVault.WinForms
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Batteries_V2.Init();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}