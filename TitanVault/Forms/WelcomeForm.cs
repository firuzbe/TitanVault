using System;
using System.Drawing;
using System.Windows.Forms;
using TitanVault.Utils;

namespace TitanVault.Forms
{
    public partial class WelcomeForm : Form
    {
        public WelcomeForm()
        {
            InitializeComponent();
            // Применяем текущую тему
            ThemeManager.ApplyThemeToForm(this);
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            // Закрываем приветствие и открываем форму входа
            this.Hide();
            var loginForm = new LoginForm();
            loginForm.ShowDialog();
            this.Close();
        }
    }
}