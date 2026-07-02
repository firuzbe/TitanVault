namespace TitanVault.Core.Models
{
    public class PasswordHistory
    {
        public int Id { get; set; }
        public int EntryId { get; set; }
        public string OldPasswordHash { get; set; } // SHA256 хеш
        public long ChangedAt { get; set; }
    }
}