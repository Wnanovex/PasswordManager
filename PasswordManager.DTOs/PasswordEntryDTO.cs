namespace PasswordManager.DTOs
{
    public class PasswordEntryDTO {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Username { get; set; }
        public string Password { get; set; } // encrypted
        public string Url { get; set; }
        public string Notes { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public PasswordEntryDTO() { }

        public PasswordEntryDTO(int id, string title, string username, string password, string url, string notes, DateTime createdAt, DateTime updatedAt) {
            Id = id;
            Title = title;
            Username = username;
            Password = password;
            Url = url;
            Notes = notes;
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
        }
    }
}
