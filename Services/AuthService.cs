using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace JackNPoy.Services
{
    public class AuthService
    {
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

