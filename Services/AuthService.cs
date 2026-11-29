using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Maui.Authentication;

namespace JackNPoy.Services
{
    public class AuthService
    {
        private const string GoogleClientId = "201439330513-abt434m8s9qbqgp16nv60oefrdmj3bcl.apps.googleusercontent.com";
        private const string GoogleClientSecret = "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";
        private const string RedirectUri = "https://cisjnp.netlify.app/google-callback.html";
        private const string AppCallbackScheme = "com.cisko.jacknpoy://authorize";

        private static string? _codeVerifier;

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
            SecureStorage.Remove("user_photo_url");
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

        public async Task<string?> AuthenticateWithGoogleAsync()
        {
            try
            {
                // Generate PKCE code_verifier and code_challenge
                _codeVerifier = GenerateCodeVerifier();
                var codeChallenge = GenerateCodeChallenge(_codeVerifier);

                var authUrl = $"https://accounts.google.com/o/oauth2/v2/auth?" +
                              $"client_id={GoogleClientId}&" +
                              $"redirect_uri={Uri.EscapeDataString(RedirectUri)}&" +
                              $"response_type=code&" +
                              $"scope={Uri.EscapeDataString("openid profile email")}&" +
                              $"code_challenge={codeChallenge}&" +
                              $"code_challenge_method=S256&" +
                              $"prompt=select_account";

                var result = await WebAuthenticator.Default.AuthenticateAsync(
                    new WebAuthenticatorOptions
                    {
                        Url = new Uri(authUrl),
                        CallbackUrl = new Uri(AppCallbackScheme)
                    });

                string? code = null;
                if (result?.Properties != null && result.Properties.TryGetValue("code", out var c))
                {
                    code = c;
                }
                else if (!string.IsNullOrEmpty(result?.AccessToken))
                {
                    code = result.AccessToken;
                }

                return code;
            }
            catch (TaskCanceledException)
            {
                return null;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Google Auth error: {ex.Message}");
                throw;
            }
        }

        public async Task<(bool success, string? error)> HandleGoogleCodeAsync(string code)
        {
            try
            {
                using var httpClient = new HttpClient();

                var postData = new Dictionary<string, string>
                {
                    { "client_id", GoogleClientId },
                    { "client_secret", GoogleClientSecret },
                    { "code", code },
                    { "grant_type", "authorization_code" },
                    { "redirect_uri", RedirectUri }
                };

                if (!string.IsNullOrEmpty(_codeVerifier))
                {
                    postData["code_verifier"] = _codeVerifier;
                }

                var content = new FormUrlEncodedContent(postData);
                var response = await httpClient.PostAsync("https://oauth2.googleapis.com/token", content);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    try
                    {
                        using var errDoc = JsonDocument.Parse(responseBody);
                        if (errDoc.RootElement.TryGetProperty("error_description", out var desc))
                        {
                            return (false, desc.GetString() ?? responseBody);
                        }
                    }
                    catch { }
                    return (false, $"Token exchange failed: {responseBody}");
                }

                using var doc = JsonDocument.Parse(responseBody);
                var root = doc.RootElement;

                var accessToken = root.TryGetProperty("access_token", out var at) ? at.GetString() : null;

                if (string.IsNullOrEmpty(accessToken))
                {
                    return (false, "No access token received from Google.");
                }

                await SecureStorage.SetAsync("oauth_token", accessToken);
                await SecureStorage.SetAsync("auth_provider", "google");
                await SecureStorage.SetAsync("is_logged_in", "true");

                // Fetch Google User Profile (Name, Photo, ID)
                await FetchGoogleUserInfoAsync(accessToken);

                return (true, null);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        private async Task FetchGoogleUserInfoAsync(string accessToken)
        {
            try
            {
                using var httpClient = new HttpClient();
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

                var response = await httpClient.GetStringAsync("https://www.googleapis.com/oauth2/v2/userinfo");
                using var doc = JsonDocument.Parse(response);
                var root = doc.RootElement;

                if (root.TryGetProperty("id", out var id))
                {
                    await SecureStorage.SetAsync("user_id", id.GetString() ?? string.Empty);
                }
                else if (root.TryGetProperty("sub", out var sub))
                {
                    await SecureStorage.SetAsync("user_id", sub.GetString() ?? string.Empty);
                }

                if (root.TryGetProperty("name", out var name))
                {
                    await SecureStorage.SetAsync("user_name", name.GetString() ?? "Player");
                }
                else if (root.TryGetProperty("given_name", out var givenName))
                {
                    await SecureStorage.SetAsync("user_name", givenName.GetString() ?? "Player");
                }

                if (root.TryGetProperty("picture", out var picture))
                {
                    await SecureStorage.SetAsync("user_photo_url", picture.GetString() ?? string.Empty);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to fetch Google user info: {ex.Message}");
            }
        }

        private static string GenerateCodeVerifier()
        {
            var bytes = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(bytes);
            return Convert.ToBase64String(bytes)
                .TrimEnd('=')
                .Replace('+', '-')
                .Replace('/', '_');
        }

        private static string GenerateCodeChallenge(string codeVerifier)
        {
            using var sha256 = SHA256.Create();
            var challengeBytes = sha256.ComputeHash(Encoding.ASCII.GetBytes(codeVerifier));
            return Convert.ToBase64String(challengeBytes)
                .TrimEnd('=')
                .Replace('+', '-')
                .Replace('/', '_');
        }
    }
}
