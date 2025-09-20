
using PasswordManager.WinForms.DTOs;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace PasswordManager.WinForms.ApiClients
{
    public class PasswordEntryApiClient {

        private readonly HttpClient _http;

        public PasswordEntryApiClient(string baseUrl, string token = null) {
            _http = new HttpClient { BaseAddress = new Uri(baseUrl) };

            if (!string.IsNullOrEmpty(token)) {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }

        // GET all password entries
        public async Task<ApiResponse<List<PasswordEntryDTO>>> GetAllPasswordEntriesAsync() {
            try {
                var response = await _http.GetAsync("api/PasswordEntries/All");
                if (response.IsSuccessStatusCode) {
                    var data = await response.Content.ReadFromJsonAsync<List<PasswordEntryDTO>>() ?? new List<PasswordEntryDTO>();
                    return new ApiResponse<List<PasswordEntryDTO>> {
                        IsSuccess = true,
                        StatusCode = response.StatusCode,
                        Data = data
                    };
                }

                return new ApiResponse<List<PasswordEntryDTO>> {
                    IsSuccess = false,
                    StatusCode = response.StatusCode,
                    ErrorMessage = $"Failed to fetch entries. Status code: {response.StatusCode}"
                };
            }catch (Exception ex) {
                return new ApiResponse<List<PasswordEntryDTO>> {
                    IsSuccess = false,
                    StatusCode = HttpStatusCode.InternalServerError,
                    ErrorMessage = ex.Message
                };
            }
        }

        // GET password entry by ID
        public async Task<ApiResponse<PasswordEntryDTO?>> GetByIdPasswordEntryAsync(int id) {
            try {
                var response = await _http.GetAsync($"api/PasswordEntries/{id}");
                if (response.IsSuccessStatusCode) {
                    var data = await response.Content.ReadFromJsonAsync<PasswordEntryDTO>();
                    return new ApiResponse<PasswordEntryDTO?> {
                        IsSuccess = true,
                        StatusCode = response.StatusCode,
                        Data = data
                    };
                }

                return new ApiResponse<PasswordEntryDTO?> {
                    IsSuccess = false,
                    StatusCode = response.StatusCode,
                    ErrorMessage = response.StatusCode == HttpStatusCode.NotFound
                        ? "Entry not found."
                        : $"Failed to fetch entry. Status code: {response.StatusCode}"
                };
            }catch (Exception ex){
                return new ApiResponse<PasswordEntryDTO?> {
                    IsSuccess = false,
                    StatusCode = HttpStatusCode.InternalServerError,
                    ErrorMessage = ex.Message
                };
            }
        }

        // POST (add new entry)
        public async Task<ApiResponse<PasswordEntryDTO?>> AddPasswordEntryAsync(PasswordEntryDTO dto) {
            try {
                var response = await _http.PostAsJsonAsync("api/PasswordEntries", dto);
                if (response.IsSuccessStatusCode) {
                    var data = await response.Content.ReadFromJsonAsync<PasswordEntryDTO>();
                    return new ApiResponse<PasswordEntryDTO?> {
                        IsSuccess = true,
                        StatusCode = response.StatusCode,
                        Data = data
                    };
                }

                return new ApiResponse<PasswordEntryDTO?> {
                    IsSuccess = false,
                    StatusCode = response.StatusCode,
                    ErrorMessage = $"Failed to add entry. Status code: {response.StatusCode}"
                };
            }catch (Exception ex) {
                return new ApiResponse<PasswordEntryDTO?> {
                    IsSuccess = false,
                    StatusCode = HttpStatusCode.InternalServerError,
                    ErrorMessage = ex.Message
                };
            }
        }

        // PUT (update entry)
        public async Task<ApiResponse<bool>> UpdatePasswordEntryAsync(int id, PasswordEntryDTO dto) {
            try {
                var response = await _http.PutAsJsonAsync($"api/PasswordEntries/{id}", dto);
                if (response.IsSuccessStatusCode) {
                    return new ApiResponse<bool> {
                        IsSuccess = true,
                        StatusCode = response.StatusCode,
                        Data = true
                    };
                }

                return new ApiResponse<bool> {
                    IsSuccess = false,
                    StatusCode = response.StatusCode,
                    ErrorMessage = $"Failed to update entry. Status code: {response.StatusCode}"
                };
            }catch (Exception ex) {
                return new ApiResponse<bool> {
                    IsSuccess = false,
                    StatusCode = HttpStatusCode.InternalServerError,
                    ErrorMessage = ex.Message
                };
            }
        }

        // DELETE entry
        public async Task<ApiResponse<bool>> DeletePasswordEntryAsync(int id) {
            try {
                var response = await _http.DeleteAsync($"api/PasswordEntries/{id}");
                if (response.IsSuccessStatusCode) {
                    return new ApiResponse<bool> {
                        IsSuccess = true,
                        StatusCode = response.StatusCode,
                        Data = true
                    };
                }

                return new ApiResponse<bool> {
                    IsSuccess = false,
                    StatusCode = response.StatusCode,
                    ErrorMessage = $"Failed to delete entry. Status code: {response.StatusCode}"
                };
            }catch (Exception ex) {
                return new ApiResponse<bool> {
                    IsSuccess = false,
                    StatusCode = HttpStatusCode.InternalServerError,
                    ErrorMessage = ex.Message
                };
            }
        }

    }
}
