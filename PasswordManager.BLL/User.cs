using PasswordManager.DAL;
using PasswordManager.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PasswordManager.BLL
{
    public class User {

        public enum enMode { AddNew = 0, Update = 1 }
        public enMode Mode { get; set; }

        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; } // hashed
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public UserDTO UDTO {
            get { return (new UserDTO(this.Id, this.Username ,this.Password,
                 this.CreatedAt, this.UpdatedAt)); }
        }

        public User(UserDTO dto, enMode cMode = enMode.AddNew) {
            Id = dto.Id;
            Username = dto.Username;
            Password = cMode == enMode.AddNew ? PasswordHasher.HashPassword(dto.Password) : dto.Password;
            CreatedAt = dto.CreatedAt;
            UpdatedAt = dto.UpdatedAt;

            Mode = cMode;
        }

        private bool _AddNewUser() {
            this.Id = UserData.AddNewUser(UDTO);
            return (this.Id != -1);
        }

        private bool _UpdateUser() {
            this.Password = PasswordHasher.HashPassword(this.Password);;
            return UserData.UpdateUser(UDTO);
        }

        // 🔹 Find
        public static User Find(int userId) {
            UserDTO UDTO = UserData.GetUserInfoByID(userId);
            return UDTO != null ? new User(UDTO, enMode.Update) : null;
        }

        public static User Find(string username, string password) {
            // Fetch user by username only
            UserDTO dto = UserData.GetUserInfoByUsername(username);
            if (dto == null) return null;

            // Check password using the hasher
            bool isMatch = PasswordHasher.VerifyPassword(password, dto.Password);

            return isMatch ? new User(dto, enMode.Update) : null;
        }

        // 🔹 Save (Insert or Update)
        public bool Save() {
            switch (Mode) {
                case enMode.AddNew:
                    if (_AddNewUser()){
                        Mode = enMode.Update;
                        return true;
                    }else{
                        return false;
                    }
                case enMode.Update:
                    return _UpdateUser();
            }
            return false;
        }

        // 🔹 Delete
        public static bool Delete(int id) {
            return UserData.DeleteUser(id);
        }

        // 🔹 Get all Users
        public static List<UserDTO> GetAllUsers() {
            var dtos = UserData.GetAllUsers();
            var decryptedList = new List<UserDTO>();

            foreach (var dto in dtos) {
                // build entry which automatically decrypts password inside constructor
                var entry = new User(dto, enMode.Update);

                // return DTO with decrypted password
                decryptedList.Add(new UserDTO(
                    entry.Id,
                    entry.Username,
                    entry.Password, // ✅ already decrypted in constructor
                    entry.CreatedAt,
                    entry.UpdatedAt
                ));
            }

            return decryptedList;
        }

        public static bool Authentication(string username, string password){
            User user = Find(username, password);
            return user != null ? true : false;
        }

        public static bool IsAuthenticationWithDefaultCredentials(){
            User user = Find(DefaultCredentials.username, DefaultCredentials.password);
            return user != null ? true : false;
        }

        public static void AddDefaultUser(){
            new User(new UserDTO(0, DefaultCredentials.username, DefaultCredentials.password, DateTime.Now, DateTime.Now)).Save();
        }

        public static bool IsUsersTableEmpty() {
            return UserData.IsUsersTableEmpty();
        }
    }
}
