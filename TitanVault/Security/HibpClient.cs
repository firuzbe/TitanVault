using System;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace TitanVault.Core.Security
{
    public class HibpClient : IDisposable
    {
        private readonly HttpClient _http = new HttpClient();

        public async Task<int> CheckPasswordAsync(string password)
        {
            var sha1 = SHA1.HashData(Encoding.UTF8.GetBytes(password));
            var hash = BitConverter.ToString(sha1).Replace("-", "").ToUpperInvariant();
            string prefix = hash.Substring(0, 5);
            string suffix = hash.Substring(5);

            var response = await _http.GetAsync($"https://api.pwnedpasswords.com/range/{prefix}");
            if (!response.IsSuccessStatusCode) return -1;

            var body = await response.Content.ReadAsStringAsync();
            foreach (var line in body.Split('\n'))
            {
                if (line.StartsWith(suffix))
                {
                    var parts = line.Split(':');
                    return int.Parse(parts[1].Trim());
                }
            }
            return 0;
        }

        public void Dispose() => _http.Dispose();
    }
}