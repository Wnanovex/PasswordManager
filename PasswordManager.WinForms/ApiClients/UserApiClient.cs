using PasswordManager.WinForms.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace PasswordManager.WinForms.ApiClients
{
    public class UserApiClient {

        private readonly HttpClient _http;

        public UserApiClient(string baseUrl, string token = null) {
            _http = new HttpClient { BaseAddress = new Uri(baseUrl) };

            if (!string.IsNullOrEmpty(token)) {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }

        // GET all password entries
        public async Task<ApiResponse<List<UserDTO>>> GetAllUsersAsync() {
            try {
                var response = await _http.GetAsync("api/Users/All");
                if (response.IsSuccessStatusCode) {
                    var data = await response.Content.ReadFromJsonAsync<List<UserDTO>>() ?? new List<UserDTO>();
                    return new ApiResponse<List<UserDTO>> {
                        IsSuccess = true,
                        StatusCode = response.StatusCode,
                        Data = data
                    };
                }

                return new ApiResponse<List<UserDTO>> {
                    IsSuccess = false,
                    StatusCode = response.StatusCode,
                    ErrorMessage = $"Failed to fetch entries. Status code: {response.StatusCode}"
                };
            }catch (Exception ex) {
                return new ApiResponse<List<UserDTO>> {
                    IsSuccess = false,
                    StatusCode = HttpStatusCode.InternalServerError,
                    ErrorMessage = ex.Message
                };
            }
        }

        // GET user by ID
        public async Task<ApiResponse<UserDTO?>> GetByIdUserAsync(int id) {
            try {
                var response = await _http.GetAsync($"api/Users/{id}");
                if (response.IsSuccessStatusCode) {
                    var data = await response.Content.ReadFromJsonAsync<UserDTO>();
                    return new ApiResponse<UserDTO?> {
                        IsSuccess = true,
                        StatusCode = response.StatusCode,
                        Data = data
                    };
                }

                return new ApiResponse<UserDTO?> {
                    IsSuccess = false,
                    StatusCode = response.StatusCode,
                    ErrorMessage = response.StatusCode == HttpStatusCode.NotFound
                        ? "user not found."
                        : $"Failed to fetch user. Status code: {response.StatusCode}"
                };
            }catch (Exception ex){
                return new ApiResponse<UserDTO?> {
                    IsSuccess = false,
                    StatusCode = HttpStatusCode.InternalServerError,
                    ErrorMessage = ex.Message
                };
            }
        }

        // POST (add new user)
        public async Task<ApiResponse<UserDTO?>> AddUserAsync(UserDTO dto) {
            try {
                var response = await _http.PostAsJsonAsync("api/Users", dto);
                if (response.IsSuccessStatusCode) {
                    var data = await response.Content.ReadFromJsonAsync<UserDTO>();
                    return new ApiResponse<UserDTO?> {
                        IsSuccess = true,
                        StatusCode = response.StatusCode,
                        Data = data
                    };
                }

                return new ApiResponse<UserDTO?> {
                    IsSuccess = false,
                    StatusCode = response.StatusCode,
                    ErrorMessage = $"Failed to add user. Status code: {response.StatusCode}"
                };
            }catch (Exception ex) {
                return new ApiResponse<UserDTO?> {
                    IsSuccess = false,
                    StatusCode = HttpStatusCode.InternalServerError,
                    ErrorMessage = ex.Message
                };
            }
        }

        // PUT (update user)
        public async Task<ApiResponse<bool>> UpdateUserAsync(int id, UserDTO dto) {
            try {
                var response = await _http.PutAsJsonAsync($"api/Users/{id}", dto);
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
                    ErrorMessage = $"Failed to update user. Status code: {response.StatusCode}"
                };
            }catch (Exception ex) {
                return new ApiResponse<bool> {
                    IsSuccess = false,
                    StatusCode = HttpStatusCode.InternalServerError,
                    ErrorMessage = ex.Message
                };
            }
        }

        // DELETE user
        public async Task<ApiResponse<bool>> DeleteUserAsync(int id) {
            try {
                var response = await _http.DeleteAsync($"api/Users/{id}");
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
                    ErrorMessage = $"Failed to delete user. Status code: {response.StatusCode}"
                };
            }catch (Exception ex) {
                return new ApiResponse<bool> {
                    IsSuccess = false,
                    StatusCode = HttpStatusCode.InternalServerError,
                    ErrorMessage = ex.Message
                };
            }
        }


        public async Task<bool> AuthenticationAsync(LoginDTO dto) {
            try {
                var response = await _http.PostAsJsonAsync($"api/Users/Authentication", dto);
                if (response.IsSuccessStatusCode) {
                    //var data = await response.Content.ReadFromJsonAsync<bool>();
                    return true;
                }

                return false;
            }catch (Exception ex){
                return false;
            }
        }

        public async Task<bool> isUsingDefaultCredentials() {
            try {
                var response = await _http.GetAsync($"api/Users/IsAuthenticationWithDefaultCredentials");
                if (response.IsSuccessStatusCode) {
                    //var data = await response.Content.ReadFromJsonAsync<bool>();
                    return true;
                }

                return false;
            }catch (Exception ex){
                return false;
            }
        }

    }
}
