using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace SmartX.Dashboard.Services;

public class AuthService
{
    private const string ApiKey = "AIzaSyC0rgF8cj-Yfttf903xXw71S_uxble_juc";
    private readonly HttpClient _httpClient = new();

    public async Task<string?> LoginAsync(string email, string password)
    {
        var payload = new
        {
            email = email,
            password = password,
            returnSecureToken = true
        };

        var response = await _httpClient.PostAsJsonAsync(
            $"https://identitytoolkit.googleapis.com/v1/accounts:signInWithPassword?key={ApiKey}",
            payload);

        if (!response.IsSuccessStatusCode) return null;

        var result = await response.Content.ReadFromJsonAsync<FirebaseAuthResponse>();
        return result?.IdToken;
    }

    private class FirebaseAuthResponse
    {
        public string IdToken { get; set; } = string.Empty;
    }
}