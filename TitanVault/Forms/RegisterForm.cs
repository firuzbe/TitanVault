using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;
using TitanVault.Database;
using TitanVault.Models;
using TitanVault.Security;
using TitanVault.Utils;


namespace TitanVault.Forms
{
    public partial class RegisterForm : Form
    {
        private UserService _userService = new UserService();
        private Dictionary<string, PendingCode> _pendingCodes = new Dictionary<string, PendingCode>();

        public RegisterForm()
        {
            InitializeComponent();
            ThemeManager.ApplyThemeToForm(this);
        }

        private async void BtnGoogle_Click(object sender, EventArgs e) => await AuthenticateOAuth("google");
        private async void BtnVK_Click(object sender, EventArgs e) => await AuthenticateOAuth("vk");
        private async void BtnGitHub_Click(object sender, EventArgs e) => await AuthenticateOAuth("github");
        private async void BtnMicrosoft_Click(object sender, EventArgs e) => await AuthenticateOAuth("microsoft");

        private async Task AuthenticateOAuth(string provider)
        {
            try
            {
                lblStatus.Text = "Ожидание авторизации...";
                AuthResult result = null;
                switch (provider)
                {
                    case "google": result = await OAuthHelper.AuthenticateGoogleAsync(); break;
                    case "vk": result = await OAuthHelper.AuthenticateVKAsync(); break;
                    case "github": result = await OAuthHelper.AuthenticateGitHubAsync(); break;
                    case "microsoft": result = await OAuthHelper.AuthenticateMicrosoftAsync(); break;
                    // другие провайдеры можно добавить позже
                    default: throw new NotImplementedException($"Провайдер {provider} не реализован");
                }

                if (result.Success)
                {
                    var existing = await _userService.FindByProviderAsync(result.Provider, result.ProviderUserId);
                    if (existing == null)
                    {
                        var user = new User
                        {
                            Email = result.Email,
                            Name = result.Name,
                            Provider = result.Provider,
                            ProviderUserId = result.ProviderUserId
                        };
                        await _userService.CreateUserAsync(user);
                        MessageBox.Show("Регистрация через " + provider + " выполнена!");
                    }
                    else
                        MessageBox.Show("Вход выполнен через " + provider);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                    lblStatus.Text = $"Ошибка: {result.ErrorMessage}";
            }
            catch (Exception ex) { lblStatus.Text = $"Ошибка: {ex.Message}"; }
        }

        private async void BtnSendCode_Click(object sender, EventArgs e)
        {
            string contact = txtContact.Text.Trim();
            if (string.IsNullOrEmpty(contact))
            {
                MessageBox.Show("Введите email или номер телефона.");
                return;
            }

            string code = new Random().Next(100000, 999999).ToString();
            _pendingCodes[contact] = new PendingCode { Code = code, Timestamp = DateTime.Now };

            try
            {
                await CodeSender.SendCodeAsync(contact, code);
                lblStatus.Text = "Код отправлен. Введите его в поле ниже.";
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"Ошибка отправки: {ex.Message}";
                MessageBox.Show($"Ошибка отправки: {ex.Message}");
            }
        }

        private async void BtnRegister_Click(object sender, EventArgs e)
        {
            string contact = txtContact.Text.Trim();
            string code = txtCode.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(contact) || string.IsNullOrEmpty(code) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Заполните все поля: контакт, код и пароль.");
                return;
            }

            if (!_pendingCodes.TryGetValue(contact, out var pending))
            {
                MessageBox.Show("Сначала запросите код.");
                return;
            }

            if (pending.Code != code)
            {
                MessageBox.Show("Неверный код.");
                return;
            }

            if ((DateTime.Now - pending.Timestamp).TotalMinutes > 10)
            {
                MessageBox.Show("Код истек. Запросите новый.");
                return;
            }

            var existing = await _userService.FindByEmailOrPhoneAsync(contact);
            if (existing != null)
            {
                MessageBox.Show("Пользователь с таким email/телефоном уже существует.");
                return;
            }

            var user = new User
            {
                Email = contact.Contains('@') ? contact : null,
                Phone = contact.Contains('@') ? null : contact,
                PasswordHash = password,
                Name = "Пользователь"
            };
            await _userService.CreateUserAsync(user);
            MessageBox.Show("Регистрация успешна! Теперь войдите.");
            _pendingCodes.Remove(contact);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}