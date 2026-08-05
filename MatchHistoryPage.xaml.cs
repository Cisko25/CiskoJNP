using Microsoft.Maui.Controls;
using JackNPoy.Services;

namespace JackNPoy
{
    public partial class MatchHistoryPage : ContentPage
    {
        private readonly string _userId;
        private readonly FirebaseService _firebase = new();

        public MatchHistoryPage(string userId)
        {
            InitializeComponent();
            _userId = userId;
            LoadHistoryAsync();
        }

        private async void LoadHistoryAsync()
        {
            var records = await _firebase.GetMatchHistoryAsync(_userId);

            LoadingIndicator.IsRunning = false;
            LoadingIndicator.IsVisible = false;

            if (records.Count == 0)
            {
                EmptyLabel.IsVisible = true;
                return;
            }

            foreach (var match in records)
            {
                string resultIcon = match.Result switch
                {
                    "Win" => "\u2705",
                    "Loss" => "\u274C",
                    _ => "\u2796"
                };

                string resultColor = match.Result switch
                {
                    "Win" => "#90EE90",
                    "Loss" => "#FFB6C1",
                    _ => "#FFFFFF"
                };

                var frame = new Frame
                {
                    BackgroundColor = Color.FromArgb("#26FFFFFF"),
                    BorderColor = Colors.Transparent,
                    CornerRadius = 12,
                    Padding = new Thickness(10, 10),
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
                    Text = resultIcon,
                    FontSize = 20,
                    VerticalOptions = LayoutOptions.Center
                };

                var infoStack = new VerticalStackLayout { Spacing = 2, VerticalOptions = LayoutOptions.Center };

                infoStack.Children.Add(new Label
                {
                    Text = $"vs {match.Opponent}",
                    FontSize = 13,
                    FontAttributes = FontAttributes.Bold,
                    TextColor = Colors.White
                });

                infoStack.Children.Add(new Label
                {
                    Text = $"{match.MatchType} \u2022 Score: {match.Score}",
                    FontSize = 11,
                    TextColor = Colors.White,
                    Opacity = 0.7
                });

                infoStack.Children.Add(new Label
                {
                    Text = match.Date,
                    FontSize = 10,
                    TextColor = Colors.White,
                    Opacity = 0.5
                });

                var resultLabel = new Label
                {
                    Text = match.Result,
                    FontSize = 12,
                    FontAttributes = FontAttributes.Bold,
                    TextColor = Color.FromArgb(resultColor),
                    VerticalOptions = LayoutOptions.Center
                };

                grid.Add(iconLabel, 0, 0);
                grid.Add(infoStack, 1, 0);
                grid.Add(resultLabel, 2, 0);

                frame.Content = grid;
                HistoryList.Children.Add(frame);
            }
        }

        private async void OnBackClicked(object sender, System.EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
