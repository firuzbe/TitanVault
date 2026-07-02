using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace TitanVault.Core.Geolocation
{
    public class GeoLocationService : IDisposable
    {
        private readonly HttpClient _http = new HttpClient();

        public async Task<GeoLocation> GetCurrentLocationAsync()
        {
            try
            {
                var ip = await _http.GetStringAsync("https://api.ipify.org");
                var response = await _http.GetStringAsync($"http://ip-api.com/json/{ip}");
                var doc = JsonDocument.Parse(response);
                var root = doc.RootElement;
                return new GeoLocation
                {
                    Ip = ip,
                    CountryCode = root.GetProperty("countryCode").GetString(),
                    City = root.GetProperty("city").GetString(),
                    Latitude = root.GetProperty("lat").GetDouble(),
                    Longitude = root.GetProperty("lon").GetDouble()
                };
            }
            catch
            {
                // fallback
                return new GeoLocation { CountryCode = "RU", City = "Moscow", Latitude = 55.75, Longitude = 37.62 };
            }
        }

        public void Dispose() => _http.Dispose();
    }
}