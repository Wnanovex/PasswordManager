using PasswordManager.DAL;
using PasswordManager.DTOs;
using System;

namespace PasswordManager.BLL
{
    public class PasswordEntry {
        public enum enMode { AddNew = 0, Update = 1 }
        public enMode Mode { get; set; }

        public int Id { get; set; }
        public string Title { get; set; }
        public string Username { get; set; }
        public string Password { get; set; } // encrypted
        public string Url { get; set; }
        public string Notes { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        private static readonly string MasterKey = "ChangeThisToSecureKey";

        public PasswordEntryDTO PEDTO {
            get { return (new PasswordEntryDTO(this.Id, this.Title, this.Username ,this.Password,
                this.Url, this.Notes, this.CreatedAt, this.UpdatedAt)); }
        }

        public PasswordEntry(PasswordEntryDTO dto, enMode cMode = enMode.AddNew) {
            Id = dto.Id;
            Title = dto.Title;
            Username = dto.Username;
            Password = cMode == enMode.AddNew ? PasswordProtector.Encrypt(dto.Password, MasterKey) : PasswordProtector.Decrypt((string)dto.Password, MasterKey);
            Url = dto.Url;
            Notes = dto.Notes;
            CreatedAt = dto.CreatedAt;
            UpdatedAt = dto.UpdatedAt;

            Mode = cMode;
        }

        private bool _AddNewPasswordEntry() {
            this.Id = PasswordEntryData.AddNewPasswordEntry(PEDTO);
            return (this.Id != -1);
        }

        private bool _UpdatePasswordEntry() {
            this.Password = PasswordProtector.Encrypt(this.Password, MasterKey);
            return PasswordEntryData.UpdatePasswordEntry(PEDTO);
        }

        // 🔹 Find
        public static PasswordEntry Find(int passwordEntryId) {
            PasswordEntryDTO PEDTO = PasswordEntryData.GetPasswordEntryInfoByID(passwordEntryId);
            return PEDTO != null ? new PasswordEntry(PEDTO, enMode.Update) : null;
        }

        // 🔹 Save (Insert or Update)
        public bool Save() {
            switch (Mode) {
                case enMode.AddNew:
                    if (_AddNewPasswordEntry()){
                        Mode = enMode.Update;
                        return true;
                    }else{
                        return false;
                    }
                case enMode.Update:
                    return _UpdatePasswordEntry();
            }
            return false;
        }

        // 🔹 Delete
        public static bool Delete(int id) {
            return PasswordEntryData.DeletePasswordEntry(id);
        }

        // 🔹 Get all PasswordEntries
        public static List<PasswordEntryDTO> GetAllPasswordEntries() {
            var dtos = PasswordEntryData.GetAllPasswordEntries();
            var decryptedList = new List<PasswordEntryDTO>();

            foreach (var dto in dtos) {
                // build entry which automatically decrypts password inside constructor
                var entry = new PasswordEntry(dto, enMode.Update);

                // return DTO with decrypted password
                decryptedList.Add(new PasswordEntryDTO(
                    entry.Id,
                    entry.Title,
                    entry.Username,
                    entry.Password, // ✅ already decrypted in constructor
                    entry.Url,
                    entry.Notes,
                    entry.CreatedAt,
                    entry.UpdatedAt
                ));
            }

            return decryptedList;
        }

    }
}
