using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PasswordManager.DTOs;

namespace PasswordManager.API.Controllers
{
    [Route("api/Users")]
    [ApiController]
    public class UsersController : ControllerBase {

        // 🔹 GET: api/Users
        [HttpGet("All", Name ="GetAllUsers")] // Marks this method to respond to HTTP GET requests.
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<UserDTO>> GetAllUsers() {
            List<UserDTO> UsersList = PasswordManager.BLL.User.GetAllUsers();
            if (UsersList.Count == 0)
                return NotFound("No Users Found!");

            return Ok(UsersList);
        }


        // 🔹 GET: api/Users/{id}
        [HttpGet("{id}", Name = "GetUserById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<UserDTO> GetUserById(int id) {
            if (id < 1)
               return BadRequest($"Not accepted ID {id}");

            PasswordManager.BLL.User entry = PasswordManager.BLL.User.Find(id);
            if (entry == null)
                return NotFound($"User with ID {id} not found.");

            return Ok(entry.UDTO);
        }


        [HttpPost(Name = "AddUser")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<UserDTO> AddUser([FromBody] UserDTO newUserDTO) {

            PasswordManager.BLL.User entry = new PasswordManager.BLL.User(newUserDTO);
            entry.Save();

            newUserDTO.Id = entry.Id;

            return CreatedAtRoute("GetUserById", new { id = newUserDTO.Id }, newUserDTO);
        }



        [HttpPut("{id}", Name = "UpdateUser")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<UserDTO> UpdateUser(int id, UserDTO updatedUserDTO) {

            PasswordManager.BLL.User entry = PasswordManager.BLL.User.Find(id);        

            if (entry == null)
                return NotFound($"User with ID {id} not found.");

            entry.Username = updatedUserDTO.Username;
            entry.Password = updatedUserDTO.Password; // decrypted from client, will be encrypted on save
            entry.Save();
 
            return Ok(entry.UDTO);
        }



        [HttpDelete("{id}", Name = "DeleteUser")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeleteUser(int id) {
            if (id < 1)
                return BadRequest($"Not accepted ID {id}");

            if(PasswordManager.BLL.User.Delete(id))         
                return Ok($"User with ID {id} has been deleted.");
            else
                return NotFound($"User with ID {id} not found. no rows deleted!");
        }


        public class LoginDTO {
            public string Username { get; set; }
            public string Password { get; set; }
        }

        [HttpPost("Authentication", Name = "Authentication")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult Authentication([FromBody] LoginDTO dto) {
            string username = dto.Username;
            string password = dto.Password;
            if (!PasswordManager.BLL.User.Authentication(username, password))
                return NotFound($"Invalid Username or Password");

            return Ok(new { Message = "Login successful" });
        }


        [HttpGet("IsAuthenticationWithDefaultCredentials", Name = "IsAuthenticationWithDefaultCredentials")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<UserDTO> IsAuthenticationWithDefaultCredentials() {

            if (!PasswordManager.BLL.User.IsAuthenticationWithDefaultCredentials())
                return NotFound("No, User is not authentication with default credentials.");

            return Ok("Yes, User is authentication with default credentials.");
        }

    }
}
