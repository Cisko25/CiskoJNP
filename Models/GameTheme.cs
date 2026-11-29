using System.Collections.Generic;

namespace JackNPoy.Models
{
    public class GameTheme
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string GradientStart { get; set; }
        public string GradientMid { get; set; }
        public string GradientEnd { get; set; }
        public string ButtonColor { get; set; }
        public string AccentColor { get; set; }
        public string RequiredAchievement { get; set; }

        public static List<GameTheme> All => new()
        {
            new()
            {
                Id = "default",
                Name = "Default",
                GradientStart = "#667eea",
                GradientMid = "#764ba2",
                GradientEnd = "#f093fb",
                ButtonColor = "#33FFFFFF",
                AccentColor = "#FF6B6B",
                RequiredAchievement = null
            },
            new()
            {
                Id = "sunset",
                Name = "Sunset",
                GradientStart = "#f12711",
                GradientMid = "#f5af19",
                GradientEnd = "#f09819",
                ButtonColor = "#33FFFFFF",
                AccentColor = "#FF4500",
                RequiredAchievement = "streak_5"
            },
            new()
            {
                Id = "neon",
                Name = "Neon",
                GradientStart = "#0f0c29",
                GradientMid = "#302b63",
                GradientEnd = "#24c6dc",
                ButtonColor = "#3300FFCC",
                AccentColor = "#00FFCC",
                RequiredAchievement = "streak_10"
            },
            new()
            {
                Id = "ocean",
                Name = "Ocean",
                GradientStart = "#2193b0",
                GradientMid = "#1a6b7a",
                GradientEnd = "#6dd5ed",
                ButtonColor = "#33FFFFFF",
                AccentColor = "#00CED1",
                RequiredAchievement = "wins_50"
            },
            new()
            {
                Id = "galaxy",
                Name = "Galaxy",
                GradientStart = "#0f0c29",
                GradientMid = "#1a1a2e",
                GradientEnd = "#4a148c",
                ButtonColor = "#33C0C0C0",
                AccentColor = "#C0C0C0",
                RequiredAchievement = "wins_100"
            }
        };
    }
}

