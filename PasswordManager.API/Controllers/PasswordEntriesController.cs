using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PasswordManager.BLL;
using PasswordManager.DTOs;

namespace PasswordManager.API.Controllers
{
    [Route("api/PasswordEntries")]
    [ApiController]
    public class PasswordEntriesController : ControllerBase {

        // 🔹 GET: api/PasswordEntries
        [HttpGet("All", Name ="GetAllPasswordEntries")] // Marks this method to respond to HTTP GET requests.
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<PasswordEntryDTO>> GetAllPasswordEntries() {
            List<PasswordEntryDTO> PasswordEntriesList = PasswordManager.BLL.PasswordEntry.GetAllPasswordEntries();
            if (PasswordEntriesList.Count == 0)
                return NotFound("No Password Entries Found!");

            return Ok(PasswordEntriesList);
        }


        // 🔹 GET: api/PasswordEntries/{id}
        [HttpGet("{id}", Name = "GetPasswordEntryById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<PasswordEntryDTO> GetPasswordEntryById(int id) {
            if (id < 1)
               return BadRequest($"Not accepted ID {id}");

            PasswordManager.BLL.PasswordEntry entry = PasswordManager.BLL.PasswordEntry.Find(id);
            if (entry == null)
                return NotFound($"Entry with ID {id} not found.");

            return Ok(entry.PEDTO);
        }


        [HttpPost(Name = "AddPasswordEntry")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<PasswordEntryDTO> AddPasswordEntry([FromBody] PasswordEntryDTO newPasswordEntryDTO) {

            PasswordManager.BLL.PasswordEntry entry = new PasswordManager.BLL.PasswordEntry(newPasswordEntryDTO);
            entry.Save();

            newPasswordEntryDTO.Id = entry.Id;

            return CreatedAtRoute("GetPasswordEntryById", new { id = newPasswordEntryDTO.Id }, newPasswordEntryDTO);
        }



        [HttpPut("{id}", Name = "UpdatePasswordEntry")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<PasswordEntryDTO> UpdatePasswordEntry(int id, PasswordEntryDTO updatedPasswordEntryDTO) {

            PasswordManager.BLL.PasswordEntry entry = PasswordManager.BLL.PasswordEntry.Find(id);        

            if (entry == null)
                return NotFound($"Entry with ID {id} not found.");

            entry.Title = updatedPasswordEntryDTO.Title;
            entry.Username = updatedPasswordEntryDTO.Username;
            entry.Password = updatedPasswordEntryDTO.Password; // decrypted from client, will be encrypted on save
            entry.Url = updatedPasswordEntryDTO.Url;
            entry.Notes = updatedPasswordEntryDTO.Notes;
            entry.Save();
 
            return Ok(entry.PEDTO);
        }



        [HttpDelete("{id}", Name = "DeletePasswordEntry")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeletePasswordEntry(int id) {
            if (id < 1)
                return BadRequest($"Not accepted ID {id}");

            if(PasswordManager.BLL.PasswordEntry.Delete(id))         
                return Ok($"Password Entry with ID {id} has been deleted.");
            else
                return NotFound($"Password Entry with ID {id} not found. no rows deleted!");
        }

    }
}
