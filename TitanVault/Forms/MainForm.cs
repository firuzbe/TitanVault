using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using TitanVault.Core.Automation;
using TitanVault.Core.Database;
using TitanVault.Core.Geolocation;
using TitanVault.Core.Importers;
using TitanVault.Core.Models;
using TitanVault.Core.Security;
using TitanVault.Forms;

namespace TitanVault.WinForms
{
    public partial class MainForm : Form
    {
        private DatabaseContext _db;
        private string _masterPassword;
        private readonly HibpClient _hibp = new HibpClient();
        private List<Entry> _allEntries = new List<Entry>();
        private List<Entry> _filteredEntries = new List<Entry>();

        // Настройки
        private AppSettings _settings = new AppSettings();
        private string _settingsFile = "settings.json";

        // Активная кнопка меню
        private Button _activeButton;
        private bool _isAuthenticated = false;

        public MainForm()
        {
            InitializeComponent();
            LoadSettings();
            ApplyTheme(_settings.Theme);
            ApplyLanguage(_settings.Language);
            this.Load += MainForm_Load;
            ShowPanel(panelWelcome);
            SetActiveButton(btnHome);
        }

        // ===================== НАСТРОЙКИ =====================

        private void LoadSettings()
        {
            try
            {
                if (File.Exists(_settingsFile))
                {
                    string json = File.ReadAllText(_settingsFile);
                    _settings = JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
                }
            }
            catch { /* если файл повреждён, используем значения по умолчанию */ }
        }

