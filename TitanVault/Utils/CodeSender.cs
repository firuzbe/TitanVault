using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using System.Windows.Forms;
using Twilio;
using Twilio.Rest.Api.V2010.Account;

namespace TitanVault.Utils
{
    public static class CodeSender
    {
        // ===== НАСТРОЙКИ SMTP (ЗАМЕНИТЕ НА СВОИ) =====
        private const string SMTP_HOST = "smtp.gmail.com";
        private const int SMTP_PORT = 587;
        private const bool SMTP_ENABLE_SSL = true;
        private const string SMTP_USERNAME = "firuzmirzoev2020@gmail.com";
        private const string SMTP_PASSWORD = "onka athx vctp tmtc";
        private const string SMTP_FROM = "firuzmirzoev2020@gmail.com";

        // ===== НАСТРОЙКИ TWILIO (ЗАМЕНИТЕ НА СВОИ) =====
        private const string TWILIO_ACCOUNT_SID = "";
        private const string TWILIO_AUTH_TOKEN = "";
        private const string TWILIO_FROM_PHONE = "+1234567890";

        public static async Task SendCodeAsync(string contact, string code)
        {
            if (contact.Contains('@'))
                await SendEmailAsync(contact, code);
            else
                await SendSmsAsync(contact, code);
        }

        private static async Task SendEmailAsync(string email, string code)
        {
            try
            {
                using (var client = new SmtpClient(SMTP_HOST, SMTP_PORT))
                {
                    client.EnableSsl = SMTP_ENABLE_SSL;
                    client.Credentials = new NetworkCredential(SMTP_USERNAME, SMTP_PASSWORD);

                    var mail = new MailMessage
                    {
                        From = new MailAddress(SMTP_FROM),
                        Subject = "Код подтверждения",
                        Body = $"Ваш код: {code}\nДействителен 10 минут."
                    };
                    mail.To.Add(email);

                    await client.SendMailAsync(mail);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Не удалось отправить код на email. Проверьте настройки SMTP.", ex);
            }
        }

        private static async Task SendSmsAsync(string phone, string code)
        {
            try
            {
                if (string.IsNullOrEmpty(TWILIO_ACCOUNT_SID) || string.IsNullOrEmpty(TWILIO_AUTH_TOKEN))
                {
                    MessageBox.Show($"Код для {phone}: {code}", "Отладка (SMS не настроен)");
                    return;
                }

                TwilioClient.Init(TWILIO_ACCOUNT_SID, TWILIO_AUTH_TOKEN);

                await MessageResource.CreateAsync(
                    body: $"Ваш код подтверждения: {code}",
                    from: new Twilio.Types.PhoneNumber(TWILIO_FROM_PHONE),
                    to: new Twilio.Types.PhoneNumber(phone)
                );
            }
            catch (Exception ex)
            {
                throw new Exception("Не удалось отправить SMS. Проверьте настройки Twilio.", ex);
            }
        }
    }
}