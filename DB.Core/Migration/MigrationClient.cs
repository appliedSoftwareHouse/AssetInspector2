using System.Net.Http.Json;
using System.Net.Http.Headers;

namespace DB.Core.Migration
{
    public class MigrationClient
    {
        private HttpClient Client { get; set; }

        private readonly string BaseURL = "https://localhost:50600/";
        private readonly string TokenURL = "API.Core/api/Auth/GetToken";
        //private readonly string AssetsURL = "API.Core/api/Assets/All";
        private readonly string AssetsAllURL = "API.Core/api/Assets/All";
        private readonly string AssetsPageURL = "API.Core/api/Assets/Paged?PageNum=0&PageSize=100";

        public string Token { get; private set; } = "";

        public MigrationClient()
        {
            Client = new();
            GetAPIClient();
        }

        private void GetAPIClient()
        {
            Client = new HttpClient
            {
                BaseAddress = new Uri(BaseURL)
            };
        }

        // Get Authentication Token
        public async Task<bool> GetTokenAsync()
        {
            try
            {
                var request = new LoginRequest();

                var response = await Client.PostAsJsonAsync(TokenURL, request);

                if (!response.IsSuccessStatusCode)
                    return false;

                var result = await response.Content.ReadFromJsonAsync<TokenResponse>();

                Token = result?.Token ?? "";

                return !string.IsNullOrEmpty(Token);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }

        // Get All Assets
        public async Task<ResponseDto<List<AssetViewModel>>> GetAssetsAsync()
        {
            try
            {
                if (string.IsNullOrEmpty(Token))
                {
                    if (!await GetTokenAsync())
                        return new()
                        {
                            IsSuccess = false,
                            Message = "Unable to authenticate API."
                        };
                }

                Client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", Token);

                var response = await Client.GetAsync(AssetsAllURL);

                if (!response.IsSuccessStatusCode)
                {
                    return new()
                    {
                        IsSuccess = false,
                        Message = $"API Error: {response.StatusCode}"
                    };
                }

                var result = await response.Content.ReadFromJsonAsync<
                    ResponseDto<List<AssetViewModel>>>();

                return result ?? new()
                {
                    IsSuccess = false,
                    Message = "Empty API response."
                };
            }
            catch (Exception ex)
            {
                return new()
                {
                    IsSuccess = false,
                    Message = ex.Message
                };
            }
        }

        public async Task<ResponseDto<List<ClassViewModel>>> GetAssetClasses()
        {
            try
            {
                if (string.IsNullOrEmpty(Token))
                {
                    if (!await GetTokenAsync())
                        return new()
                        {
                            IsSuccess = false,
                            Message = "Unable to authenticate API."
                        };
                }
                Client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", Token);
                var response = await Client.GetAsync("API.Core/api/Class");
                if (!response.IsSuccessStatusCode)
                {
                    return new()
                    {
                        IsSuccess = false,
                        Message = $"API Error: {response.StatusCode}"
                    };
                }
                var result = await response.Content.ReadFromJsonAsync<
                    ResponseDto<List<ClassViewModel>>>();
                return result ?? new()
                {
                    IsSuccess = false,
                    Message = "Empty API response."
                };
            }
            catch (Exception ex)
            {
                return new()
                {
                    IsSuccess = false,
                    Message = ex.Message
                };
            }
        }

        public async Task<ResponseDto<List<LocationViewModel>>> GetLocations()
        {
            try
            {
                if (string.IsNullOrEmpty(Token))
                {
                    if (!await GetTokenAsync())
                        return new()
                        {
                            IsSuccess = false,
                            Message = "Unable to authenticate API."
                        };
                }
                Client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", Token);
                var response = await Client.GetAsync("API.Core/api/Location");
                if (!response.IsSuccessStatusCode)
                {
                    return new()
                    {
                        IsSuccess = false,
                        Message = $"API Error: {response.StatusCode}"
                    };
                }
                var result = await response.Content.ReadFromJsonAsync<ResponseDto<List<LocationViewModel>>>();
                return result ?? new()
                {
                    IsSuccess = false,
                    Message = "Empty API response."
                };
            }
            catch (Exception ex)
            {
                return new()
                {
                    IsSuccess = false,
                    Message = ex.Message
                };
            }
            ;
        }
    }

    public class LoginRequest
    {
        public string Username { get; set; } = "Admin";
        public string Password { get; set; } = "123456";
    }

    public class TokenResponse
    {
        public string Token { get; set; } = "";
    }
}