        private void SaveSettings()
        {
            try
            {
                string json = JsonSerializer.Serialize(_settings, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_settingsFile, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения настроек: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyTheme(string theme)
        {
            Color backColor, foreColor, panelBack, gridBack, gridHeaderBack, gridHeaderFore, gridCellFore, gridRowBack;
            Color textSecondary, accentColor, buttonBack, buttonFore;

            if (theme == "Light")
            {
                backColor = Color.FromArgb(240, 241, 242);   // #f0f1f2
                foreColor = Color.FromArgb(30, 30, 30);
                panelBack = Color.FromArgb(220, 221, 222);
                gridBack = Color.FromArgb(240, 241, 242);
                gridHeaderBack = Color.FromArgb(200, 201, 202);
                gridHeaderFore = Color.FromArgb(30, 30, 30);
                gridCellFore = Color.FromArgb(30, 30, 30);
                gridRowBack = Color.FromArgb(240, 241, 242);
                textSecondary = Color.FromArgb(80, 80, 80);
                accentColor = Color.FromArgb(245, 166, 35);
                buttonBack = Color.FromArgb(66, 69, 73);    // #424549
                buttonFore = Color.White;
            }
            else // Dark
            {
                backColor = Color.FromArgb(66, 69, 73);      // #424549
                foreColor = Color.FromArgb(232, 232, 240);
                panelBack = Color.FromArgb(50, 53, 57);
                gridBack = Color.FromArgb(66, 69, 73);
                gridHeaderBack = Color.FromArgb(56, 59, 63);
                gridHeaderFore = Color.FromArgb(232, 232, 240);
                gridCellFore = Color.FromArgb(232, 232, 240);
                gridRowBack = Color.FromArgb(66, 69, 73);
                textSecondary = Color.FromArgb(180, 180, 190);
                accentColor = Color.FromArgb(245, 166, 35);
                buttonBack = Color.FromArgb(245, 166, 35);
                buttonFore = Color.FromArgb(13, 13, 26);
            }

            // Применяем к форме и панелям
            this.BackColor = backColor;
            this.ForeColor = foreColor;
            panelLeft.BackColor = panelBack;
            panelRight.BackColor = backColor;
            panelWelcome.BackColor = backColor;
            panelPasswords.BackColor = backColor;
            panelSettings.BackColor = backColor;

            // Заголовки
            lblTitle.ForeColor = foreColor;
            lblWelcome.ForeColor = foreColor;
            lblStats.ForeColor = textSecondary;
            lblWeakPasswords.ForeColor = Color.FromArgb(255, 107, 107);
            lblDuplicatePasswords.ForeColor = Color.FromArgb(255, 165, 0);
            lblSettingsTitle.ForeColor = foreColor;
            lblLanguage.ForeColor = foreColor;
            lblTheme.ForeColor = foreColor;

            // Кнопки меню – неактивный цвет #7AB5F5, активный #C08DF0
            Color menuInactiveColor = Color.FromArgb(0x7A, 0xB5, 0xF5);
            Color menuInactiveFore = Color.Black;
            Button[] menuButtons = { btnHome, btnPasswords, btnLeaks, btnSettings };
            foreach (var btn in menuButtons)
            {
                btn.BackColor = menuInactiveColor;
                btn.ForeColor = menuInactiveFore;
                btn.FlatStyle = FlatStyle.Flat;
                btn.Font = new Font("Segoe UI", 10F);
            }
            // Активная кнопка будет перекрашена в SetActiveButton
            SetActiveButton(_activeButton ?? btnHome);

            // ===== КНОПКИ НА ГЛАВНОЙ ПАНЕЛИ =====
            // Обновить статистику – голубой
            btnRefreshStats.BackColor = Color.FromArgb(0x7A, 0xB5, 0xF5);
            btnRefreshStats.ForeColor = Color.White;

            // Экспорт CSV – фиолетовый
            btnExport.BackColor = Color.FromArgb(0xC0, 0x8D, 0xF0);
            btnExport.ForeColor = Color.White;

            // Импорт – фиолетовый
            btnImportSimple.BackColor = Color.FromArgb(0xC0, 0x8D, 0xF0);
            btnImportSimple.ForeColor = Color.White;

            // Редактировать – голубой
            btnEdit.BackColor = Color.FromArgb(0x7A, 0xB5, 0xF5);
            btnEdit.ForeColor = Color.White;

            // Просмотр – голубой
            btnView.BackColor = Color.FromArgb(0x7A, 0xB5, 0xF5);
            btnView.ForeColor = Color.White;

            // ===== КНОПКИ НА ПАНЕЛИ ПАРОЛЕЙ =====
            // Импорт CSV – фиолетовый
            btnImport.BackColor = Color.FromArgb(0xC0, 0x8D, 0xF0);
            btnImport.ForeColor = Color.White;

            // Проверить утечки – голубой
            btnCheckLeaks.BackColor = Color.FromArgb(0x7A, 0xB5, 0xF5);
            btnCheckLeaks.ForeColor = Color.White;

            // Автосмена – голубой
            btnRotateAll.BackColor = Color.FromArgb(0x7A, 0xB5, 0xF5);
            btnRotateAll.ForeColor = Color.White;

            // ===== ОСТАЛЬНЫЕ ЭЛЕМЕНТЫ =====
            // Поле поиска
            txtSearch.BackColor = buttonBack;
            txtSearch.ForeColor = foreColor;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;

            // DataGridView
            dataGridView1.BackgroundColor = gridBack;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = gridHeaderBack;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = gridHeaderFore;
            dataGridView1.DefaultCellStyle.BackColor = gridRowBack;
            dataGridView1.DefaultCellStyle.ForeColor = gridCellFore;
            dataGridView1.RowHeadersDefaultCellStyle.BackColor = gridRowBack;
            dataGridView1.RowHeadersDefaultCellStyle.ForeColor = gridCellFore;
            dataGridView1.GridColor = gridHeaderBack;

            // Настройки – элементы
            cmbLanguage.BackColor = buttonBack;
            cmbLanguage.ForeColor = foreColor;
            radioLight.ForeColor = foreColor;
            radioDark.ForeColor = foreColor;
            chkAutoCheckLeaks.ForeColor = foreColor;
            chkShowPasswords.ForeColor = foreColor;
            btnSaveSettings.BackColor = accentColor;
            btnSaveSettings.ForeColor = buttonFore;

            // Кнопка выхода
            btnExit.BackColor = accentColor;
            btnExit.ForeColor = buttonFore;
        }

        private void ApplyLanguage(string lang)
        {
            if (lang == "en")
            {
                lblWelcome.Text = "Welcome to TitanVault!";
                lblStats.Text = $"Loaded entries: {_allEntries.Count}";
                lblWeakPasswords.Text = $"Weak passwords: {GetWeakCount()}";
                lblDuplicatePasswords.Text = $"Duplicate passwords: {GetDuplicateCount()}";
                btnRefreshStats.Text = "Refresh stats";
                btnExport.Text = "📤 Export CSV";
                btnImportSimple.Text = "📥 Import";
                btnEdit.Text = "✏️ Edit";
                btnView.Text = "👁️ View";
                btnHome.Text = "🏠 Home";
                btnPasswords.Text = "🔑 Passwords";
                btnLeaks.Text = "⚠️ Leaks";
                btnSettings.Text = "⚙️ Settings";
                btnExit.Text = "Exit";
                lblSettingsTitle.Text = "⚙️ Settings";
                lblLanguage.Text = "Language:";
                cmbLanguage.Text = "English";
                lblTheme.Text = "Theme:";
                radioLight.Text = "Light";
                radioDark.Text = "Dark";
                chkAutoCheckLeaks.Text = "Auto-check leaks at startup";
                chkShowPasswords.Text = "Show passwords in table (unsafe)";
                btnSaveSettings.Text = "💾 Save settings";
                txtSearch.Text = "Search...";
                btnImport.Text = "Import CSV";
                btnCheckLeaks.Text = "Check leaks";
                btnRotateAll.Text = "Auto-rotate";
                this.Text = "TitanVault";
            }
            else // русский
            {
                lblWelcome.Text = "Добро пожаловать в TitanVault!";
                lblStats.Text = $"Загружено записей: {_allEntries.Count}";
                lblWeakPasswords.Text = $"Слабых паролей: {GetWeakCount()}";
                lblDuplicatePasswords.Text = $"Повторяющихся паролей: {GetDuplicateCount()}";
                btnRefreshStats.Text = "Обновить статистику";
                btnExport.Text = "📤 Экспорт CSV";
                btnImportSimple.Text = "📥 Импорт";
                btnEdit.Text = "✏️ Редактировать";
                btnView.Text = "👁️ Просмотр";
                btnHome.Text = "🏠 Главная";
                btnPasswords.Text = "🔑 Пароли";
                btnLeaks.Text = "⚠️ Утечки";
                btnSettings.Text = "⚙️ Настройки";
                btnExit.Text = "Выйти";
                lblSettingsTitle.Text = "⚙️ Настройки";
                lblLanguage.Text = "Язык:";
                cmbLanguage.Text = "Русский";
                lblTheme.Text = "Тема:";
                radioLight.Text = "Светлая";
                radioDark.Text = "Тёмная";
                chkAutoCheckLeaks.Text = "Автоматически проверять утечки при запуске";
                chkShowPasswords.Text = "Показывать пароли в таблице (небезопасно)";
                btnSaveSettings.Text = "💾 Сохранить настройки";
                txtSearch.Text = "Поиск...";
                btnImport.Text = "Импорт CSV";
                btnCheckLeaks.Text = "Проверить утечки";
                btnRotateAll.Text = "Автосмена";
                this.Text = "TitanVault";
            }
        }

        private int GetWeakCount()
        {
            if (_allEntries == null) return 0;
            int count = 0;
            foreach (var e in _allEntries)
                if (PasswordChecker.CalculateEntropy(e.Password) < 40 || PasswordChecker.IsCommon(e.Password))
                    count++;
            return count;
        }

        private int GetDuplicateCount()
        {
            if (_allEntries == null) return 0;
            var duplicates = PasswordChecker.FindDuplicates(_allEntries);
            return duplicates.Sum(g => g.Urls.Count - 1);
        }

        private void btnSaveSettings_Click(object sender, EventArgs e)
        {
            _settings.Theme = radioLight.Checked ? "Light" : "Dark";
            _settings.Language = cmbLanguage.Text == "English" ? "en" : "ru";
            _settings.AutoCheckLeaks = chkAutoCheckLeaks.Checked;
            _settings.ShowPasswords = chkShowPasswords.Checked;
            SaveSettings();
            ApplyTheme(_settings.Theme);
            ApplyLanguage(_settings.Language);
            MessageBox.Show("Настройки сохранены и применены.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ===================== ОБЩИЕ МЕТОДЫ =====================

        private void SetActiveButton(Button activeButton)
        {
            _activeButton = activeButton;

            Color inactiveColor = Color.FromArgb(0x7A, 0xB5, 0xF5);
            Color inactiveFore = Color.Black;
            Color activeColor = Color.FromArgb(0xC0, 0x8D, 0xF0);
            Color activeFore = Color.White;

            Button[] menuButtons = { btnHome, btnPasswords, btnLeaks, btnSettings };
            foreach (var btn in menuButtons)
            {
                if (btn == activeButton)
                {
                    btn.BackColor = activeColor;
                    btn.ForeColor = activeFore;
                    btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                }
                else
                {
                    btn.BackColor = inactiveColor;
                    btn.ForeColor = inactiveFore;
                    btn.Font = new Font("Segoe UI", 10F);
                }
                btn.FlatStyle = FlatStyle.Flat;
            }
        }

        private void ShowPanel(Panel panel)
        {
            panelWelcome.Visible = false;
            panelPasswords.Visible = false;
            panelSettings.Visible = false;
            panel.Visible = true;
            panel.BringToFront();
        }

        private async void MainForm_Load(object sender, EventArgs e)
        {
            // 1. Применяем тему и язык (если они уже загружены)
            ApplyTheme(_settings.Theme);
            ApplyLanguage(_settings.Language);

            // 2. Проверка авторизации
            if (!_isAuthenticated)
            {
                using (var loginForm = new LoginForm())
                {
                    var result = loginForm.ShowDialog();
                    if (result != DialogResult.OK)
                    {
                        // Пользователь закрыл окно входа или нажал Отмена
                        Application.Exit();
                        return;
                    }
                    // Вход успешен – можно получить данные пользователя, если нужно
                    // var user = loginForm.AuthenticatedUser; // если вы добавили свойство
                    _isAuthenticated = true;
                }
            }

            // 3. Теперь можно показать приветствие (опционально)
            // MessageBox.Show("Добро пожаловать!", "Приветствие", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // 4. Запрос мастер-пароля (как было)
            string pwd = ShowPasswordDialog();
            if (string.IsNullOrEmpty(pwd))
            {
                Application.Exit();
                return;
            }
            _masterPassword = pwd;

            try
            {
                _db = new DatabaseContext("vault.db", _masterPassword);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка открытия базы данных: {ex.Message}", "Критическая ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
                return;
            }

            if (!await CheckGeoLocationAsync())
            {
                MessageBox.Show("Доступ запрещён: ваше местоположение не разрешено.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
                return;
            }

            LoadEntries();
            UpdateStatistics();
            if (_settings.AutoCheckLeaks)
                btnCheckLeaks_Click(null, null);
        }

        private string ShowPasswordDialog()
        {
            using (var dialog = new PasswordDialog())
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                    return dialog.Password;
                return null;
            }
        }

        private async Task<bool> CheckGeoLocationAsync()
        {
            var rules = _db.GetGeoRules();
            if (rules == null || rules.Count == 0) return true;
            using var geo = new GeoLocationService();
            var loc = await geo.GetCurrentLocationAsync();
            return GeoWhitelistManager.IsLocationAllowed(loc, rules);
        }

        private void LoadEntries()
        {
            try
            {
                _allEntries = _db.GetAllEntries();
                _filteredEntries = new List<Entry>(_allEntries);
                RefreshGrid();
                UpdateStatistics();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}\nВозможно, неверный мастер-пароль.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshGrid()
        {
            dataGridView1.DataSource = null;
            dataGridView1.Columns.Clear();

            var displayList = _filteredEntries.Select(e => new
            {
                e.Id,
                URL = e.Url,
                Логин = e.Username,
                Пароль = _settings.ShowPasswords ? e.Password : "••••••••",
                Заметки = e.Notes ?? ""
            }).ToList();

            dataGridView1.DataSource = displayList;
            if (dataGridView1.Columns["Id"] != null)
                dataGridView1.Columns["Id"].Visible = false;

            dataGridView1.Refresh();
            ApplyLanguage(_settings.Language);
        }

        private void UpdateStatistics()
        {
            if (_allEntries == null || _allEntries.Count == 0)
            {
                lblWeakPasswords.Text = _settings.Language == "en" ? "Weak passwords: 0" : "Слабых паролей: 0";
                lblDuplicatePasswords.Text = _settings.Language == "en" ? "Duplicate passwords: 0" : "Повторяющихся паролей: 0";
                return;
            }
            int weakCount = 0;
            foreach (var e in _allEntries)
                if (PasswordChecker.CalculateEntropy(e.Password) < 40 || PasswordChecker.IsCommon(e.Password))
                    weakCount++;
            var duplicates = PasswordChecker.FindDuplicates(_allEntries);
            int duplicateCount = duplicates.Sum(g => g.Urls.Count - 1);

            lblWeakPasswords.Text = _settings.Language == "en" ? $"Weak passwords: {weakCount}" : $"Слабых паролей: {weakCount}";
            lblDuplicatePasswords.Text = _settings.Language == "en" ? $"Duplicate passwords: {duplicateCount}" : $"Повторяющихся паролей: {duplicateCount}";
        }

        // ===================== ОБРАБОТЧИКИ ГЛАВНОЙ ПАНЕЛИ =====================

        private void btnRefreshStats_Click(object sender, EventArgs e)
        {
            UpdateStatistics();
            MessageBox.Show(_settings.Language == "en" ? "Statistics updated." : "Статистика обновлена.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (_allEntries == null || _allEntries.Count == 0)
            {
                MessageBox.Show(_settings.Language == "en" ? "No entries to export." : "Нет записей для экспорта.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "CSV files (*.csv)|*.csv";
                dialog.FileName = "TitanVault_Export.csv";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (var writer = new StreamWriter(dialog.FileName))
                        {
                            writer.WriteLine("URL,Username,Password,Notes");
                            foreach (var entry in _allEntries)
                            {
                                string url = EscapeCsv(entry.Url);
                                string user = EscapeCsv(entry.Username);
                                string pass = EscapeCsv(entry.Password);
                                string notes = EscapeCsv(entry.Notes);
                                writer.WriteLine($"{url},{user},{pass},{notes}");
                            }
                        }
                        MessageBox.Show(_settings.Language == "en" ? $"Exported {_allEntries.Count} entries to file:\n{dialog.FileName}" : $"Экспортировано {_allEntries.Count} записей в файл:\n{dialog.FileName}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private string EscapeCsv(string text)
        {
            if (string.IsNullOrEmpty(text)) return "";
            if (text.Contains(',') || text.Contains('"') || text.Contains('\n'))
                return $"\"{text.Replace("\"", "\"\"")}\"";
            return text;
        }

        private void btnImportSimple_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Multiselect = true;
                dialog.Filter = "All supported files (*.csv;*.json)|*.csv;*.json|CSV files (*.csv)|*.csv|JSON files (*.json)|*.json";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    List<Entry> imported = new List<Entry>();
                    foreach (var file in dialog.FileNames)
                    {
                        try
                        {
                            string ext = Path.GetExtension(file).ToLowerInvariant();
                            List<Entry> parsed;
                            if (ext == ".csv") parsed = ImportFromCsv(file);
                            else if (ext == ".json") parsed = ImportFromJson(file);
                            else throw new NotSupportedException("Unsupported format.");
                            imported.AddRange(parsed);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Error importing {file}: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                    if (imported.Count > 0)
                    {
                        var merged = Merger.Merge(new List<List<Entry>> { imported });
                        foreach (var entry in merged) _db.AddEntry(entry);
                        LoadEntries();
                        MessageBox.Show($"{(_settings.Language == "en" ? "Imported" : "Импортировано")} {merged.Count} {(_settings.Language == "en" ? "entries." : "записей.")}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private List<Entry> ImportFromCsv(string filePath)
        {
            var importer = new CsvImporter();
            return importer.Import(filePath);
        }

        private List<Entry> ImportFromJson(string filePath)
        {
            string json = File.ReadAllText(filePath);
            var entries = new List<Entry>();
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            if (root.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in root.EnumerateArray())
                {
                    string url = GetJsonString(item, "url", "uri", "website", "web");
                    string user = GetJsonString(item, "username", "login", "user", "email");
                    string pass = GetJsonString(item, "password", "pass", "pwd");
                    string notes = GetJsonString(item, "notes", "note", "comment");
                    if (!string.IsNullOrEmpty(url) && !string.IsNullOrEmpty(pass))
                        entries.Add(new Entry { Url = url, Username = user ?? "", Password = pass, Notes = notes ?? "" });
                }
            }
            else if (root.ValueKind == JsonValueKind.Object && root.TryGetProperty("items", out var items) && items.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in items.EnumerateArray())
                {
                    string url = GetJsonString(item, "url", "uri", "website", "web");
                    string user = GetJsonString(item, "username", "login", "user", "email");
                    string pass = GetJsonString(item, "password", "pass", "pwd");
                    string notes = GetJsonString(item, "notes", "note", "comment");
                    if (!string.IsNullOrEmpty(url) && !string.IsNullOrEmpty(pass))
                        entries.Add(new Entry { Url = url, Username = user ?? "", Password = pass, Notes = notes ?? "" });
                }
            }
            return entries;
        }

        private string GetJsonString(JsonElement element, params string[] keys)
        {
            foreach (var key in keys)
                if (element.TryGetProperty(key, out var prop) && prop.ValueKind == JsonValueKind.String)
                    return prop.GetString();
            return null;
        }

        private void lblWeakPasswords_Click(object sender, EventArgs e)
        {
            if (_allEntries.Count == 0) return;
            var weak = _allEntries.Where(entry =>
                PasswordChecker.CalculateEntropy(entry.Password) < 40 ||
                PasswordChecker.IsCommon(entry.Password)
            ).ToList();
            if (weak.Count == 0)
            {
                MessageBox.Show(_settings.Language == "en" ? "No weak passwords." : "Слабых паролей нет.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            _filteredEntries = weak;
            RefreshGrid();
            ShowPanel(panelPasswords);
            SetActiveButton(btnPasswords);
        }

        private void lblDuplicatePasswords_Click(object sender, EventArgs e)
        {
            if (_allEntries.Count == 0) return;
            var duplicates = PasswordChecker.FindDuplicates(_allEntries);
            if (duplicates.Count == 0)
            {
                MessageBox.Show(_settings.Language == "en" ? "No duplicate passwords." : "Повторяющихся паролей нет.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var dupPasswords = duplicates.Select(d => d.Password).ToHashSet();
            var dupList = _allEntries.Where(entry => dupPasswords.Contains(entry.Password)).ToList();
            _filteredEntries = dupList;
            RefreshGrid();
            ShowPanel(panelPasswords);
            SetActiveButton(btnPasswords);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (_allEntries.Count == 0)
            {
                MessageBox.Show(_settings.Language == "en" ? "No entries to edit." : "Нет записей для редактирования.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var entry = SelectEntryDialog(_settings.Language == "en" ? "Select entry to edit" : "Выберите запись для редактирования");
            if (entry == null) return;
            EditEntryDialog(entry);
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            if (_allEntries.Count == 0)
            {
                MessageBox.Show(_settings.Language == "en" ? "No entries to view." : "Нет записей для просмотра.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var entry = SelectEntryDialog(_settings.Language == "en" ? "Select entry to view" : "Выберите запись для просмотра");
            if (entry == null) return;
            MessageBox.Show($"URL: {entry.Url}\nLogin: {entry.Username}\nPassword: {entry.Password}\nNotes: {entry.Notes}",
                            _settings.Language == "en" ? "View entry" : "Просмотр записи",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private Entry SelectEntryDialog(string caption)
        {
            using (var form = new Form())
            {
                form.Text = caption;
                form.Size = new Size(400, 150);
                form.StartPosition = FormStartPosition.CenterParent;
                form.BackColor = this.BackColor;
                form.ForeColor = this.ForeColor;

                var combo = new ComboBox
                {
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    Location = new Point(20, 20),
                    Size = new Size(340, 25),
                    BackColor = Color.FromArgb(37, 37, 64),
                    ForeColor = this.ForeColor,
                    FlatStyle = FlatStyle.Flat,
                    DisplayMember = "Display",
                    ValueMember = "Entry"
                };
                var list = _allEntries.Select(e => new { Display = $"{e.Url} ({e.Username})", Entry = e }).ToList();
                combo.DataSource = list;

                var btnOk = new Button
                {
                    Text = _settings.Language == "en" ? "Select" : "Выбрать",
                    Location = new Point(20, 60),
                    Size = new Size(100, 30),
                    BackColor = Color.FromArgb(245, 166, 35),
                    ForeColor = Color.FromArgb(13, 13, 26),
                    FlatStyle = FlatStyle.Flat,
                    DialogResult = DialogResult.OK
                };
                var btnCancel = new Button
                {
                    Text = _settings.Language == "en" ? "Cancel" : "Отмена",
                    Location = new Point(140, 60),
                    Size = new Size(100, 30),
                    BackColor = Color.FromArgb(40, 40, 60),
                    ForeColor = Color.FromArgb(200, 200, 210),
                    FlatStyle = FlatStyle.Flat,
                    DialogResult = DialogResult.Cancel
                };

                form.Controls.Add(combo);
                form.Controls.Add(btnOk);
                form.Controls.Add(btnCancel);

                if (form.ShowDialog() == DialogResult.OK)
                {
                    dynamic selected = combo.SelectedItem;
                    return selected.Entry;
                }
                return null;
            }
        }

        private void EditEntryDialog(Entry entry)
        {
            using (var form = new Form())
            {
                form.Text = _settings.Language == "en" ? "Edit entry" : "Редактирование записи";
                form.Size = new Size(450, 300);
                form.StartPosition = FormStartPosition.CenterParent;
                form.BackColor = this.BackColor;
                form.ForeColor = this.ForeColor;

                var lblUrl = new Label { Text = "URL:", Location = new Point(20, 20), AutoSize = true };
                var txtUrl = new TextBox { Text = entry.Url, Location = new Point(80, 18), Width = 330, BackColor = Color.FromArgb(37, 37, 64), ForeColor = this.ForeColor, BorderStyle = BorderStyle.FixedSingle };
                var lblUser = new Label { Text = _settings.Language == "en" ? "Login:" : "Логин:", Location = new Point(20, 55), AutoSize = true };
                var txtUser = new TextBox { Text = entry.Username, Location = new Point(80, 53), Width = 330, BackColor = Color.FromArgb(37, 37, 64), ForeColor = this.ForeColor, BorderStyle = BorderStyle.FixedSingle };
                var lblPass = new Label { Text = _settings.Language == "en" ? "Password:" : "Пароль:", Location = new Point(20, 90), AutoSize = true };
                var txtPass = new TextBox { Text = entry.Password, Location = new Point(80, 88), Width = 330, BackColor = Color.FromArgb(37, 37, 64), ForeColor = this.ForeColor, BorderStyle = BorderStyle.FixedSingle, UseSystemPasswordChar = true };
                var lblNotes = new Label { Text = _settings.Language == "en" ? "Notes:" : "Заметки:", Location = new Point(20, 125), AutoSize = true };
                var txtNotes = new TextBox { Text = entry.Notes, Location = new Point(80, 123), Width = 330, Height = 60, Multiline = true, BackColor = Color.FromArgb(37, 37, 64), ForeColor = this.ForeColor, BorderStyle = BorderStyle.FixedSingle };

                var btnSave = new Button
                {
                    Text = _settings.Language == "en" ? "Save" : "Сохранить",
                    Location = new Point(20, 200),
                    Size = new Size(100, 30),
                    BackColor = Color.FromArgb(81, 207, 102),
                    ForeColor = Color.FromArgb(13, 13, 26),
                    FlatStyle = FlatStyle.Flat
                };
                var btnCancel = new Button
                {
                    Text = _settings.Language == "en" ? "Cancel" : "Отмена",
                    Location = new Point(140, 200),
                    Size = new Size(100, 30),
                    BackColor = Color.FromArgb(40, 40, 60),
                    ForeColor = Color.FromArgb(200, 200, 210),
                    FlatStyle = FlatStyle.Flat,
                    DialogResult = DialogResult.Cancel
                };

                btnSave.Click += (s, ev) =>
                {
                    entry.Url = txtUrl.Text;
                    entry.Username = txtUser.Text;
                    entry.Password = txtPass.Text;
                    entry.Notes = txtNotes.Text;
                    _db.UpdateEntry(entry);
                    LoadEntries();
                    form.Close();
                    MessageBox.Show(_settings.Language == "en" ? "Entry updated." : "Запись обновлена.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                };

                form.Controls.Add(lblUrl);
                form.Controls.Add(txtUrl);
                form.Controls.Add(lblUser);
                form.Controls.Add(txtUser);
                form.Controls.Add(lblPass);
                form.Controls.Add(txtPass);
                form.Controls.Add(lblNotes);
                form.Controls.Add(txtNotes);
                form.Controls.Add(btnSave);
                form.Controls.Add(btnCancel);
                form.ShowDialog();
            }
        }

        // ===================== ОБРАБОТЧИКИ ПАНЕЛИ ПАРОЛЕЙ =====================

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string query = txtSearch.Text.ToLowerInvariant();
            if (string.IsNullOrWhiteSpace(query) || query == (_settings.Language == "en" ? "search..." : "поиск..."))
                _filteredEntries = new List<Entry>(_allEntries);
            else
                _filteredEntries = _allEntries.Where(ent =>
                    ent.Url.ToLowerInvariant().Contains(query) ||
                    (ent.Username?.ToLowerInvariant().Contains(query) ?? false) ||
                    (ent.Notes?.ToLowerInvariant().Contains(query) ?? false)
                ).ToList();
            RefreshGrid();
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Multiselect = true;
                dialog.Filter = "CSV files (*.csv)|*.csv";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    var importer = new CsvImporter();
                    var allRecords = new List<List<Entry>>();
                    try
                    {
                        foreach (var file in dialog.FileNames)
                            allRecords.Add(importer.Import(file));
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    var merged = Merger.Merge(allRecords);
                    foreach (var entry in merged)
                        _db.AddEntry(entry);
                    LoadEntries();
                    MessageBox.Show($"{(_settings.Language == "en" ? "Imported" : "Импортировано")} {merged.Count} {(_settings.Language == "en" ? "entries." : "записей.")}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private async void btnCheckLeaks_Click(object sender, EventArgs e)
        {
            var compromised = new List<string>();
            foreach (var entry in _allEntries)
            {
                int count = await _hibp.CheckPasswordAsync(entry.Password);
                if (count > 0)
                    compromised.Add($"{entry.Url} – {(count > 1 ? count + " times" : "once")}");
            }
            if (compromised.Any())
                MessageBox.Show(string.Join("\n", compromised), _settings.Language == "en" ? "Leaks found" : "Утечки", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else
                MessageBox.Show(_settings.Language == "en" ? "All passwords are safe." : "Все пароли безопасны.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private async void btnRotateAll_Click(object sender, EventArgs e)
        {
            int successCount = 0;
            foreach (var entry in _allEntries)
            {
                string newPwd = GenerateStrongPassword();
                var rotator = new PasswordRotator(entry, newPwd);
                bool ok = await rotator.RotateAsync();
                if (ok)
                {
                    entry.Password = newPwd;
                    _db.UpdateEntry(entry);
                    successCount++;
                }
            }
            LoadEntries();
            MessageBox.Show($"{(_settings.Language == "en" ? "Updated" : "Обновлено")} {successCount} {(_settings.Language == "en" ? "passwords." : "паролей.")}", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dataGridView1.Rows[e.RowIndex];
            if (row.DataBoundItem == null) return;
            dynamic item = row.DataBoundItem;
            int id = item.Id;
            var entry = _allEntries.FirstOrDefault(x => x.Id == id);
            if (entry != null)
            {
                Clipboard.SetText(entry.Password);
                MessageBox.Show(_settings.Language == "en" ? "Password copied to clipboard." : "Пароль скопирован в буфер обмена.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private string GenerateStrongPassword(int length = 16)
        {
            const string chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$%^&*()_-+=<>?";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, length).Select(s => s[random.Next(s.Length)]).ToArray());
        }

        // ===================== ПЕРЕКЛЮЧЕНИЕ МЕЖДУ ПАНЕЛЯМИ =====================

        private void btnHome_Click(object sender, EventArgs e)
        {
            ShowPanel(panelWelcome);
            SetActiveButton(btnHome);
        }

        private void btnPasswords_Click(object sender, EventArgs e)
        {
            _filteredEntries = new List<Entry>(_allEntries);
            RefreshGrid();
            ShowPanel(panelPasswords);
            SetActiveButton(btnPasswords);
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            ShowPanel(panelSettings);
            SetActiveButton(btnSettings);
            radioLight.Checked = _settings.Theme == "Light";
            radioDark.Checked = _settings.Theme == "Dark";
            cmbLanguage.Text = _settings.Language == "en" ? "English" : "Русский";
            chkAutoCheckLeaks.Checked = _settings.AutoCheckLeaks;
            chkShowPasswords.Checked = _settings.ShowPasswords;
        }

        private void btnLeaks_Click(object sender, EventArgs e)
        {
            MessageBox.Show(_settings.Language == "en" ? "Leaks section is under development." : "Раздел Утечки в разработке.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            SetActiveButton(btnLeaks);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // ===================== ВСПОМОГАТЕЛЬНЫЙ КЛАСС НАСТРОЕК =====================

        public class AppSettings
        {
            public string Theme { get; set; } = "Dark";
            public string Language { get; set; } = "ru";
            public bool AutoCheckLeaks { get; set; } = false;
            public bool ShowPasswords { get; set; } = false;
        }
    }
}