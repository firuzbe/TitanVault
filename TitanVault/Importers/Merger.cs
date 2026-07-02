using System.Collections.Generic;
using System.Linq;
using TitanVault.Core.Models;

namespace TitanVault.Core.Importers
{
    public static class Merger
    {
        public static List<Entry> Merge(List<List<Entry>> recordSets)
        {
            var dict = new Dictionary<string, Entry>();
            foreach (var set in recordSets)
            {
                foreach (var entry in set)
                {
                    string key = entry.Url.ToLowerInvariant();
                    if (!dict.ContainsKey(key))
                        dict[key] = entry;
                    else
                    {
                        var existing = dict[key];
                        if (entry.Password.Length > existing.Password.Length)
                            existing.Password = entry.Password;
                        if (string.IsNullOrEmpty(existing.Username) && !string.IsNullOrEmpty(entry.Username))
                            existing.Username = entry.Username;
                        if (!string.IsNullOrEmpty(entry.Notes) && string.IsNullOrEmpty(existing.Notes))
                            existing.Notes = entry.Notes;
                    }
                }
            }
            return dict.Values.ToList();
        }
    }
}