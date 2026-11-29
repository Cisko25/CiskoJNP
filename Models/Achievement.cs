using System.Collections.Generic;

namespace JackNPoy.Models
{
    public class Achievement
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Icon { get; set; }
        public string ThemeReward { get; set; }

        public static List<Achievement> All => new()
        {
            new() { Id = "first_win", Title = "First Blood", Description = "Win your first game", Icon = "\u2694\uFE0F" },
            new() { Id = "streak_5", Title = "On Fire", Description = "Win 5 in a row", Icon = "\U0001F525", ThemeReward = "sunset" },
            new() { Id = "streak_10", Title = "Unstoppable", Description = "Win 10 in a row", Icon = "\u26A1", ThemeReward = "neon" },
            new() { Id = "wins_10", Title = "Getting Good", Description = "Win 10 total games", Icon = "\U0001F44D" },
            new() { Id = "wins_50", Title = "Veteran", Description = "Win 50 total games", Icon = "\U0001F3C5", ThemeReward = "ocean" },
            new() { Id = "wins_100", Title = "Legend", Description = "Win 100 total games", Icon = "\U0001F451", ThemeReward = "galaxy" },
            new() { Id = "dynamite_win", Title = "Boom Master", Description = "Win with Dynamite 5 times", Icon = "\U0001F9E8" },
            new() { Id = "play_100", Title = "Dedicated", Description = "Play 100 rounds", Icon = "\U0001F3AE" },
        };
    }

    public class PlayerStats
    {
        public int TotalWins { get; set; }
        public int BestStreak { get; set; }
        public int CurrentStreak { get; set; }
        public int DynamiteWins { get; set; }
        public int TotalGamesPlayed { get; set; }
    }
}

