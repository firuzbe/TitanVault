using CsvHelper;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using TitanVault.Core.Models;

namespace TitanVault.Core.Importers
{
    public class CsvImporter
    {
        public List<Entry> Import(string filePath)
        {
            // Копируем файл во временный каталог, чтобы избежать блокировки
            string tempFile = Path.GetTempFileName();
            try
            {
                File.Copy(filePath, tempFile, true);
            }
            catch (IOException ex)
            {
                throw new IOException($"Не удалось скопировать файл: {ex.Message}. Возможно, файл используется другой программой. Закройте все программы, которые могут его открыть, и повторите попытку.", ex);
            }

            try
            {
                using var reader = new StreamReader(tempFile);
                using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
                csv.Read();
                csv.ReadHeader();

                var headers = csv.HeaderRecord;
                int urlIdx = FindIndex(headers, "url", "website", "link", "web");
                int userIdx = FindIndex(headers, "username", "login", "email", "user");
                int passIdx = FindIndex(headers, "password", "pwd", "pass", "пароль");
                int noteIdx = FindIndex(headers, "name", "note", "notes", "примечание");

                if (urlIdx == -1 || passIdx == -1)
                    throw new Exception("CSV не содержит колонок 'url' и 'password'.");

                var entries = new List<Entry>();
                while (csv.Read())
                {
                    var url = csv.GetField(urlIdx)?.Trim();
                    var username = userIdx >= 0 ? csv.GetField(userIdx)?.Trim() : "";
                    var password = csv.GetField(passIdx)?.Trim();
                    var notes = noteIdx >= 0 ? csv.GetField(noteIdx)?.Trim() : "";
                    if (!string.IsNullOrEmpty(url) && !string.IsNullOrEmpty(password))
                    {
                        entries.Add(new Entry
                        {
                            Url = url,
                            Username = username,
                            Password = password,
                            Notes = notes ?? ""
                        });
                    }
                }
                return entries;
            }
            finally
            {
                // Удаляем временный файл
                if (File.Exists(tempFile))
                    File.Delete(tempFile);
            }
        }

        private int FindIndex(string[] headers, params string[] possibleNames)
        {
            for (int i = 0; i < headers.Length; i++)
            {
                var h = headers[i].ToLowerInvariant().Trim();
                foreach (var name in possibleNames)
                    if (h.Contains(name.ToLowerInvariant()))
                        return i;
            }
            return -1;
        }
    }
}