using System.Collections.Generic;
using System.Linq;
using JackNPoy.Models;

namespace JackNPoy.Services
{
    public class AchievementService
    {
        public List<string> CheckAchievements(PlayerStats stats, List<string> alreadyUnlocked)
        {
            var newlyUnlocked = new List<string>();

            foreach (var achievement in Achievement.All)
            {
                if (alreadyUnlocked.Contains(achievement.Id))
                    continue;

                bool earned = achievement.Id switch
                {
                    "first_win" => stats.TotalWins >= 1,
                    "streak_5" => stats.BestStreak >= 5 || stats.CurrentStreak >= 5,
                    "streak_10" => stats.BestStreak >= 10 || stats.CurrentStreak >= 10,
                    "wins_10" => stats.TotalWins >= 10,
                    "wins_50" => stats.TotalWins >= 50,
                    "wins_100" => stats.TotalWins >= 100,
                    "dynamite_win" => stats.DynamiteWins >= 5,
                    "play_100" => stats.TotalGamesPlayed >= 100,
                    _ => false
                };

                if (earned)
                    newlyUnlocked.Add(achievement.Id);
            }

            return newlyUnlocked;
        }

        public List<string> GetUnlockedThemes(List<string> unlockedAchievements)
        {
            var themes = new List<string> { "default" };

            foreach (var theme in GameTheme.All)
            {
                if (theme.RequiredAchievement == null)
                    continue;

                if (unlockedAchievements.Contains(theme.RequiredAchievement))
                    themes.Add(theme.Id);
            }

            return themes;
        }
    }
}

