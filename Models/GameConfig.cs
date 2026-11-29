namespace JackNPoy.Models
{
    public enum AIDifficulty
    {
        Easy,
        Medium,
        Hard
    }

    public class GameConfig
    {
        public bool IsVsAI { get; set; }
        public AIDifficulty Difficulty { get; set; } = AIDifficulty.Easy;
        public int BestOf { get; set; } = 1;
        public bool TimerEnabled { get; set; }
        public string SelectedTheme { get; set; } = "default";
    }
}

