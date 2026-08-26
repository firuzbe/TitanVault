using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using TitanVault.Database;
using TitanVault.Models;
using TitanVault.Utils;

namespace TitanVault.Forms
{
    public partial class LoginForm : Form
    {
        private UserService _userService = new UserService();
        public User AuthenticatedUser { get; private set; }

        public LoginForm()
        {
            InitializeComponent();
            ThemeManager.ApplyThemeToForm(this);

            lblStatus.Text = "Введите данные";
            lblStatus.ForeColor = SystemColors.GrayText;

            txtLogin.TextChanged += OnInputTextChanged;
            txtPassword.TextChanged += OnInputTextChanged;
        }

        private void OnInputTextChanged(object sender, EventArgs e)
        {
            lblStatus.Text = "Введите данные";
            lblStatus.ForeColor = SystemColors.GrayText;
            ResetFieldStyle(txtLogin);
            ResetFieldStyle(txtPassword);
        }

        private void ResetFieldStyle(TextBox textBox)
        {
            textBox.BackColor = SystemColors.Window;
        }

        private void SetFieldError(TextBox textBox)
        {
            textBox.BackColor = Color.LightPink;
        }

        private void ShowError(string message)
        {
            lblStatus.Text = "⚠️ " + message;
            lblStatus.ForeColor = Color.Red;
        }

        private async void BtnLogin_Click(object sender, EventArgs e)
        {
            ResetFieldStyle(txtLogin);
            ResetFieldStyle(txtPassword);
            lblStatus.Text = "Введите данные";
            lblStatus.ForeColor = SystemColors.GrayText;

            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                ShowError("Заполните все поля.");
                if (string.IsNullOrEmpty(login)) SetFieldError(txtLogin);
                if (string.IsNullOrEmpty(password)) SetFieldError(txtPassword);
                return;
            }

            btnLogin.Enabled = false;
            lblStatus.Text = "⏳ Проверка...";
            lblStatus.ForeColor = SystemColors.GrayText;

            try
            {
                var user = await _userService.FindByEmailOrPhoneAsync(login);

                if (user == null)
                {
                    ShowError("Пользователь не найден.");
                    SetFieldError(txtLogin);
                    return;
                }

                // ⚠️ ВАЖНО: замените на сравнение хэшей (например, BCrypt)!
                if (user.PasswordHash != password)
                {
                    ShowError("Неверный пароль.");
                    SetFieldError(txtPassword);
                    return;
                }

                // ✅ Успешный вход: сохраняем пользователя и закрываем форму
                AuthenticatedUser = user;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                ShowError("Ошибка подключения. Попробуйте позже.");
                // При желании залогируйте ex.Message
            }
            finally
            {
                btnLogin.Enabled = true;
            }
        }

        private void LinkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var regForm = new RegisterForm();
            regForm.ShowDialog(this);
        }
    }
}