using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using TitanVault.Core.Models;

namespace TitanVault.Core.Security
{
    public static class PasswordChecker
    {
        private static readonly HashSet<string> CommonPasswords = new HashSet<string>
        {
            "password", "123456", "qwerty", "admin", "letmein", "welcome", "monkey", "dragon"
        };

        public static double CalculateEntropy(string password)
        {
            int charsetSize = 0;
            if (Regex.IsMatch(password, "[a-z]")) charsetSize += 26;
            if (Regex.IsMatch(password, "[A-Z]")) charsetSize += 26;
            if (Regex.IsMatch(password, "[0-9]")) charsetSize += 10;
            if (Regex.IsMatch(password, "[^a-zA-Z0-9]")) charsetSize += 32;
            if (charsetSize == 0) return 0;
            return password.Length * Math.Log2(charsetSize);
        }

        public static bool IsCommon(string password) => CommonPasswords.Contains(password.ToLowerInvariant());

        public static List<DuplicateGroup> FindDuplicates(IEnumerable<Entry> entries)
        {
            return entries
                .GroupBy(e => e.Password)
                .Where(g => g.Count() > 1)
                .Select(g => new DuplicateGroup { Password = g.Key, Urls = g.Select(e => e.Url).ToList() })
                .ToList();
        }

        public class DuplicateGroup
        {
            public string Password { get; set; }
            public List<string> Urls { get; set; }
        }
    }
}