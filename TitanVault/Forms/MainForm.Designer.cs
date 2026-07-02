namespace TitanVault.WinForms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        // Левая панель
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Button btnPasswords;
        private System.Windows.Forms.Button btnLeaks;
        private System.Windows.Forms.Button btnSettings;

        // Правая панель (контейнер)
        private System.Windows.Forms.Panel panelRight;

        // Приветственная панель
        private System.Windows.Forms.Panel panelWelcome;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblStats;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnRefreshStats;
        private System.Windows.Forms.Label lblWeakPasswords;
        private System.Windows.Forms.Label lblDuplicatePasswords;
        private System.Windows.Forms.Button btnImportSimple;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnView;

        // Панель паролей
        private System.Windows.Forms.Panel panelPasswords;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnImport;
        private System.Windows.Forms.Button btnCheckLeaks;
        private System.Windows.Forms.Button btnRotateAll;
        private System.Windows.Forms.DataGridView dataGridView1;

        // Панель настроек
        private System.Windows.Forms.Panel panelSettings;
        private System.Windows.Forms.Label lblSettingsTitle;
        private System.Windows.Forms.Label lblLanguage;
        private System.Windows.Forms.ComboBox cmbLanguage;
        private System.Windows.Forms.Label lblTheme;
        private System.Windows.Forms.RadioButton radioLight;
        private System.Windows.Forms.RadioButton radioDark;
        private System.Windows.Forms.CheckBox chkAutoCheckLeaks;
        private System.Windows.Forms.CheckBox chkShowPasswords;
        private System.Windows.Forms.Button btnSaveSettings;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelLeft = new System.Windows.Forms.Panel();
            this.panelRight = new System.Windows.Forms.Panel();
            this.panelWelcome = new System.Windows.Forms.Panel();
            this.panelPasswords = new System.Windows.Forms.Panel();
            this.panelSettings = new System.Windows.Forms.Panel();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnImport = new System.Windows.Forms.Button();
            this.btnCheckLeaks = new System.Windows.Forms.Button();
            this.btnRotateAll = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnHome = new System.Windows.Forms.Button();
            this.btnPasswords = new System.Windows.Forms.Button();
            this.btnLeaks = new System.Windows.Forms.Button();
            this.btnSettings = new System.Windows.Forms.Button();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblStats = new System.Windows.Forms.Label();
            this.btnExport = new System.Windows.Forms.Button();
            this.btnRefreshStats = new System.Windows.Forms.Button();
            this.lblWeakPasswords = new System.Windows.Forms.Label();
            this.lblDuplicatePasswords = new System.Windows.Forms.Label();
            this.btnImportSimple = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnView = new System.Windows.Forms.Button();
            // Настройки
            this.lblSettingsTitle = new System.Windows.Forms.Label();
            this.lblLanguage = new System.Windows.Forms.Label();
            this.cmbLanguage = new System.Windows.Forms.ComboBox();
            this.lblTheme = new System.Windows.Forms.Label();
            this.radioLight = new System.Windows.Forms.RadioButton();
            this.radioDark = new System.Windows.Forms.RadioButton();
            this.chkAutoCheckLeaks = new System.Windows.Forms.CheckBox();
            this.chkShowPasswords = new System.Windows.Forms.CheckBox();
            this.btnSaveSettings = new System.Windows.Forms.Button();

            this.panelLeft.SuspendLayout();
            this.panelRight.SuspendLayout();
            this.panelWelcome.SuspendLayout();
            this.panelPasswords.SuspendLayout();
            this.panelSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();

            // ===== panelLeft =====
            this.panelLeft.BackColor = System.Drawing.Color.FromArgb(26, 26, 46);
            this.panelLeft.Controls.Add(this.btnExit);
            this.panelLeft.Controls.Add(this.lblTitle);
            this.panelLeft.Controls.Add(this.btnHome);
            this.panelLeft.Controls.Add(this.btnPasswords);
            this.panelLeft.Controls.Add(this.btnLeaks);
            this.panelLeft.Controls.Add(this.btnSettings);
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Size = new System.Drawing.Size(200, this.ClientSize.Height);
            this.panelLeft.TabIndex = 0;

            this.lblTitle.AutoSize = false;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(232, 232, 240);
            this.lblTitle.Location = new System.Drawing.Point(10, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(180, 50);
            this.lblTitle.Text = "🔒 TitanVault";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // Кнопки меню
            this.btnHome.BackColor = System.Drawing.Color.FromArgb(245, 166, 35);
            this.btnHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHome.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnHome.ForeColor = System.Drawing.Color.FromArgb(13, 13, 26);
            this.btnHome.Location = new System.Drawing.Point(10, 90);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(180, 35);
            this.btnHome.Text = "🏠 Главная";
            this.btnHome.UseVisualStyleBackColor = false;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);

            this.btnPasswords.BackColor = System.Drawing.Color.FromArgb(40, 40, 60);
            this.btnPasswords.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPasswords.Font = new System.Drawing.Font("Monospace", 10F);
            this.btnPasswords.ForeColor = System.Drawing.Color.FromArgb(200, 200, 210);
            this.btnPasswords.Location = new System.Drawing.Point(10, 130);
            this.btnPasswords.Name = "btnPasswords";
            this.btnPasswords.Size = new System.Drawing.Size(180, 35);
            this.btnPasswords.Text = "🔑 Пароли";
            this.btnPasswords.UseVisualStyleBackColor = false;
            this.btnPasswords.Click += new System.EventHandler(this.btnPasswords_Click);

            this.btnLeaks.BackColor = System.Drawing.Color.FromArgb(40, 40, 60);
            this.btnLeaks.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLeaks.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnLeaks.ForeColor = System.Drawing.Color.FromArgb(200, 200, 210);
            this.btnLeaks.Location = new System.Drawing.Point(10, 170);
            this.btnLeaks.Name = "btnLeaks";
            this.btnLeaks.Size = new System.Drawing.Size(180, 35);
            this.btnLeaks.Text = "⚠️ Утечки";
            this.btnLeaks.UseVisualStyleBackColor = false;
            this.btnLeaks.Click += new System.EventHandler(this.btnLeaks_Click);

            this.btnSettings.BackColor = System.Drawing.Color.FromArgb(40, 40, 60);
            this.btnSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSettings.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnSettings.ForeColor = System.Drawing.Color.FromArgb(200, 200, 210);
            this.btnSettings.Location = new System.Drawing.Point(10, 210);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Size = new System.Drawing.Size(180, 35);
            this.btnSettings.Text = "⚙️ Настройки";
            this.btnSettings.UseVisualStyleBackColor = false;
            this.btnSettings.Click += new System.EventHandler(this.btnSettings_Click);

            // btnExit
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(245, 166, 35);
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnExit.ForeColor = System.Drawing.Color.FromArgb(13, 13, 26);
            this.btnExit.Location = new System.Drawing.Point(10, 300);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(180, 40);
            this.btnExit.Text = "Выйти";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);

            // ===== panelRight =====
            this.panelRight.BackColor = System.Drawing.Color.FromArgb(13, 13, 26);
            this.panelRight.Controls.Add(this.panelWelcome);
            this.panelRight.Controls.Add(this.panelPasswords);
            this.panelRight.Controls.Add(this.panelSettings);
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRight.Name = "panelRight";
            this.panelRight.TabIndex = 1;

            // ===== panelWelcome =====
            this.panelWelcome.BackColor = System.Drawing.Color.FromArgb(13, 13, 26);
            this.panelWelcome.Controls.Add(this.lblWelcome);
            this.panelWelcome.Controls.Add(this.lblStats);
            this.panelWelcome.Controls.Add(this.btnExport);
            this.panelWelcome.Controls.Add(this.btnRefreshStats);
            this.panelWelcome.Controls.Add(this.lblWeakPasswords);
            this.panelWelcome.Controls.Add(this.lblDuplicatePasswords);
            this.panelWelcome.Controls.Add(this.btnImportSimple);
            this.panelWelcome.Controls.Add(this.btnEdit);
            this.panelWelcome.Controls.Add(this.btnView);
            this.panelWelcome.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelWelcome.Location = new System.Drawing.Point(0, 0);
            this.panelWelcome.Name = "panelWelcome";
            this.panelWelcome.Size = new System.Drawing.Size(800, 600);
            this.panelWelcome.TabIndex = 0;
            this.panelWelcome.Visible = true;

            this.lblWelcome.Font = new System.Drawing.Font("Monospace", 20F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(232, 232, 240);
            this.lblWelcome.Location = new System.Drawing.Point(50, 30);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(700, 60);
            this.lblWelcome.Text = "Добро пожаловать в TitanVault!";
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblStats.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.lblStats.ForeColor = System.Drawing.Color.FromArgb(144, 144, 168);
            this.lblStats.Location = new System.Drawing.Point(50, 100);
            this.lblStats.Name = "lblStats";
            this.lblStats.Size = new System.Drawing.Size(700, 30);
            this.lblStats.Text = "Загружено записей: 0";
            this.lblStats.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblWeakPasswords.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Underline);
            this.lblWeakPasswords.ForeColor = System.Drawing.Color.FromArgb(255, 107, 107);
            this.lblWeakPasswords.Location = new System.Drawing.Point(50, 140);
            this.lblWeakPasswords.Name = "lblWeakPasswords";
            this.lblWeakPasswords.Size = new System.Drawing.Size(700, 30);
            this.lblWeakPasswords.Text = "Слабых паролей: не проверено";
            this.lblWeakPasswords.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblWeakPasswords.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblWeakPasswords.Click += new System.EventHandler(this.lblWeakPasswords_Click);

            this.lblDuplicatePasswords.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Underline);
            this.lblDuplicatePasswords.ForeColor = System.Drawing.Color.FromArgb(255, 165, 0);
            this.lblDuplicatePasswords.Location = new System.Drawing.Point(50, 180);
            this.lblDuplicatePasswords.Name = "lblDuplicatePasswords";
            this.lblDuplicatePasswords.Size = new System.Drawing.Size(700, 30);
            this.lblDuplicatePasswords.Text = "Повторяющихся паролей: не проверено";
            this.lblDuplicatePasswords.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDuplicatePasswords.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblDuplicatePasswords.Click += new System.EventHandler(this.lblDuplicatePasswords_Click);

            this.btnRefreshStats.BackColor = System.Drawing.Color.FromArgb(74, 144, 226);
            this.btnRefreshStats.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshStats.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRefreshStats.ForeColor = System.Drawing.Color.White;
            this.btnRefreshStats.Location = new System.Drawing.Point(50, 230);
            this.btnRefreshStats.Name = "btnRefreshStats";
            this.btnRefreshStats.Size = new System.Drawing.Size(150, 40);
            this.btnRefreshStats.Text = "Обновить статистику";
            this.btnRefreshStats.UseVisualStyleBackColor = false;
            this.btnRefreshStats.Click += new System.EventHandler(this.btnRefreshStats_Click);

            this.btnExport.BackColor = System.Drawing.Color.FromArgb(81, 207, 102);
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExport.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnExport.ForeColor = System.Drawing.Color.FromArgb(13, 13, 26);
            this.btnExport.Location = new System.Drawing.Point(210, 230);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(140, 40);
            this.btnExport.Text = "📤 Экспорт CSV";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);

            this.btnImportSimple.BackColor = System.Drawing.Color.FromArgb(245, 166, 35);
            this.btnImportSimple.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImportSimple.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnImportSimple.ForeColor = System.Drawing.Color.FromArgb(13, 13, 26);
            this.btnImportSimple.Location = new System.Drawing.Point(360, 230);
            this.btnImportSimple.Name = "btnImportSimple";
            this.btnImportSimple.Size = new System.Drawing.Size(140, 40);
            this.btnImportSimple.Text = "📥 Импорт";
            this.btnImportSimple.UseVisualStyleBackColor = false;
            this.btnImportSimple.Click += new System.EventHandler(this.btnImportSimple_Click);

            this.btnEdit.BackColor = System.Drawing.Color.FromArgb(74, 144, 226);
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnEdit.ForeColor = System.Drawing.Color.White;
            this.btnEdit.Location = new System.Drawing.Point(50, 290);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(140, 40);
            this.btnEdit.Text = "✏️ Редактировать";
            this.btnEdit.UseVisualStyleBackColor = false;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);

            this.btnView.BackColor = System.Drawing.Color.FromArgb(144, 144, 168);
            this.btnView.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnView.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnView.ForeColor = System.Drawing.Color.White;
            this.btnView.Location = new System.Drawing.Point(200, 290);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(140, 40);
            this.btnView.Text = "👁️ Просмотр";
            this.btnView.UseVisualStyleBackColor = false;
            this.btnView.Click += new System.EventHandler(this.btnView_Click);

            // ===== panelPasswords =====
            this.panelPasswords.BackColor = System.Drawing.Color.FromArgb(13, 13, 26);
            this.panelPasswords.Controls.Add(this.txtSearch);
            this.panelPasswords.Controls.Add(this.btnImport);
            this.panelPasswords.Controls.Add(this.btnCheckLeaks);
            this.panelPasswords.Controls.Add(this.btnRotateAll);
            this.panelPasswords.Controls.Add(this.dataGridView1);
            this.panelPasswords.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelPasswords.Location = new System.Drawing.Point(0, 0);
            this.panelPasswords.Name = "panelPasswords";
            this.panelPasswords.Size = new System.Drawing.Size(800, 600);
            this.panelPasswords.TabIndex = 1;
            this.panelPasswords.Visible = false;

            this.txtSearch.BackColor = System.Drawing.Color.FromArgb(37, 37, 64);
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtSearch.ForeColor = System.Drawing.Color.FromArgb(232, 232, 240);
            this.txtSearch.Location = new System.Drawing.Point(10, 15);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(250, 29);
            this.txtSearch.Text = "Поиск...";
            this.txtSearch.Enter += (s, e) => { if (txtSearch.Text == "Поиск...") txtSearch.Text = ""; };
            this.txtSearch.Leave += (s, e) => { if (string.IsNullOrWhiteSpace(txtSearch.Text)) txtSearch.Text = "Поиск..."; };
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);

            this.btnImport.BackColor = System.Drawing.Color.FromArgb(245, 166, 35);
            this.btnImport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImport.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnImport.ForeColor = System.Drawing.Color.FromArgb(13, 13, 26);
            this.btnImport.Location = new System.Drawing.Point(270, 10);
            this.btnImport.Name = "btnImport";
            this.btnImport.Size = new System.Drawing.Size(110, 38);
            this.btnImport.Text = "Импорт CSV";
            this.btnImport.UseVisualStyleBackColor = false;
            this.btnImport.Click += new System.EventHandler(this.btnImport_Click);

            this.btnCheckLeaks.BackColor = System.Drawing.Color.FromArgb(74, 144, 226);
            this.btnCheckLeaks.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCheckLeaks.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCheckLeaks.ForeColor = System.Drawing.Color.White;
            this.btnCheckLeaks.Location = new System.Drawing.Point(390, 10);
            this.btnCheckLeaks.Name = "btnCheckLeaks";
            this.btnCheckLeaks.Size = new System.Drawing.Size(140, 38);
            this.btnCheckLeaks.Text = "Проверить утечки";
            this.btnCheckLeaks.UseVisualStyleBackColor = false;
            this.btnCheckLeaks.Click += new System.EventHandler(this.btnCheckLeaks_Click);

            this.btnRotateAll.BackColor = System.Drawing.Color.FromArgb(81, 207, 102);
            this.btnRotateAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRotateAll.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRotateAll.ForeColor = System.Drawing.Color.FromArgb(13, 13, 26);
            this.btnRotateAll.Location = new System.Drawing.Point(540, 10);
            this.btnRotateAll.Name = "btnRotateAll";
            this.btnRotateAll.Size = new System.Drawing.Size(110, 38);
            this.btnRotateAll.Text = "Автосмена";
            this.btnRotateAll.UseVisualStyleBackColor = false;
            this.btnRotateAll.Click += new System.EventHandler(this.btnRotateAll_Click);

            this.dataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(26, 26, 46);
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.GridColor = System.Drawing.Color.FromArgb(45, 45, 68);
            this.dataGridView1.Location = new System.Drawing.Point(10, 60);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(760, 500);
            this.dataGridView1.TabIndex = 4;
            this.dataGridView1.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellDoubleClick);
            this.dataGridView1.EnableHeadersVisualStyles = false;
            this.dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(45, 45, 68);
            this.dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(232, 232, 240);
            this.dataGridView1.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dataGridView1.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(26, 26, 46);
            this.dataGridView1.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(232, 232, 240);
            this.dataGridView1.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dataGridView1.RowHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(26, 26, 46);
            this.dataGridView1.RowHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(232, 232, 240);
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.AutoGenerateColumns = true;

            // ===== panelSettings =====
            this.panelSettings.BackColor = System.Drawing.Color.FromArgb(13, 13, 26);
            this.panelSettings.Controls.Add(this.lblSettingsTitle);
            this.panelSettings.Controls.Add(this.lblLanguage);
            this.panelSettings.Controls.Add(this.cmbLanguage);
            this.panelSettings.Controls.Add(this.lblTheme);
            this.panelSettings.Controls.Add(this.radioLight);
            this.panelSettings.Controls.Add(this.radioDark);
            this.panelSettings.Controls.Add(this.chkAutoCheckLeaks);
            this.panelSettings.Controls.Add(this.chkShowPasswords);
            this.panelSettings.Controls.Add(this.btnSaveSettings);
            this.panelSettings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelSettings.Location = new System.Drawing.Point(0, 0);
            this.panelSettings.Name = "panelSettings";
            this.panelSettings.Size = new System.Drawing.Size(800, 600);
            this.panelSettings.TabIndex = 2;
            this.panelSettings.Visible = false;

            this.lblSettingsTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblSettingsTitle.ForeColor = System.Drawing.Color.FromArgb(232, 232, 240);
            this.lblSettingsTitle.Location = new System.Drawing.Point(50, 30);
            this.lblSettingsTitle.Name = "lblSettingsTitle";
            this.lblSettingsTitle.Size = new System.Drawing.Size(700, 60);
            this.lblSettingsTitle.Text = "⚙️ Настройки";
            this.lblSettingsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblLanguage.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblLanguage.ForeColor = System.Drawing.Color.FromArgb(232, 232, 240);
            this.lblLanguage.Location = new System.Drawing.Point(50, 110);
            this.lblLanguage.Name = "lblLanguage";
            this.lblLanguage.Size = new System.Drawing.Size(150, 30);
            this.lblLanguage.Text = "Язык:";
            this.lblLanguage.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.cmbLanguage.BackColor = System.Drawing.Color.FromArgb(37, 37, 64);
            this.cmbLanguage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbLanguage.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbLanguage.ForeColor = System.Drawing.Color.FromArgb(232, 232, 240);
            this.cmbLanguage.Items.AddRange(new object[] { "Русский", "English" });
            this.cmbLanguage.Location = new System.Drawing.Point(210, 110);
            this.cmbLanguage.Name = "cmbLanguage";
            this.cmbLanguage.Size = new System.Drawing.Size(150, 28);
            this.cmbLanguage.TabIndex = 1;
            this.cmbLanguage.Text = "Русский";

            this.lblTheme.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblTheme.ForeColor = System.Drawing.Color.FromArgb(232, 232, 240);
            this.lblTheme.Location = new System.Drawing.Point(50, 160);
            this.lblTheme.Name = "lblTheme";
            this.lblTheme.Size = new System.Drawing.Size(150, 30);
            this.lblTheme.Text = "Тема:";
            this.lblTheme.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.radioLight.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.radioLight.ForeColor = System.Drawing.Color.FromArgb(232, 232, 240);
            this.radioLight.Location = new System.Drawing.Point(210, 160);
            this.radioLight.Name = "radioLight";
            this.radioLight.Size = new System.Drawing.Size(100, 30);
            this.radioLight.Text = "Светлая";
            this.radioLight.UseVisualStyleBackColor = true;

            this.radioDark.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.radioDark.ForeColor = System.Drawing.Color.FromArgb(232, 232, 240);
            this.radioDark.Location = new System.Drawing.Point(320, 160);
            this.radioDark.Name = "radioDark";
            this.radioDark.Size = new System.Drawing.Size(100, 30);
            this.radioDark.Text = "Тёмная";
            this.radioDark.Checked = true;
            this.radioDark.UseVisualStyleBackColor = true;

            this.chkAutoCheckLeaks.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkAutoCheckLeaks.ForeColor = System.Drawing.Color.FromArgb(232, 232, 240);
            this.chkAutoCheckLeaks.Location = new System.Drawing.Point(50, 210);
            this.chkAutoCheckLeaks.Name = "chkAutoCheckLeaks";
            this.chkAutoCheckLeaks.Size = new System.Drawing.Size(300, 30);
            this.chkAutoCheckLeaks.Text = "Автоматически проверять утечки при запуске";
            this.chkAutoCheckLeaks.UseVisualStyleBackColor = true;

            this.chkShowPasswords.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkShowPasswords.ForeColor = System.Drawing.Color.FromArgb(232, 232, 240);
            this.chkShowPasswords.Location = new System.Drawing.Point(50, 250);
            this.chkShowPasswords.Name = "chkShowPasswords";
            this.chkShowPasswords.Size = new System.Drawing.Size(300, 30);
            this.chkShowPasswords.Text = "Показывать пароли в таблице (небезопасно)";
            this.chkShowPasswords.UseVisualStyleBackColor = true;

            this.btnSaveSettings.BackColor = System.Drawing.Color.FromArgb(245, 166, 35);
            this.btnSaveSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveSettings.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSaveSettings.ForeColor = System.Drawing.Color.FromArgb(13, 13, 26);
            this.btnSaveSettings.Location = new System.Drawing.Point(50, 300);
            this.btnSaveSettings.Name = "btnSaveSettings";
            this.btnSaveSettings.Size = new System.Drawing.Size(200, 40);
            this.btnSaveSettings.Text = "💾 Сохранить настройки";
            this.btnSaveSettings.UseVisualStyleBackColor = false;
            this.btnSaveSettings.Click += new System.EventHandler(this.btnSaveSettings_Click);

            // ===== MainForm =====
            this.BackColor = System.Drawing.Color.FromArgb(13, 13, 26);
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.panelRight);
            this.Controls.Add(this.panelLeft);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ForeColor = System.Drawing.Color.FromArgb(232, 232, 240);
            this.Text = "TitanVault";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            this.panelLeft.ResumeLayout(false);
            this.panelRight.ResumeLayout(false);
            this.panelWelcome.ResumeLayout(false);
            this.panelPasswords.ResumeLayout(false);
            this.panelPasswords.PerformLayout();
            this.panelSettings.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
        }
    }
}