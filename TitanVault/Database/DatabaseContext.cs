using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using TitanVault.Core.Models;
using TitanVault.Core.Security;

namespace TitanVault.Core.Database
{
    public class DatabaseContext : IDisposable
    {
        private readonly string _connectionString;
        private readonly string _masterPassword;

        public DatabaseContext(string dbPath, string masterPassword)
        {
            _masterPassword = masterPassword;
            // БЕЗ пароля в строке подключения – используем обычную SQLite
            var builder = new SqliteConnectionStringBuilder
            {
                DataSource = dbPath,
                Mode = SqliteOpenMode.ReadWriteCreate
            };
            _connectionString = builder.ToString();
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            using var conn = new SqliteConnection(_connectionString);
            conn.Open();

            // Убираем все PRAGMA для шифрования – они не нужны
            string schema = @"
                CREATE TABLE IF NOT EXISTS entries (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    url TEXT NOT NULL,
                    username TEXT,
                    password TEXT NOT NULL,
                    notes TEXT,
                    created_at INTEGER,
                    updated_at INTEGER,
                    last_used INTEGER,
                    is_favorite INTEGER DEFAULT 0
                );
                CREATE TABLE IF NOT EXISTS totp_secrets (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    entry_id INTEGER UNIQUE,
                    secret TEXT NOT NULL,
                    issuer TEXT,
                    FOREIGN KEY(entry_id) REFERENCES entries(id) ON DELETE CASCADE
                );
                CREATE TABLE IF NOT EXISTS password_history (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    entry_id INTEGER,
                    old_password_hash TEXT,
                    changed_at INTEGER,
                    FOREIGN KEY(entry_id) REFERENCES entries(id)
                );
                CREATE TABLE IF NOT EXISTS geo_whitelist (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    country_code TEXT,
                    city TEXT,
                    latitude REAL,
                    longitude REAL,
                    radius_km REAL,
                    start_date INTEGER,
                    end_date INTEGER,
                    is_active INTEGER DEFAULT 1
                );
            ";
            using var createCmd = conn.CreateCommand();
            createCmd.CommandText = schema;
            createCmd.ExecuteNonQuery();
        }

        public SqliteConnection GetConnection()
        {
            var conn = new SqliteConnection(_connectionString);
            conn.Open();
            return conn;
        }

        public void AddEntry(Entry entry)
        {
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO entries (url, username, password, notes, created_at, updated_at, is_favorite)
                VALUES (@url, @username, @password, @notes, @created, @updated, @fav);
                SELECT last_insert_rowid();
            ";
            cmd.Parameters.AddWithValue("@url", entry.Url);
            cmd.Parameters.AddWithValue("@username", entry.Username ?? "");
            cmd.Parameters.AddWithValue("@password", AesGcmEncryptor.Encrypt(entry.Password, _masterPassword));
            cmd.Parameters.AddWithValue("@notes", entry.Notes ?? "");
            long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            cmd.Parameters.AddWithValue("@created", now);
            cmd.Parameters.AddWithValue("@updated", now);
            cmd.Parameters.AddWithValue("@fav", entry.IsFavorite ? 1 : 0);
            entry.Id = Convert.ToInt32(cmd.ExecuteScalar());
        }

        public List<Entry> GetAllEntries()
        {
            var list = new List<Entry>();
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT id, url, username, password, notes, created_at, updated_at, is_favorite FROM entries";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Entry
                {
                    Id = reader.GetInt32(0),
                    Url = reader.GetString(1),
                    Username = reader.GetString(2),
                    Password = AesGcmEncryptor.Decrypt(reader.GetString(3), _masterPassword),
                    Notes = reader.GetString(4),
                    CreatedAt = reader.GetInt64(5),
                    UpdatedAt = reader.GetInt64(6),
                    IsFavorite = reader.GetInt32(7) == 1
                });
            }
            return list;
        }

        public void UpdateEntry(Entry entry)
        {
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                UPDATE entries SET url=@url, username=@username, password=@password, notes=@notes,
                                   updated_at=@updated, is_favorite=@fav
                WHERE id=@id
            ";
            cmd.Parameters.AddWithValue("@url", entry.Url);
            cmd.Parameters.AddWithValue("@username", entry.Username ?? "");
            cmd.Parameters.AddWithValue("@password", AesGcmEncryptor.Encrypt(entry.Password, _masterPassword));
            cmd.Parameters.AddWithValue("@notes", entry.Notes ?? "");
            cmd.Parameters.AddWithValue("@updated", DateTimeOffset.UtcNow.ToUnixTimeSeconds());
            cmd.Parameters.AddWithValue("@fav", entry.IsFavorite ? 1 : 0);
            cmd.Parameters.AddWithValue("@id", entry.Id);
            cmd.ExecuteNonQuery();
        }

        public void DeleteEntry(int id)
        {
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM entries WHERE id=@id";
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public List<GeoRule> GetGeoRules()
        {
            var list = new List<GeoRule>();
            using var conn = GetConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT id, country_code, city, latitude, longitude, radius_km, start_date, end_date, is_active FROM geo_whitelist";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new GeoRule
                {
                    Id = reader.GetInt32(0),
                    CountryCode = reader.IsDBNull(1) ? null : reader.GetString(1),
                    City = reader.IsDBNull(2) ? null : reader.GetString(2),
                    Latitude = reader.IsDBNull(3) ? (double?)null : reader.GetDouble(3),
                    Longitude = reader.IsDBNull(4) ? (double?)null : reader.GetDouble(4),
                    RadiusKm = reader.IsDBNull(5) ? (double?)null : reader.GetDouble(5),
                    StartDate = reader.IsDBNull(6) ? (long?)null : reader.GetInt64(6),
                    EndDate = reader.IsDBNull(7) ? (long?)null : reader.GetInt64(7),
                    IsActive = reader.GetInt32(8) == 1
                });
            }
            return list;
        }

        public void Dispose() { }
    }
}