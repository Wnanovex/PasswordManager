using Microsoft.Data.Sqlite;
using PasswordManager.DTOs;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PasswordManager.DAL
{
    public class UserData {

        public static UserDTO GetUserInfoByID(int Id) {
            try {
                using (SqliteConnection conn = new SqliteConnection(DataAccessSettings.connectionString))
                using (SqliteCommand cmd = new SqliteCommand("SELECT * FROM Users WHERE Id = @Id", conn)) {
                    cmd.CommandType = CommandType.Text; // <-- important for SQLite
                    cmd.Parameters.AddWithValue("@Id", Id);

                    conn.Open();

                    using (SqliteDataReader reader = cmd.ExecuteReader()) {
                        if (reader.Read()) {
                            return new UserDTO(
                                reader.GetInt32(reader.GetOrdinal("Id")),
                                reader.GetString(reader.GetOrdinal("Username")),
                                reader.GetString(reader.GetOrdinal("Password")),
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

        public static UserDTO GetUserInfoByUsername(string username) {
            try {
                using (SqliteConnection conn = new SqliteConnection(DataAccessSettings.connectionString))
                using (SqliteCommand cmd = new SqliteCommand("SELECT * FROM Users WHERE Username = @Username", conn)) {
                    cmd.CommandType = CommandType.Text; // <-- important for SQLite
                    cmd.Parameters.AddWithValue("@Username", username);

                    conn.Open();

                    using (SqliteDataReader reader = cmd.ExecuteReader()) {
                        if (reader.Read()) {
                            return new UserDTO(
                                reader.GetInt32(reader.GetOrdinal("Id")),
                                reader.GetString(reader.GetOrdinal("Username")),
                                reader.GetString(reader.GetOrdinal("Password")),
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

        // 🔹 Get all Users (optional enhancement: return List<UserDTO>)
        public static List<UserDTO> GetAllUsers() {
            var Users = new List<UserDTO>();

            try {
                using (SqliteConnection conn = new SqliteConnection(DataAccessSettings.connectionString))
                using (SqliteCommand cmd = new SqliteCommand("SELECT * FROM Users", conn)) {
                    cmd.CommandType = CommandType.Text; // <-- important for SQLite
                    conn.Open();

                    using (SqliteDataReader reader = cmd.ExecuteReader()) {
                        while (reader.Read()) {
                            var User = new UserDTO(
                                reader.GetInt32(reader.GetOrdinal("Id")),
                                reader.GetString(reader.GetOrdinal("Username")),
                                reader.GetString(reader.GetOrdinal("Password")),
                                reader.IsDBNull(reader.GetOrdinal("CreatedAt")) ? DateTime.MinValue : reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                                reader.IsDBNull(reader.GetOrdinal("UpdatedAt")) ? DateTime.MinValue : reader.GetDateTime(reader.GetOrdinal("UpdatedAt"))
                            );
                            Users.Add(User);
                        }
                    }
                }
            }catch (Exception ex) {
                Console.WriteLine("Error GetAllUsers: " + ex.ToString());
                // Log exception if needed
            }

            return Users;
        }

        // 🔹 Add new User (using DTO, returns new ID)
        public static int AddNewUser(UserDTO user) {
            try {
                using (SqliteConnection conn = new SqliteConnection(DataAccessSettings.connectionString)) {
                    conn.Open();

                    using (var cmd = conn.CreateCommand()) {
                        cmd.CommandText = @"
                            INSERT INTO Users 
                            (Username, Password, CreatedAt, UpdatedAt)
                            VALUES (@Username, @Password, @CreatedAt, @UpdatedAt);";

                        cmd.Parameters.AddWithValue("@Username", user.Username);
                        cmd.Parameters.AddWithValue("@Password", user.Password);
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
                Console.WriteLine("Error AddNewUser: " + ex.Message);
                return -1;
            }
        }

        // 🔹 Update User (using DTO)
        public static bool UpdateUser(UserDTO user) {
            try {
                using (SqliteConnection conn = new SqliteConnection(DataAccessSettings.connectionString))
                using (SqliteCommand cmd = new SqliteCommand(@"UPDATE Users SET 
                    Username = @Username, 
                    Password = @Password,
                    UpdatedAt = @UpdatedAt
                WHERE Id = @Id", conn)) {
                    cmd.CommandType = CommandType.Text;

                    cmd.Parameters.AddWithValue("@Id", user.Id);
                    cmd.Parameters.AddWithValue("@Username", user.Username);
                    cmd.Parameters.AddWithValue("@Password", user.Password);
                    cmd.Parameters.AddWithValue("@CreatedAt", DateTime.UtcNow.ToString("o"));
                    cmd.Parameters.AddWithValue("@UpdatedAt", DateTime.UtcNow.ToString("o"));

                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            } catch {
                return false;
            }
        }

        public static bool ChangePassword(UserDTO user) {
            try {
                using (SqliteConnection conn = new SqliteConnection(DataAccessSettings.connectionString))
                using (SqliteCommand cmd = new SqliteCommand(@"UPDATE Users SET  
                    Password = @Password
                WHERE Id = @Id", conn)) {
                    cmd.CommandType = CommandType.Text;

                    cmd.Parameters.AddWithValue("@Id", user.Id);
                    cmd.Parameters.AddWithValue("@Password", user.Password);

                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            } catch {
                return false;
            }
        }

        // 🔹 Delete User
        public static bool DeleteUser(int user_id) {
            try {
                using (SqliteConnection conn = new SqliteConnection(DataAccessSettings.connectionString))
                using (SqliteCommand cmd = new SqliteCommand("DELETE FROM Users WHERE Id = @Id", conn)) {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@Id", user_id);

                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            } catch {
                return false;
            }
        }

        public static bool IsUsersTableEmpty() {
            try {
                using (SqliteConnection conn = new SqliteConnection(DataAccessSettings.connectionString))
                using (SqliteCommand cmd = new SqliteCommand(@"SELECT COUNT(*) FROM Users", conn)) {
                    conn.Open();
                    long count = (long)cmd.ExecuteScalar();
                    return count == 0;
                }
            } catch {
                return false;
            }
        }

    }
}
