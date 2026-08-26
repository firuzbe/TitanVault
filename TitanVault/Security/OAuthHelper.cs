using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using TitanVault.Utils;

namespace TitanVault.Security
{
    public static class OAuthHelper
    {
        // ЗАМЕНИТЕ НА СВОЙ CLIENT ID
        private const string GOOGLE_CLIENT_ID = "147540144473-34dqthadu3000n5lftjcoeikurr33mot.apps.googleusercontent.com";

        public static async Task<AuthResult> AuthenticateGoogleAsync()
        {
            string scope = "openid email profile";

            using (var server = new LocalOAuthServer())
            {
                string authUrl = $"https://accounts.google.com/o/oauth2/v2/auth?" +
                                 $"client_id={GOOGLE_CLIENT_ID}&" +
                                 $"redirect_uri={server.RedirectUri}&" +
                                 $"response_type=code&" +
                                 $"scope={Uri.EscapeDataString(scope)}&" +
                                 $"access_type=offline";

                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(authUrl) { UseShellExecute = true });

                try
                {
                    string code = await server.WaitForCodeAsync();
                    var tokenResponse = await ExchangeCodeForTokenGoogle(code, GOOGLE_CLIENT_ID, null, server.RedirectUri);
                    string idToken = tokenResponse.id_token;
                    var handler = new JwtSecurityTokenHandler();
                    var jwt = handler.ReadJwtToken(idToken);
                    var email = jwt.Claims.First(c => c.Type == "email").Value;
                    var name = jwt.Claims.FirstOrDefault(c => c.Type == "name")?.Value ?? "Пользователь";
                    var sub = jwt.Claims.First(c => c.Type == "sub").Value;

                    return new AuthResult
                    {
                        Success = true,
                        Email = email,
                        Name = name,
                        Provider = "google",
                        ProviderUserId = sub
                    };
                }
                catch (Exception ex)
                {
                    return new AuthResult { Success = false, ErrorMessage = ex.Message };
                }
            }
        }

