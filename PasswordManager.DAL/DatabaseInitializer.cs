using Microsoft.Data.Sqlite;
using System;
using System.IO;

namespace PasswordManager.DAL
{
    public static class DatabaseInitializer {
        public static void Initialize() {
            // ⚡ Initialize SQLite provider
            SQLitePCL.Batteries.Init();

            string dbFile = "PasswordManager.db"; // relative path
            if (!File.Exists(dbFile)) {
                using (File.Create(dbFile)) { }
            }

            using var conn = new SqliteConnection(DataAccessSettings.connectionString);
            conn.Open();

            // Create PasswordEntries table
            var createPasswordEntriesSql = @"
            CREATE TABLE IF NOT EXISTS PasswordEntries (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Title TEXT NOT NULL,
                Username TEXT NOT NULL,
                Password TEXT NOT NULL,
                Url TEXT NULL,
                Notes TEXT NULL,
                CreatedAt TEXT NOT NULL,
                UpdatedAt TEXT NOT NULL
            );";

            using var cmd1 = new SqliteCommand(createPasswordEntriesSql, conn);
            cmd1.ExecuteNonQuery();

            // Create Users table
            var createUsersSql = @"
            CREATE TABLE IF NOT EXISTS Users (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Username TEXT NOT NULL UNIQUE,
                Password TEXT NOT NULL,
                CreatedAt TEXT NOT NULL,
                UpdatedAt TEXT NOT NULL
            );";

            using var cmd2 = new SqliteCommand(createUsersSql, conn);
            cmd2.ExecuteNonQuery();
        }
    }
}