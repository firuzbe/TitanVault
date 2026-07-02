using System;

namespace TitanVault.Core.Models
{
    public class Entry
    {
        public int Id { get; set; }
        public string Url { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Notes { get; set; }
        public long CreatedAt { get; set; }
        public long UpdatedAt { get; set; }
        public long? LastUsed { get; set; }
        public bool IsFavorite { get; set; }
    }
}