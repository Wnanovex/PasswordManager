using Microsoft.Data.Sqlite;
using PasswordManager.DTOs;
using System;
using System.Data;

namespace PasswordManager.DAL
{
    public class PasswordEntryData {

         // 🔹 Get PasswordEntry by ID
        public static PasswordEntryDTO GetPasswordEntryInfoByID(int Id) {
            try {
                using (SqliteConnection conn = new SqliteConnection(DataAccessSettings.connectionString))
                using (SqliteCommand cmd = new SqliteCommand("SELECT * FROM PasswordEntries WHERE Id = @Id", conn)) {
                    cmd.CommandType = CommandType.Text; // <-- important for SQLite
                    cmd.Parameters.AddWithValue("@Id", Id);

                    conn.Open();

                    using (SqliteDataReader reader = cmd.ExecuteReader()) {
                        if (reader.Read()) {
                            return new PasswordEntryDTO(
                                reader.GetInt32(reader.GetOrdinal("Id")),
                                reader.GetString(reader.GetOrdinal("Title")),
                                reader.GetString(reader.GetOrdinal("Username")),
                                reader.GetString(reader.GetOrdinal("Password")),
                                reader.GetString(reader.GetOrdinal("Url")),
                                reader.GetString(reader.GetOrdinal("Notes")),
                                reader.IsDBNull(reader.GetOrdinal("CreatedAt")) ? DateTime.MinValue : reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                                reader.IsDBNull(reader.GetOrdinal("UpdatedAt")) ? DateTime.MinValue : reader.GetDateTime(reader.GetOrdinal("UpdatedAt"))
                            );
                        }
                    }
                }
            }catch {
                // Optionally log the error
            }

            return null;
        }

        // 🔹 Get all PasswordEntries (optional enhancement: return List<PasswordEntryDTO>)
        public static List<PasswordEntryDTO> GetAllPasswordEntries() {
            var passwordEntries = new List<PasswordEntryDTO>();

            try {
                using (SqliteConnection conn = new SqliteConnection(DataAccessSettings.connectionString))
                using (SqliteCommand cmd = new SqliteCommand("SELECT * FROM PasswordEntries", conn)) {
                    cmd.CommandType = CommandType.Text; // <-- important for SQLite
                    conn.Open();

                    using (SqliteDataReader reader = cmd.ExecuteReader()) {
                        while (reader.Read()) {
                            var passwordEntry = new PasswordEntryDTO(
                                reader.GetInt32(reader.GetOrdinal("Id")),
                                reader.GetString(reader.GetOrdinal("Title")),
                                reader.GetString(reader.GetOrdinal("Username")),
                                reader.GetString(reader.GetOrdinal("Password")),
                                reader.GetString(reader.GetOrdinal("Url")),
                                reader.GetString(reader.GetOrdinal("Notes")),
                                reader.IsDBNull(reader.GetOrdinal("CreatedAt")) ? DateTime.MinValue : reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                                reader.IsDBNull(reader.GetOrdinal("UpdatedAt")) ? DateTime.MinValue : reader.GetDateTime(reader.GetOrdinal("UpdatedAt"))
                            );
                            passwordEntries.Add(passwordEntry);
                        }
                    }
                }
            }catch (Exception ex) {
                Console.WriteLine("Error GetAllPasswordEntries: " + ex.ToString());
                // Log exception if needed
            }

            return passwordEntries;
        }

