using System;
using System.IO;
using System.Text.Json;

namespace TitanVault.Forms
{
    public class AppSettings
    {
        public string Theme { get; set; } = "Dark";
        public string Language { get; set; } = "ru";
        public bool AutoCheckLeaks { get; set; } = false;
        public bool ShowPasswords { get; set; } = false;
    }

    public static class SettingsManager
    {
        private static readonly string _settingsFile = "settings.json";

        public static AppSettings Load()
        {
            try
            {
                if (File.Exists(_settingsFile))
                {
                    string json = File.ReadAllText(_settingsFile);
                    return JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
                }
            }
            catch { /* если файл повреждён, используем значения по умолчанию */ }
            return new AppSettings();
        }

        public static void Save(AppSettings settings)
        {
            try
            {
                string json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_settingsFile, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения настроек: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}