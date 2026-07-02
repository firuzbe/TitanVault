namespace TitanVault.Core.Models
{
    public class GeoRule
    {
        public int Id { get; set; }
        public string CountryCode { get; set; }
        public string City { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public double? RadiusKm { get; set; }
        public long? StartDate { get; set; }  // Unix timestamp
        public long? EndDate { get; set; }
        public bool IsActive { get; set; }
    }
}