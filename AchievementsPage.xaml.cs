using System.Collections.Generic;
using Microsoft.Maui.Controls;
using JackNPoy.Models;
using JackNPoy.Services;

namespace JackNPoy
{
    public partial class AchievementsPage : ContentPage
    {
        private readonly string _userId;
        private readonly FirebaseService _firebase = new();

        public AchievementsPage(string userId)
        {
            InitializeComponent();
            _userId = userId;
            LoadAchievementsAsync();
        }

        private async void LoadAchievementsAsync()
        {
            List<string> unlocked = new();

            if (!string.IsNullOrEmpty(_userId))
                unlocked = await _firebase.GetAchievementsAsync(_userId);

            foreach (var achievement in Achievement.All)
            {
                bool isUnlocked = unlocked.Contains(achievement.Id);

                var frame = new Frame
                {
                    BackgroundColor = isUnlocked
                        ? Color.FromArgb("#33FFFFFF")
                        : Color.FromArgb("#1AFFFFFF"),
                    BorderColor = Colors.Transparent,
                    CornerRadius = 14,
                    Padding = new Thickness(12, 10),
                    HasShadow = false
                };

                var grid = new Grid
                {
                    ColumnDefinitions = new ColumnDefinitionCollection
                    {
                        new ColumnDefinition(GridLength.Auto),
                        new ColumnDefinition(GridLength.Star),
                        new ColumnDefinition(GridLength.Auto)
                    },
                    ColumnSpacing = 10
                };

                var iconLabel = new Label
                {
                    Text = achievement.Icon,
                    FontSize = 26,
                    VerticalOptions = LayoutOptions.Center,
                    Opacity = isUnlocked ? 1.0 : 0.4
                };

                var textStack = new VerticalStackLayout { Spacing = 2, VerticalOptions = LayoutOptions.Center };
                textStack.Children.Add(new Label
                {
                    Text = achievement.Title,
                    FontSize = 14,
                    FontAttributes = FontAttributes.Bold,
                    TextColor = Colors.White,
                    Opacity = isUnlocked ? 1.0 : 0.5
                });
                textStack.Children.Add(new Label
                {
                    Text = achievement.Description,
                    FontSize = 12,
                    TextColor = Colors.White,
                    Opacity = isUnlocked ? 0.8 : 0.4
                });

                if (!string.IsNullOrEmpty(achievement.ThemeReward))
                {
                    var theme = GameTheme.All.Find(t => t.Id == achievement.ThemeReward);
                    if (theme != null)
                    {
                        textStack.Children.Add(new Label
                        {
                            Text = $"\U0001F3A8 Unlocks: {theme.Name} theme",
                            FontSize = 11,
                            TextColor = Color.FromArgb("#FFD700"),
                            Opacity = isUnlocked ? 1.0 : 0.4
                        });
                    }
                }

                var statusLabel = new Label
                {
                    Text = isUnlocked ? "\u2705" : "\U0001F512",
                    FontSize = 20,
                    VerticalOptions = LayoutOptions.Center
                };

                grid.Add(iconLabel, 0, 0);
                grid.Add(textStack, 1, 0);
                grid.Add(statusLabel, 2, 0);

                frame.Content = grid;
                AchievementsList.Children.Add(frame);
            }
        }

        private async void OnBackClicked(object sender, System.EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