        // 🔹 Add new PasswordEntry (using DTO, returns new ID)
        public static int AddNewPasswordEntry(PasswordEntryDTO password_entry) {
            try {
                using (SqliteConnection conn = new SqliteConnection(DataAccessSettings.connectionString)) {
                    conn.Open();

                    using (var cmd = conn.CreateCommand()) {
                        cmd.CommandText = @"
                            INSERT INTO PasswordEntries 
                            (Title, Username, Password, Url, Notes, CreatedAt, UpdatedAt)
                            VALUES (@Title, @Username, @Password, @Url, @Notes, @CreatedAt, @UpdatedAt);";

                        cmd.Parameters.AddWithValue("@Title", password_entry.Title);
                        cmd.Parameters.AddWithValue("@Username", password_entry.Username);
                        cmd.Parameters.AddWithValue("@Password", password_entry.Password);

                        if (password_entry.Url != "" && password_entry.Url != null)
                            cmd.Parameters.AddWithValue("@Url", password_entry.Url);
                        else
                            cmd.Parameters.AddWithValue("@Url", System.DBNull.Value);

                        if (password_entry.Notes != "" && password_entry.Notes != null)
                            cmd.Parameters.AddWithValue("@Notes", password_entry.Notes);
                        else
                            cmd.Parameters.AddWithValue("@Notes", System.DBNull.Value);

                        cmd.Parameters.AddWithValue("@CreatedAt", DateTime.UtcNow.ToString("o"));
                        cmd.Parameters.AddWithValue("@UpdatedAt", DateTime.UtcNow.ToString("o"));

                        cmd.ExecuteNonQuery(); // Execute the insert
                    }

                    using (var cmd = conn.CreateCommand()) {
                        cmd.CommandText = "SELECT last_insert_rowid();";
                        var result = cmd.ExecuteScalar();
                        return result != null && int.TryParse(result.ToString(), out int id) ? id : -1;
                    }
                }
            }catch (Exception ex) {
                Console.WriteLine("Error AddNewPasswordEntry: " + ex.Message);
                return -1;
            }
        }

        // 🔹 Update PasswordEntry (using DTO)
        public static bool UpdatePasswordEntry(PasswordEntryDTO password_entry) {
            try {
                using (SqliteConnection conn = new SqliteConnection(DataAccessSettings.connectionString))
                using (SqliteCommand cmd = new SqliteCommand(@"UPDATE PasswordEntries SET 
                Title = @Title, Username = @Username, Password = @Password, Url = @Url,
                Notes = @Notes, UpdatedAt = @UpdatedAt
                WHERE Id = @Id", conn)) {
                    cmd.CommandType = CommandType.Text;

                    cmd.Parameters.AddWithValue("@Id", password_entry.Id);
                    cmd.Parameters.AddWithValue("@Title", password_entry.Title);
                    cmd.Parameters.AddWithValue("@Username", password_entry.Username);
                    cmd.Parameters.AddWithValue("@Password", password_entry.Password);
                    if (password_entry.Url != "" && password_entry.Url != null)
                        cmd.Parameters.AddWithValue("@Url", password_entry.Url);
                    else
                        cmd.Parameters.AddWithValue("@Url", System.DBNull.Value);

                    if (password_entry.Notes != "" && password_entry.Notes != null)
                        cmd.Parameters.AddWithValue("@Notes", password_entry.Notes);
                    else
                        cmd.Parameters.AddWithValue("@Notes", System.DBNull.Value);
                    
                    cmd.Parameters.AddWithValue("@UpdatedAt", DateTime.Now.ToString("o"));

                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            } catch {
                return false;
            }
        }

        // 🔹 Delete PasswordEntry
        public static bool DeletePasswordEntry(int password_entry_id) {
            try {
                using (SqliteConnection conn = new SqliteConnection(DataAccessSettings.connectionString))
                using (SqliteCommand cmd = new SqliteCommand("DELETE FROM PasswordEntries WHERE Id = @Id", conn)) {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@Id", password_entry_id);

                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            } catch {
                return false;
            }
        }

    }

//    CREATE TABLE PasswordEntries (
//    Id INTEGER PRIMARY KEY AUTOINCREMENT,
//    Title TEXT NOT NULL,
//    Username TEXT NOT NULL,
//    Password TEXT NOT NULL,
//    Url TEXT,
//    Notes TEXT,
//    CreatedAt TEXT NOT NULL,
//    UpdatedAt TEXT NOT NULL,
//    Category TEXT,
//    IsFavorite INTEGER DEFAULT 0
//);
}
