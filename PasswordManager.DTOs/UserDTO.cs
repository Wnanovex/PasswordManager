using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PasswordManager.DTOs
{
    public class UserDTO {

        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; } // encrypted
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public UserDTO() { }

        public UserDTO(int id, string username, string password, DateTime createdAt, DateTime updatedAt) {
            Id = id;
            Username = username;
            Password = password;
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
        }

    }
}
