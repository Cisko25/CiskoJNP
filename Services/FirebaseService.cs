using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace JackNPoy.Services
{
    public class FirebaseService
    {
        private const string DatabaseUrl = "https://cisjnp-default-rtdb.asia-southeast1.firebasedatabase.app";
        private readonly HttpClient _httpClient = new();

        public async Task<int> GetWinsAsync(string userId)
        {
            try
            {
                var response = await _httpClient.GetStringAsync(
                    $"{DatabaseUrl}/users/{userId}/wins.json");

                if (int.TryParse(response?.Trim('"'), out var wins))
                    return wins;

                return 0;
            }
            catch
            {
                return 0;
            }
        }

        public async Task<int> GetBestStreakAsync(string userId)
        {
            try
            {
                var response = await _httpClient.GetStringAsync(
                    $"{DatabaseUrl}/users/{userId}/bestStreak.json");

                if (int.TryParse(response?.Trim('"'), out var streak))
                    return streak;

                return 0;
            }
            catch
            {
                return 0;
            }
        }

        public async Task<int> GetCurrentStreakAsync(string userId)
        {
            try
            {
                var response = await _httpClient.GetStringAsync(
                    $"{DatabaseUrl}/users/{userId}/currentStreak.json");

                if (int.TryParse(response?.Trim('"'), out var streak))
                    return streak;

                return 0;
            }
            catch
            {
                return 0;
            }
        }

        public async Task UpdateCurrentStreakAsync(string userId, int currentStreak)
        {
            try
            {
                var json = $"{{\"currentStreak\":{currentStreak}}}";
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                await _httpClient.PatchAsync(
                    $"{DatabaseUrl}/users/{userId}.json", content);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Firebase error: {ex.Message}");
            }
        }

        public async Task IncrementWinsAsync(string userId, string userName)
        {
            try
            {
                var currentWins = await GetWinsAsync(userId);
                var newWins = currentWins + 1;

                var json = $"{{\"wins\":{newWins},\"name\":\"{EscapeJson(userName)}\"}}";
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                await _httpClient.PatchAsync(
                    $"{DatabaseUrl}/users/{userId}.json", content);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Firebase error: {ex.Message}");
            }
        }

        public async Task UpdateBestStreakAsync(string userId, int bestStreak)
        {
            try
            {
                var json = $"{{\"bestStreak\":{bestStreak}}}";
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                await _httpClient.PatchAsync(
                    $"{DatabaseUrl}/users/{userId}.json", content);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Firebase error: {ex.Message}");
            }
        }

        public async Task SaveUserAsync(string userId, string userName)
        {
            try
            {
                var currentWins = await GetWinsAsync(userId);

                var json = $"{{\"name\":\"{EscapeJson(userName)}\",\"wins\":{currentWins}}}";
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                await _httpClient.PutAsync(
                    $"{DatabaseUrl}/users/{userId}.json", content);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Firebase error: {ex.Message}");
            }
        }

        public async Task<List<string>> GetAchievementsAsync(string userId)
        {
            try
            {
                var response = await _httpClient.GetStringAsync(
                    $"{DatabaseUrl}/users/{userId}/achievements.json");

                if (string.IsNullOrEmpty(response) || response == "null")
                    return new List<string>();

                var cleaned = response.Trim('[', ']', '"');
                return cleaned.Split(new[] { "\",\"" }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => s.Trim('"')).ToList();
            }
            catch
            {
                return new List<string>();
            }
        }

        public async Task SaveAchievementsAsync(string userId, List<string> achievements)
        {
            try
            {
                var items = string.Join(",", achievements.Select(a => $"\"{a}\""));
                var json = $"{{\"achievements\":[{items}]}}";
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                await _httpClient.PatchAsync(
                    $"{DatabaseUrl}/users/{userId}.json", content);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Firebase error: {ex.Message}");
            }
        }

        public async Task<int> GetStatAsync(string userId, string statName)
        {
            try
            {
                var response = await _httpClient.GetStringAsync(
                    $"{DatabaseUrl}/users/{userId}/stats/{statName}.json");

                if (int.TryParse(response?.Trim('"'), out var val))
                    return val;

                return 0;
            }
            catch
            {
                return 0;
            }
        }

        public async Task UpdateStatAsync(string userId, string statName, int value)
        {
            try
            {
                var json = $"{{\"{statName}\":{value}}}";
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                await _httpClient.PatchAsync(
                    $"{DatabaseUrl}/users/{userId}/stats.json", content);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Firebase error: {ex.Message}");
            }
        }

        public async Task<string> GetSelectedThemeAsync(string userId)
        {
            try
            {
                var response = await _httpClient.GetStringAsync(
                    $"{DatabaseUrl}/users/{userId}/selectedTheme.json");

                var theme = response?.Trim('"');
                return (theme == "null" || string.IsNullOrEmpty(theme)) ? "default" : theme;
            }
            catch
            {
                return "default";
            }
        }

        public async Task SetSelectedThemeAsync(string userId, string themeId)
        {
            try
            {
                var json = $"{{\"selectedTheme\":\"{themeId}\"}}";
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                await _httpClient.PatchAsync(
                    $"{DatabaseUrl}/users/{userId}.json", content);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Firebase error: {ex.Message}");
            }
        }

        public async Task SaveMatchRecordAsync(string userId, string date, string opponent, string result, string score, string matchType, string theme)
        {
            try
            {
                var json = $"{{\"date\":\"{EscapeJson(date)}\",\"opponent\":\"{EscapeJson(opponent)}\",\"result\":\"{EscapeJson(result)}\",\"score\":\"{EscapeJson(score)}\",\"matchType\":\"{EscapeJson(matchType)}\",\"theme\":\"{EscapeJson(theme)}\"}}";
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                await _httpClient.PostAsync(
                    $"{DatabaseUrl}/users/{userId}/matchHistory.json", content);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Firebase error: {ex.Message}");
            }
        }

        public async Task<List<Models.MatchRecord>> GetMatchHistoryAsync(string userId)
        {
            var records = new List<Models.MatchRecord>();
            try
            {
                var response = await _httpClient.GetStringAsync(
                    $"{DatabaseUrl}/users/{userId}/matchHistory.json");

                if (string.IsNullOrEmpty(response) || response == "null")
                    return records;

                var entries = response.Trim('{', '}').Split(new[] { "},\"" }, StringSplitOptions.RemoveEmptyEntries);

                foreach (var entry in entries)
                {
                    var clean = entry.Contains(":{") ? entry.Substring(entry.IndexOf(":{") + 1) : entry;
                    clean = clean.Trim('{', '}', '"');

                    var record = new Models.MatchRecord();

                    var pairs = clean.Split(new[] { "\",\"" }, StringSplitOptions.None);
                    foreach (var pair in pairs)
                    {
                        var kv = pair.Split(new[] { "\":\"" }, 2, StringSplitOptions.None);
                        if (kv.Length < 2) continue;

                        var key = kv[0].Trim('"');
                        var val = kv[1].Trim('"');

                        switch (key)
                        {
                            case "date": record.Date = val; break;
                            case "opponent": record.Opponent = val; break;
                            case "result": record.Result = val; break;
                            case "score": record.Score = val; break;
                            case "matchType": record.MatchType = val; break;
                            case "theme": record.Theme = val; break;
                        }
                    }

                    if (!string.IsNullOrEmpty(record.Date))
                        records.Add(record);
                }

                records.Reverse();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Firebase error: {ex.Message}");
            }

            return records;
        }

        private string EscapeJson(string value)
        {
            return value?.Replace("\\", "\\\\").Replace("\"", "\\\"") ?? "";
        }
    }
}

