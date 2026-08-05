using System.Collections.Generic;
using System.Linq;
using Microsoft.Maui.Controls;
using JackNPoy.Models;
using JackNPoy.Services;

namespace JackNPoy
{
    public partial class GameModeSelectionPage : ContentPage
    {
        private readonly string _userName;
        private readonly string _userId;
        private readonly FirebaseService _firebase = new();
        private readonly AchievementService _achievementService = new();
        private bool _isVsAI;
        private AIDifficulty _difficulty = AIDifficulty.Easy;
        private int _bestOf = 1;
        private string _selectedTheme = "default";
        private List<string> _unlockedAchievements = new();

        private const string SelectedColor = "#667eea";
        private const string UnselectedColor = "#33FFFFFF";

        public GameModeSelectionPage(string userName, string userId)
        {
            InitializeComponent();
            _userName = userName;
            _userId = userId;

            HighlightButton(BtnVsPlayer, new[] { BtnVsPlayer, BtnVsAI });
            HighlightButton(BtnEasy, new[] { BtnEasy, BtnMedium, BtnHard });
            HighlightButton(BtnSingle, new[] { BtnSingle, BtnBo3, BtnBo5 });

            LoadThemesAsync();

            if (!string.IsNullOrEmpty(_userId))
                HistoryButton.IsVisible = true;
        }

        private async void LoadThemesAsync()
        {
            if (!string.IsNullOrEmpty(_userId))
            {
                _unlockedAchievements = await _firebase.GetAchievementsAsync(_userId);
                _selectedTheme = await _firebase.GetSelectedThemeAsync(_userId);
            }

            var unlockedThemes = _achievementService.GetUnlockedThemes(_unlockedAchievements);
            BuildThemePicker(unlockedThemes);
        }

        private void BuildThemePicker(List<string> unlockedThemes)
        {
            ThemeContainer.Children.Clear();

            foreach (var theme in GameTheme.All)
            {
                bool isUnlocked = unlockedThemes.Contains(theme.Id);
                bool isSelected = theme.Id == _selectedTheme;

                var btn = new Button
                {
                    Text = isUnlocked ? theme.Name : $"🔒 {theme.Name}",
                    FontSize = 13,
                    TextColor = Colors.White,
                    BackgroundColor = isSelected
                        ? Color.FromArgb(SelectedColor)
                        : Color.FromArgb(UnselectedColor),
                    CornerRadius = 12,
                    Padding = new Thickness(12, 8),
                    Margin = new Thickness(4),
                    IsEnabled = isUnlocked,
                    Opacity = isUnlocked ? 1.0 : 0.5,
                    ClassId = theme.Id
                };

                btn.Clicked += OnThemeSelected;
                ThemeContainer.Children.Add(btn);
            }
        }

        private async void OnThemeSelected(object? sender, EventArgs e)
        {
            var btn = sender as Button;
            if (btn == null) return;

            _selectedTheme = btn.ClassId;

            foreach (var child in ThemeContainer.Children.OfType<Button>())
            {
                child.BackgroundColor = child.ClassId == _selectedTheme
                    ? Color.FromArgb(SelectedColor)
                    : Color.FromArgb(UnselectedColor);
            }

            if (!string.IsNullOrEmpty(_userId))
                await _firebase.SetSelectedThemeAsync(_userId, _selectedTheme);
        }

        private void OnOpponentSelected(object sender, EventArgs e)
        {
            if (sender is not Button btn) return;
            HighlightButton(btn, new[] { BtnVsPlayer, BtnVsAI });

            _isVsAI = btn == BtnVsAI;
            DifficultyFrame.IsVisible = _isVsAI;
        }

        private void OnDifficultySelected(object sender, EventArgs e)
        {
            if (sender is not Button btn) return;
            HighlightButton(btn, new[] { BtnEasy, BtnMedium, BtnHard });

            if (btn == BtnEasy) _difficulty = AIDifficulty.Easy;
            else if (btn == BtnMedium) _difficulty = AIDifficulty.Medium;
            else _difficulty = AIDifficulty.Hard;
        }

        private void OnMatchTypeSelected(object sender, EventArgs e)
        {
            if (sender is not Button btn) return;
            HighlightButton(btn, new[] { BtnSingle, BtnBo3, BtnBo5 });

            if (btn == BtnSingle) _bestOf = 1;
            else if (btn == BtnBo3) _bestOf = 3;
            else _bestOf = 5;
        }

        private async void OnStartMatchClicked(object sender, EventArgs e)
        {
            var config = new GameConfig
            {
                IsVsAI = _isVsAI,
                Difficulty = _difficulty,
                BestOf = _bestOf,
                TimerEnabled = TimerSwitch.IsToggled,
                SelectedTheme = _selectedTheme
            };

            await Navigation.PushAsync(new MainPage(_userName, _userId, config));
        }

        private async void OnAchievementsClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AchievementsPage(_userId));
        }

        private async void OnHistoryClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new MatchHistoryPage(_userId));
        }

        private void HighlightButton(Button selected, Button[] group)
        {
            foreach (var btn in group)
                btn.BackgroundColor = Color.FromArgb(UnselectedColor);

            selected.BackgroundColor = Color.FromArgb(SelectedColor);
        }
    }
}
