using System;
using System.Collections.Generic;
using System.Linq;
using TitanVault.Core.Models;

namespace TitanVault.Core.Geolocation
{
    public static class GeoWhitelistManager
    {
        public static bool IsLocationAllowed(GeoLocation current, List<GeoRule> rules)
        {
            if (rules == null || rules.Count == 0)
                return true; // если правил нет, доступ разрешён

            long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            foreach (var rule in rules.Where(r => r.IsActive))
            {
                if (rule.StartDate.HasValue && now < rule.StartDate.Value) continue;
                if (rule.EndDate.HasValue && now > rule.EndDate.Value) continue;

                if (!string.IsNullOrEmpty(rule.CountryCode) &&
                    !rule.CountryCode.Equals(current.CountryCode, StringComparison.OrdinalIgnoreCase))
                    continue;

                if (!string.IsNullOrEmpty(rule.City) &&
                    !rule.City.Equals(current.City, StringComparison.OrdinalIgnoreCase))
                    continue;

                if (rule.Latitude.HasValue && rule.Longitude.HasValue && rule.RadiusKm.HasValue)
                {
                    double dist = Haversine(current.Latitude, current.Longitude,
                                            rule.Latitude.Value, rule.Longitude.Value);
                    if (dist <= rule.RadiusKm.Value)
                        return true;
                }
                else
                {
                    return true;
                }
            }
            return false;
        }

        private static double Haversine(double lat1, double lon1, double lat2, double lon2)
        {
            const double R = 6371;
            var dLat = (lat2 - lat1) * Math.PI / 180;
            var dLon = (lon2 - lon1) * Math.PI / 180;
            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                    Math.Cos(lat1 * Math.PI / 180) * Math.Cos(lat2 * Math.PI / 180) *
                    Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return R * c;
        }
    }
}