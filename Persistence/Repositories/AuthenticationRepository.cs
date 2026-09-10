using Application.Interfaces;
using Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Supabase.Interfaces;
using System.Text;

public class AuthenticationRepository : IAuthenticationRepository
{
    private readonly ISupabaseClientProvider _provider;
    private readonly IConfiguration _config;

    public AuthenticationRepository(ISupabaseClientProvider provider, IConfiguration config)
    {
        _provider = provider;
        _config = config;
    }


    //email confirm temp disabled
    public async Task<(string? UserId, string? AccessToken)> SignUpNoEmail(string email, string password, string username, string? avatarUrl)
    {
        var client = _provider.GetClient();

        try
        {
            var response = await client.Auth.SignUp(email, password,
                new Supabase.Gotrue.SignUpOptions
                {
                    Data = new Dictionary<string, object>
                    {
                        { "username", username },
                        { "avatar_url", "" }
                    }
                });

            if (response == null || response.User == null)
                return (null, null);

            return (
                response.User.Id,
                response.AccessToken
            );
        }
        catch (Exception)
        {
            return (null, null);
        }
    }

    //code for when i implement smtp
    public async Task<string?> SignUp(string email, string password, string username, string? avatarUrl)
    {
        var client = _provider.GetClient();

        var response = await client.Auth.SignUp(email, password,
            new Supabase.Gotrue.SignUpOptions
            {
                Data = new Dictionary<string, object>
                {
                    { "username", username },
                    { "avatar_url", "" }
                }
            });

        return response?.User?.Id;
    }

    public async Task<(string? AccessToken, string? RefreshToken, string? UserId)> Login(string email, string password)
    {
        var client = _provider.GetClient();

        var response = await client.Auth.SignIn(email, password);


        if (response == null || response.User == null)
            return (null, null, null);

        return (
            response.AccessToken,
            response.RefreshToken,
            response.User.Id
        );
    }

    public async Task<bool> DeleteAccount(string userId)
    {
        var supabaseUrl = _config["SUPABASE_URL"];
        var serviceKey = _config["SUPABASE_SERVICE_KEY"];

        if (string.IsNullOrEmpty(supabaseUrl) || string.IsNullOrEmpty(serviceKey))
            return false;

        using var httpClient = new HttpClient();
        httpClient.DefaultRequestHeaders.Add("apikey", serviceKey);
        httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {serviceKey}");

        var url = $"{supabaseUrl}/auth/v1/admin/users/{userId}";
        var response = await httpClient.DeleteAsync(url);

        return response.IsSuccessStatusCode;
    }

    public async Task<bool> ResendConfirmationEmail(string email)
    {
        try
        {
            using var httpClient = new HttpClient();
            var supabaseUrl = _config["SUPABASE_URL"];
            var supabaseKey = _config["SUPABASE_KEY"];

            if (string.IsNullOrEmpty(supabaseUrl) || string.IsNullOrEmpty(supabaseKey))
                return false;

            httpClient.DefaultRequestHeaders.Add("apikey", supabaseKey);

            var body = new
            {
                type = "signup",
                email = email
            };

            var content = new StringContent(
                System.Text.Json.JsonSerializer.Serialize(body),
                Encoding.UTF8,
                "application/json"
            );

            var response = await httpClient.PostAsync($"{supabaseUrl}/auth/v1/resend", content);

            return response.IsSuccessStatusCode;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public async Task<bool> SendPasswordResetEmail(string email)
    {
        var client = _provider.GetClient();
        try
        {
            var webUrl = _config["WEB_PAGE_URL"] ?? "https://localhost:7287";
            var redirectUrl = $"{webUrl}/auth/reset-password";
            
            var res = await client.Auth.ResetPasswordForEmail(email);
            return res;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public async Task<(bool IsSuccess, string? ErrorMessage, string? AccessToken, string? RefreshToken, string? UserId)> VerifyTokenHash(string tokenHash, string type)
    {
        try
        {
            using var httpClient = new System.Net.Http.HttpClient();
            var supabaseUrl = _config["SUPABASE_URL"];
            var supabaseKey = _config["SUPABASE_KEY"];

            httpClient.DefaultRequestHeaders.Add("apikey", supabaseKey);
            httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", supabaseKey);
            
            var body = new { token_hash = tokenHash, type = type.ToLower() };
            var content = new System.Net.Http.StringContent(System.Text.Json.JsonSerializer.Serialize(body), System.Text.Encoding.UTF8, "application/json");
            
            var response = await httpClient.PostAsync($"{supabaseUrl}/auth/v1/verify", content);
            
            if (response.IsSuccessStatusCode)
            {
                var contentStr = await response.Content.ReadAsStringAsync();

                // Parse manually — the SDK's Session type requires Newtonsoft options to map snake_case
                using var doc = System.Text.Json.JsonDocument.Parse(contentStr);
                var root = doc.RootElement;

                var accessToken  = root.TryGetProperty("access_token",  out var atProp)  ? atProp.GetString()  : null;
                var refreshToken = root.TryGetProperty("refresh_token", out var rtProp)  ? rtProp.GetString()  : null;
                string? userId   = null;

                if (root.TryGetProperty("user", out var userProp))
                {
                    if (userProp.TryGetProperty("id", out var idProp))
                        userId = idProp.GetString();
                }

                if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(accessToken))
                    return (false, "La respuesta de Supabase no contiene una sesión válida.", null, null, null);

                return (true, null, accessToken, refreshToken, userId);
            }

            var errorBody = await response.Content.ReadAsStringAsync();
            return (false, $"Error verificando token ({(int)response.StatusCode}): {errorBody}", null, null, null);
        }
        catch (Exception ex)
        {
            return (false, ex.Message, null, null, null);
        }
    }

    public async Task<bool> UpdatePassword(string newPassword)
    {
        var client = _provider.GetClient();
        try
        {
            var user = await client.Auth.Update(new Supabase.Gotrue.UserAttributes { Password = newPassword });
            return user != null;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public async Task<bool> UpdatePassword(string newPassword, string accessToken, string refreshToken)
    {
        try
        {
            var url = _config["SUPABASE_URL"]!;
            var key = _config["SUPABASE_KEY"]!;

            var scopedClient = new Supabase.Client(url, key, new Supabase.SupabaseOptions
            {
                AutoRefreshToken = false,
                AutoConnectRealtime = false
            });
            await scopedClient.InitializeAsync();

            await scopedClient.Auth.SetSession(accessToken, refreshToken);

            var user = await scopedClient.Auth.Update(new Supabase.Gotrue.UserAttributes { Password = newPassword });
            return user != null;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error Supabase UpdatePassword: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> LogOut()
    {
        var client = _provider.GetClient();
        try
        {
            await client.Auth.SignOut();
        }
        catch
        {
            return false;
        }

        return true;
    }
}