        private static async Task<dynamic> ExchangeCodeForTokenGoogle(string code, string clientId, string clientSecret, string redirectUri)
        {
            using (var client = new HttpClient())
            {
                var content = new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    ["code"] = code,
                    ["client_id"] = clientId,
                    ["client_secret"] = clientSecret ?? "",
                    ["redirect_uri"] = redirectUri,
                    ["grant_type"] = "authorization_code"
                });
                var response = await client.PostAsync("https://oauth2.googleapis.com/token", content);
                var json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<dynamic>(json);
            }
        }

        public static async Task<AuthResult> AuthenticateVKAsync()
        {
            // ЗАМЕНИТЕ НА СВОИ ДАННЫЕ
            string clientId = "54687994";
            string clientSecret = "6V5zKg0WkhPmLYOlz1F0";
            string scope = "email"; // можно добавить profile, photos и др.

            using (var server = new LocalOAuthServer())
            {
                string authUrl = $"https://oauth.vk.com/authorize?" +
                                 $"client_id={clientId}&" +
                                 $"redirect_uri={server.RedirectUri}&" +
                                 $"scope={scope}&" +
                                 $"response_type=code&" +
                                 $"v=5.131";

                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(authUrl) { UseShellExecute = true });

                try
                {
                    string code = await server.WaitForCodeAsync();
                    // Обмен кода на токен
                    var tokenResponse = await ExchangeCodeForTokenVK(code, clientId, clientSecret, server.RedirectUri);
                    string accessToken = tokenResponse.access_token;
                    long userId = tokenResponse.user_id;
                    string email = tokenResponse.email; // может вернуться, если запросили scope=email

                    // Получаем данные пользователя
                    var userInfo = await GetVKUserInfo(accessToken, userId);

                    return new AuthResult
                    {
                        Success = true,
                        Email = email ?? userInfo.email, // если email не вернулся, пробуем из профиля
                        Name = $"{userInfo.first_name} {userInfo.last_name}",
                        Provider = "vk",
                        ProviderUserId = userId.ToString()
                    };
                }
                catch (Exception ex)
                {
                    return new AuthResult { Success = false, ErrorMessage = ex.Message };
                }
            }
        }

        private static async Task<dynamic> ExchangeCodeForTokenVK(string code, string clientId, string clientSecret, string redirectUri)
        {
            using (var client = new HttpClient())
            {
                var url = $"https://vk.com/" +
                          $"client_id={clientId}&" +
                          $"client_secret={clientSecret}&" +
                          $"redirect_uri={redirectUri}&" +
                          $"code={code}";
                var response = await client.GetAsync(url);
                var json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<dynamic>(json);
            }
        }

        private static async Task<dynamic> GetVKUserInfo(string accessToken, long userId)
        {
            using (var client = new HttpClient())
            {
                var url = $"https://api.vk.com/method/users.get?" +
                          $"user_id={userId}&" +
                          $"fields=first_name,last_name,email&" +
                          $"access_token={accessToken}&" +
                          $"v=5.131";
                var response = await client.GetAsync(url);
                var json = await response.Content.ReadAsStringAsync();
                dynamic data = JsonConvert.DeserializeObject<dynamic>(json);
                return data.response[0];
            }
        }

        public static async Task<AuthResult> AuthenticateGitHubAsync()
        {
            // ЗАМЕНИТЕ НА СВОИ ДАННЫЕ
            string clientId = "ВАШ_CLIENT_ID";
            string clientSecret = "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T";
            string scope = "user:email"; // запрашиваем email

            using (var server = new LocalOAuthServer())
            {
                string authUrl = $"https://github.com/login/oauth/authorize?" +
                                 $"client_id={clientId}&" +
                                 $"redirect_uri={server.RedirectUri}&" +
                                 $"scope={scope}&" +
                                 $"response_type=code";

                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(authUrl) { UseShellExecute = true });

                try
                {
                    string code = await server.WaitForCodeAsync();
                    var tokenResponse = await ExchangeCodeForTokenGitHub(code, clientId, clientSecret, server.RedirectUri);
                    string accessToken = tokenResponse.access_token;

                    // Получаем профиль пользователя
                    var userInfo = await GetGitHubUserInfo(accessToken);
                    // Получаем email (может быть в профиле, если публичный)
                    string email = userInfo.email;
                    // Если email не публичный, запрашиваем отдельно
                    if (string.IsNullOrEmpty(email))
                    {
                        var emails = await GetGitHubEmails(accessToken);
                        email = emails.FirstOrDefault(e => e.primary)?.email ?? emails.FirstOrDefault()?.email;
                    }

                    return new AuthResult
                    {
                        Success = true,
                        Email = email,
                        Name = userInfo.name ?? userInfo.login,
                        Provider = "github",
                        ProviderUserId = userInfo.id.ToString()
                    };
                }
                catch (Exception ex)
                {
                    return new AuthResult { Success = false, ErrorMessage = ex.Message };
                }
            }
        }

        private static async Task<dynamic> ExchangeCodeForTokenGitHub(string code, string clientId, string clientSecret, string redirectUri)
        {
            using (var client = new HttpClient())
            {
                var content = new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    ["client_id"] = clientId,
                    ["client_secret"] = clientSecret,
                    ["code"] = code,
                    ["redirect_uri"] = redirectUri
                });
                var response = await client.PostAsync("https://github.com/login/oauth/access_token", content);
                var json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<dynamic>(json);
            }
        }

        private static async Task<dynamic> GetGitHubUserInfo(string accessToken)
        {
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("token", accessToken);
                var response = await client.GetAsync("https://api.github.com/user");
                var json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<dynamic>(json);
            }
        }

        private static async Task<List<dynamic>> GetGitHubEmails(string accessToken)
        {
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("token", accessToken);
                var response = await client.GetAsync("https://api.github.com/user/emails");
                var json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<dynamic>>(json);
            }
        }

        public static async Task<AuthResult> AuthenticateMicrosoftAsync()
        {
            // ЗАМЕНИТЕ НА СВОИ ДАННЫЕ
            string clientId = "ВАШ_CLIENT_ID";
            string clientSecret = "ВАШ_CLIENT_SECRET";
            string scope = "openid email profile";

            using (var server = new LocalOAuthServer())
            {
                string authUrl = $"https://login.microsoftonline.com/common/oauth2/v2.0/authorize?" +
                                 $"client_id={clientId}&" +
                                 $"redirect_uri={server.RedirectUri}&" +
                                 $"response_type=code&" +
                                 $"scope={Uri.EscapeDataString(scope)}";

                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(authUrl) { UseShellExecute = true });

                try
                {
                    string code = await server.WaitForCodeAsync();
                    var tokenResponse = await ExchangeCodeForTokenMicrosoft(code, clientId, clientSecret, server.RedirectUri);
                    string idToken = tokenResponse.id_token;
                    string accessToken = tokenResponse.access_token;

                    // Декодируем id_token (JWT)
                    var handler = new JwtSecurityTokenHandler();
                    var jwt = handler.ReadJwtToken(idToken);
                    var email = jwt.Claims.FirstOrDefault(c => c.Type == "email")?.Value
                                ?? jwt.Claims.FirstOrDefault(c => c.Type == "preferred_username")?.Value;
                    var name = jwt.Claims.FirstOrDefault(c => c.Type == "name")?.Value ?? "Пользователь";
                    var sub = jwt.Claims.First(c => c.Type == "sub").Value;

                    return new AuthResult
                    {
                        Success = true,
                        Email = email,
                        Name = name,
                        Provider = "microsoft",
                        ProviderUserId = sub
                    };
                }
                catch (Exception ex)
                {
                    return new AuthResult { Success = false, ErrorMessage = ex.Message };
                }
            }
        }

        private static async Task<dynamic> ExchangeCodeForTokenMicrosoft(string code, string clientId, string clientSecret, string redirectUri)
        {
            using (var client = new HttpClient())
            {
                var content = new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    ["client_id"] = clientId,
                    ["client_secret"] = clientSecret,
                    ["code"] = code,
                    ["redirect_uri"] = redirectUri,
                    ["grant_type"] = "authorization_code"
                });
                var response = await client.PostAsync("https://login.microsoftonline.com/common/oauth2/v2.0/token", content);
                var json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<dynamic>(json);
            }
        }
    }

    public class AuthResult
    {
        public bool Success { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Name { get; set; }
        public string Provider { get; set; }
        public string ProviderUserId { get; set; }
        public string ErrorMessage { get; set; }
    }
}