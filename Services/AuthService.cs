using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace JackNPoy.Services
{
    public class AuthService
    {
        private const string FacebookAppId = "2454335718407966";
        private const string FacebookAppSecret = "ea82f02031261e99983b41d75c045c3c";
        private const string RedirectUri = "https://www.facebook.com/connect/login_success.html";

        public string GetFacebookAuthUrl()
        {
            return $"https://www.facebook.com/v18.0/dialog/oauth?" +
                   $"client_id={FacebookAppId}&" +
                   $"redirect_uri={Uri.EscapeDataString(RedirectUri)}&" +
                   $"response_type=code&" +
                   $"scope=email,public_profile";
        }

        public string GetRedirectUri() => RedirectUri;

        public async Task<bool> HandleFacebookCodeAsync(string code)
        {
            try
            {
                var accessToken = await ExchangeCodeForTokenAsync(code);

                if (!string.IsNullOrEmpty(accessToken))
                {
                    await SecureStorage.SetAsync("oauth_token", accessToken);
                    await SecureStorage.SetAsync("auth_provider", "facebook");
                    await SecureStorage.SetAsync("is_logged_in", "true");

                    await FetchFacebookUserInfoAsync(accessToken);
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Facebook login error: {ex.Message}");
                throw;
            }
        }

        private async Task<string> ExchangeCodeForTokenAsync(string code)
        {
            using var httpClient = new HttpClient();
            var tokenUrl =
                $"https://graph.facebook.com/v18.0/oauth/access_token?" +
                $"client_id={FacebookAppId}&" +
                $"client_secret={FacebookAppSecret}&" +
                $"redirect_uri={Uri.EscapeDataString(RedirectUri)}&" +
                $"code={code}";

            var response = await httpClient.GetStringAsync(tokenUrl);

            var tokenStart = response.IndexOf("\"access_token\":\"") + 16;
            if (tokenStart > 15)
            {
                var tokenEnd = response.IndexOf("\"", tokenStart);
                return response.Substring(tokenStart, tokenEnd - tokenStart);
            }

            return null;
        }

        private async Task FetchFacebookUserInfoAsync(string accessToken)
        {
            try
            {
                using var httpClient = new HttpClient();
                var json = await httpClient.GetStringAsync(
                    $"https://graph.facebook.com/me?fields=id,name,email&access_token={accessToken}");

                var idStart = json.IndexOf("\"id\":\"") + 6;
                if (idStart > 5)
                {
                    var idEnd = json.IndexOf("\"", idStart);
                    var id = json.Substring(idStart, idEnd - idStart);
                    await SecureStorage.SetAsync("user_id", id);
                }

                var nameStart = json.IndexOf("\"name\":\"") + 8;
                if (nameStart > 7)
                {
                    var nameEnd = json.IndexOf("\"", nameStart);
                    var name = json.Substring(nameStart, nameEnd - nameStart);
                    await SecureStorage.SetAsync("user_name", name);
                }
            }
            catch
            {
            }
        }

        public async Task<string> GetUserIdAsync()
        {
            return await SecureStorage.GetAsync("user_id") ?? string.Empty;
        }

        public async Task<bool> IsLoggedInAsync()
        {
            var isLoggedIn = await SecureStorage.GetAsync("is_logged_in");
            return isLoggedIn == "true";
        }

        public async Task LogoutAsync()
        {
            SecureStorage.Remove("oauth_token");
            SecureStorage.Remove("auth_provider");
            SecureStorage.Remove("is_logged_in");
            SecureStorage.Remove("user_name");
            SecureStorage.Remove("user_id");
            await Task.CompletedTask;
        }

        public async Task<string> GetAuthProviderAsync()
        {
            return await SecureStorage.GetAsync("auth_provider") ?? string.Empty;
        }

        public async Task<string> GetUserNameAsync()
        {
            return await SecureStorage.GetAsync("user_name") ?? "Guest";
        }

        public async Task<string> GetAccessTokenAsync()
        {
            return await SecureStorage.GetAsync("oauth_token") ?? string.Empty;
        }

        public async Task<string?> GetUserPhotoUrlAsync()
        {
            return await SecureStorage.GetAsync("user_photo_url");
        }

        public Task<string?> AuthenticateWithGoogleAsync()
        {
            return Task.FromResult<string?>(null);
        }

        public Task<(bool success, string? error)> HandleGoogleCodeAsync(string code)
        {
            return Task.FromResult((false, (string?)"Google login is not enabled"));
        }
    }
}

