# 🔒 TitanVault

**TitanVault** — локальный менеджер паролей для Windows с поддержкой шифрования, проверки утечек, автоматической смены паролей, геолокационной защиты и двухфакторной аутентификации. Все данные хранятся **только на вашем компьютере** — без облачных сервисов и сторонних серверов.

---

## 📌 Возможности

- **Импорт паролей** из Google Chrome, Firefox, Яндекс.Браузера и других (CSV, JSON).
- **Умное объединение** дубликатов при импорте.
- **Локальное шифрование** хранилища (AES-256-GCM + PBKDF2 с солью).
- **Проверка утечек** через Have I Been Pwned (k-anonymity, без передачи пароля).
- **Анализ стойкости** паролей (энтропия, словарь частых паролей, повторное использование).
- **Автоматическая смена паролей** через Playwright (для сайтов с поддержкой).
- **Геолокационная защита** — доступ к хранилищу только из разрешённых локаций.
- **Локальный TOTP** (2FA) — генерация одноразовых кодов без облака.
- **Поддержка PostgreSQL** для хранения учётных записей пользователей.
- **Регистрация и вход** с хешированием паролей через PBKDF2/BCrypt.
- **OAuth-вход** через Google (и заготовки для VK, GitHub, Microsoft).
- **Светлая и тёмная темы**, переключение языка (русский / английский).
- **Единый стиль интерфейса** — все формы подстраиваются под разрешение экрана.

---

## 🧱 Стек технологий

| Компонент | Технология |
|-----------|-----------|
| Язык | C# (.NET 8) |
| UI | Windows Forms |
| База данных (пользователи) | PostgreSQL + Npgsql |
| База данных (хранилище паролей) | SQLite + SQLCipher |
| Шифрование | AES-256-GCM, PBKDF2 (SHA-256/512) |
| Хеширование паролей | PBKDF2 / BCrypt.Net-Next |
| Проверка утечек | Have I Been Pwned API |
| Автоматизация браузера | Microsoft.Playwright |
| OAuth | Google OAuth 2.0 |
| TOTP (2FA) | Otp.NET |
| Импорт CSV | CsvHelper |
| JSON | System.Text.Json |

---

## 📋 Требования

Перед сборкой убедитесь, что установлено:

- **Windows 10/11** (или Windows Server 2019+)
- **.NET 8 SDK** — [скачать](https://dotnet.microsoft.com/download/dotnet/8.0)
- **PostgreSQL 14+** — [скачать](https://www.postgresql.org/download/)
- **Visual Studio 2022** (17.8+) с рабочей нагрузкой «Разработка классических приложений .NET» — рекомендуется
  *(или используйте `dotnet` CLI)*

---

## 🗄️ Настройка PostgreSQL

1. Установите PostgreSQL и запомните пароль суперпользователя `postgres`.
2. Создайте базу данных для приложения:

   ```sql
   CREATE DATABASE titanvault;
   ```

3. Проверьте строку подключения в файле `Database/UserRepository.cs`:

   ```csharp
   private const string DefaultConnectionString =
       "Host=localhost;Port=5432;Database=titanvault;Username=postgres;Password=ВАШ_ПАРОЛЬ";
   ```

   Замените `ВАШ_ПАРОЛЬ` на реальный пароль.

> Таблица `users` создаётся автоматически при первом запуске приложения.

---

## 🛠️ Сборка и запуск

### Вариант 1. Через Visual Studio

1. Откройте файл решения `TitanVault.sln`.
2. Восстановите NuGet-пакеты: правой кнопкой по решению → **Restore NuGet Packages**.
3. Установите браузеры для Playwright (один раз), выполнив в консоли:

   ```bash
   pwsh bin/Debug/net8.0-windows/playwright.ps1 install
   ```

   Или через `dotnet`:

   ```bash
   dotnet tool install --global Microsoft.Playwright.CLI
   playwright install
   ```

4. Нажмите **F5** (или **Debug → Start Debugging**).

### Вариант 2. Через командную строку

```bash
# Клонировать репозиторий
git clone https://github.com/your-username/TitanVault.git
cd TitanVault

# Восстановить зависимости
dotnet restore

# Собрать проект
dotnet build -c Release

# Установить браузеры для Playwright (один раз)
pwsh TitanVault/bin/Release/net8.0-windows/playwright.ps1 install

# Запустить приложение
dotnet run --project TitanVault -c Release
```

---

## 🚀 Первый запуск

1. Откроется **приветственное окно** с описанием возможностей.
2. Нажмите **«Начать»**.
3. Введите данные для **регистрации** или войдите через Google.
4. Задайте **мастер-пароль** — он будет использоваться для шифрования хранилища.

> ⚠️ **Важно:** мастер-пароль **не хранится** нигде. Если вы его забудете — восстановить данные невозможно.

---

## 📦 Структура проекта

```
TitanVault/
├── TitanVault.Core/           # Бизнес-логика (модели, шифрование, импорт)
│   ├── Models/
│   ├── Database/
│   ├── Security/
│   ├── Importers/
│   ├── Geolocation/
│   ├── Totp/
│   └── Automation/
└── TitanVault.WinForms/       # GUI-приложение
    ├── Forms/                 # WelcomeForm, LoginForm, RegisterForm, MainForm
    ├── Utils/                 # ThemeManager, CodeSender, FormHelpers
    ├── Security/              # OAuthHelper, PasswordHasher
    ├── Models/                # PendingCode, User
    ├── Database/              # UserRepository
    └── Program.cs
```

---

## 🔑 Используемые NuGet-пакеты

- `Npgsql` — подключение к PostgreSQL
- `Microsoft.Data.Sqlite` — SQLite для хранилища
- `SQLitePCLRaw.bundle_e_sqlcipher` — шифрование SQLite
- `BCrypt.Net-Next` — хеширование паролей
- `CsvHelper` — импорт CSV
- `Otp.NET` — генерация TOTP
- `Microsoft.Playwright` — автоматизация браузера
- `System.Text.Json` — работа с JSON

Установка всех пакетов:

```bash
dotnet restore
```

---

## 🔐 Безопасность

- **Мастер-пароль** не хранится в открытом виде — только его PBKDF2-хеш с уникальной солью.
- **Пароли пользователей** хешируются через PBKDF2 (100 000 итераций, SHA-256) или BCrypt.
- **Хранилище паролей** зашифровано AES-256-GCM.
- **Сравнение хешей** выполняется через `CryptographicOperations.FixedTimeEquals` (защита от timing-атак).
- **Все данные** остаются локально — никаких облачных синхронизаций.

---

## 📝 Лицензия

Проект распространяется под лицензией **MIT**.
Подробности — в файле [LICENSE](LICENSE).

---

## 🤝 Вклад в проект

Пул-реквесты приветствуются. Для крупных изменений сначала откройте issue для обсуждения.

---

## 📬 Контакты

Автор: **Firuz Mirzoev**
Email: firuzmirzoev2020@gmail.com
