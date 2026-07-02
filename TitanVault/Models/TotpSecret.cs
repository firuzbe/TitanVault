namespace TitanVault.Core.Models
{
    public class TotpSecret
    {
        public int Id { get; set; }
        public int EntryId { get; set; }
        public string Secret { get; set; }  // зашифрован
        public string Issuer { get; set; }
    }
}