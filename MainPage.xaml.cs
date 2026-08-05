using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using JackNPoy.Models;
using JackNPoy.Services;

namespace JackNPoy
{
    public partial class MainPage : ContentPage
    {
        private readonly FirebaseService _firebase = new();
        private readonly AchievementService _achievementService = new();
        private readonly Random _random = new();
        private readonly string _userName;
        private readonly string _userId;
        private readonly GameConfig _config;
        private bool _animating;
        private List<string> _unlockedAchievements = new();
        private int _totalGamesPlayed;
        private int _dynamiteWins;
        private int _totalWins;

        private string? _player1Choice;
        private string? _player2Choice;
        private bool _isPlayer1Turn = true;
        private int _roundsWonP1;
        private int _roundsWonP2;
        private int _currentRound;
        private int _currentStreak;
        private int _bestStreak;
        private bool _dynamiteUsedP1;
        private bool _dynamiteUsedP2;
        private bool _timerRunning;
        private string? _lastP1Choice;

        private static readonly string[] Choices = { "✊", "✋", "✌️" };
        private const string Dynamite = "🧨";

        public MainPage() : this("Guest", "", new GameConfig()) { }

        public MainPage(string userName, string userId) : this(userName, userId, new GameConfig()) { }

        public MainPage(string userName, string userId, GameConfig config)
        {
            InitializeComponent();
            _userName = userName;
            _userId = userId;
            _config = config;
            _currentRound = 1;

            PlayerNameLabel.Text = _userName;
            Player1NameDisplay.Text = _userName;
            Player2NameDisplay.Text = _config.IsVsAI ? "AI" : "Opponent";
            TurnLabel.Text = $"{_userName}'s Turn";

            UpdateRoundLabel();
            LoadWinsAsync();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            _animating = true;
            StartFloatingEmojis();
            LoadAvatarAsync();
            ApplyTheme();
        }

        private async void LoadAvatarAsync()
        {
            if (!string.IsNullOrEmpty(_userId))
            {
                var authService = new AuthService();
                var provider = await authService.GetAuthProviderAsync();

                if (provider == "google")
                {
                    var photoUrl = await authService.GetUserPhotoUrlAsync();
                    if (!string.IsNullOrEmpty(photoUrl))
                        AvatarImage.Source = photoUrl;
                }
                else
                {
                    var token = await authService.GetAccessTokenAsync();
                    if (!string.IsNullOrEmpty(token))
                        AvatarImage.Source = $"https://graph.facebook.com/{_userId}/picture?type=large&width=100&height=100&access_token={token}";
                    else
                        AvatarImage.Source = $"https://graph.facebook.com/{_userId}/picture?type=large&width=100&height=100";
                }
            }
        }

        private void ApplyTheme()
        {
            var theme = GameTheme.All.FirstOrDefault(t => t.Id == _config.SelectedTheme)
                        ?? GameTheme.All.First();

            this.Background = new LinearGradientBrush
            {
                StartPoint = new Point(0, 0),
                EndPoint = new Point(1, 1),
                GradientStops = new GradientStopCollection
                {
                    new GradientStop(Color.FromArgb(theme.GradientStart), 0.0f),
                    new GradientStop(Color.FromArgb(theme.GradientMid), 0.5f),
                    new GradientStop(Color.FromArgb(theme.GradientEnd), 1.0f)
                }
            };

            var buttonColor = Color.FromArgb(theme.ButtonColor);
            RockButton.BackgroundColor = buttonColor;
            PaperButton.BackgroundColor = buttonColor;
            ScissorsButton.BackgroundColor = buttonColor;
            DynamiteButton.BackgroundColor = buttonColor;
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            _animating = false;
            _timerRunning = false;
        }

        private async void LoadWinsAsync()
        {
            if (!string.IsNullOrEmpty(_userId))
            {
                _totalWins = await _firebase.GetWinsAsync(_userId);
                _bestStreak = await _firebase.GetBestStreakAsync(_userId);
                _currentStreak = await _firebase.GetCurrentStreakAsync(_userId);
                _dynamiteWins = await _firebase.GetStatAsync(_userId, "dynamiteWins");
                _totalGamesPlayed = await _firebase.GetStatAsync(_userId, "totalGamesPlayed");
                _unlockedAchievements = await _firebase.GetAchievementsAsync(_userId);

                WinCountLabel.Text = $"\U0001F3C6 Wins: {_totalWins}";

                if (_bestStreak > 0)
                {
                    BestStreakLabel.Text = $"\U0001F525 Best: {_bestStreak}";
                    BestStreakLabel.IsVisible = true;
                }

                if (_currentStreak >= 2)
                    UpdateStreakDisplay();
            }
        }

        private void UpdateRoundLabel()
        {
            if (_config.BestOf > 1)
                RoundLabel.Text = $"Round {_currentRound} \u2022 First to {(_config.BestOf / 2) + 1}";
            else
                RoundLabel.Text = "";
        }

        private async void OnChoiceButtonClicked(object sender, EventArgs e)
        {
            var choice = (sender as Button)?.Text;
            if (choice == null) return;

            _timerRunning = false;

            if (_isPlayer1Turn)
            {
                if (choice == Dynamite && _dynamiteUsedP1) return;
                if (choice == Dynamite) _dynamiteUsedP1 = true;

                _player1Choice = choice;
                _lastP1Choice = choice;
                Player1EmojiLabel.Text = "✔️";
                _isPlayer1Turn = false;

                if (_dynamiteUsedP1)
                    DynamiteButton.Opacity = 0.4;

                if (_config.IsVsAI)
                {
                    DisableButtons();
                    TurnLabel.Text = "AI is choosing...";
                    await Task.Delay(_random.Next(500, 900));
                    await MakeAIChoice();
                }
                else
                {
                    TurnLabel.Text = "Player 2's Turn";
                    if (_config.TimerEnabled)
                        StartTimer(isPlayer1: false);
                }
            }
            else
            {
                if (choice == Dynamite && _dynamiteUsedP2) return;
                if (choice == Dynamite) _dynamiteUsedP2 = true;

                _player2Choice = choice;
                await ResolveRound();
            }
        }

        private async Task MakeAIChoice()
        {
            string aiChoice;

            if (!_dynamiteUsedP2 && _random.NextDouble() < 0.05)
            {
                aiChoice = Dynamite;
                _dynamiteUsedP2 = true;
            }
            else
            {
                aiChoice = _config.Difficulty switch
                {
                    AIDifficulty.Hard => GetSmartAIChoice(0.7),
                    AIDifficulty.Medium => GetSmartAIChoice(0.4),
                    _ => Choices[_random.Next(Choices.Length)]
                };
            }

            _player2Choice = aiChoice;
            await ResolveRound();
        }

        private string GetSmartAIChoice(double counterChance)
        {
            if (_lastP1Choice != null && _random.NextDouble() < counterChance)
            {
                return _lastP1Choice switch
                {
                    "✊" => "✋",
                    "✋" => "✌️",
                    "✌️" => "✊",
                    _ => Choices[_random.Next(Choices.Length)]
                };
            }
            return Choices[_random.Next(Choices.Length)];
        }

        private async Task ResolveRound()
        {
            TurnLabel.Text = "";
            DisableButtons();

            LoadingLabel.IsVisible = true;
            await ShowLoadingAnimation();

            Player1EmojiLabel.Text = _player1Choice;
            Player2EmojiLabel.Text = _player2Choice;

            await PlayBattleAnimation();
            await DetermineResultAsync();

            if (_config.BestOf > 1 && !IsMatchOver())
            {
                await Task.Delay(1500);
                NextRound();
                EnableButtons();
            }
            else if (_config.BestOf > 1 && IsMatchOver())
            {
                await ShowMatchWinner();
            }
            else
            {
                string roundResult = _roundsWonP1 > _roundsWonP2 ? "Win"
                    : _roundsWonP1 < _roundsWonP2 ? "Loss" : "Draw";
                await SaveMatchRecord(roundResult);
                await Task.Delay(3000);
                await Navigation.PopAsync();
            }
        }

        private bool IsMatchOver()
        {
            int winsNeeded = (_config.BestOf / 2) + 1;
            return _roundsWonP1 >= winsNeeded || _roundsWonP2 >= winsNeeded;
        }

        private async Task ShowMatchWinner()
        {
            int winsNeeded = (_config.BestOf / 2) + 1;
            string winner = _roundsWonP1 >= winsNeeded ? _userName : (_config.IsVsAI ? "AI" : "Opponent");
            bool playerWon = _roundsWonP1 >= winsNeeded;

            ResultLabel.Text = playerWon ? $"\U0001F3C6 {winner} wins the match!" : $"{winner} wins the match!";
            ResultLabel.TextColor = playerWon ? Color.FromArgb("#FFD700") : Color.FromArgb("#FFB6C1");

            await SaveMatchRecord(playerWon ? "Win" : "Loss");

            await Task.Delay(3000);
            await Navigation.PopAsync();
        }

        private void NextRound()
        {
            _currentRound++;
            _player1Choice = null;
            _player2Choice = null;
            _isPlayer1Turn = true;

            Player1EmojiLabel.Text = "❓";
            Player2EmojiLabel.Text = "❓";
            TurnLabel.Text = $"{_userName}'s Turn";
            ResultLabel.Text = "";
            UpdateRoundLabel();

            if (_config.TimerEnabled)
                StartTimer(isPlayer1: true);
        }

        private async void StartTimer(bool isPlayer1)
        {
            _timerRunning = true;
            TimerLabel.IsVisible = true;

            for (int i = 3; i > 0; i--)
            {
                if (!_timerRunning) break;
                TimerLabel.Text = i.ToString();
                await Task.Delay(1000);
            }

            if (_timerRunning)
            {
                _timerRunning = false;
                TimerLabel.Text = "⏰";
                await Task.Delay(300);

                _totalGamesPlayed++;

                if (isPlayer1)
                {
                    ResultLabel.Text = $"{_userName} ran out of time!";
                    ResultLabel.TextColor = Color.FromArgb("#FFB6C1");
                    _currentStreak = 0;
                    _roundsWonP2++;
                }
                else
                {
                    ResultLabel.Text = "Opponent ran out of time!";
                    ResultLabel.TextColor = Color.FromArgb("#90EE90");
                    _roundsWonP1++;
                    _currentStreak++;
                    _totalWins++;
                    await RecordWin();
                    UpdateStreakDisplay();
                }

                ScoreLabel.Text = $"{_roundsWonP1} - {_roundsWonP2}";

                if (!string.IsNullOrEmpty(_userId))
                    await _firebase.UpdateCurrentStreakAsync(_userId, _currentStreak);

                await UpdateStatsAndCheckAchievements();

                if (_config.BestOf > 1 && IsMatchOver())
                    await ShowMatchWinner();
                else if (_config.BestOf > 1)
                {
                    await Task.Delay(1500);
                    NextRound();
                    EnableButtons();
                }
                else
                {
                    string roundResult = _roundsWonP1 > _roundsWonP2 ? "Win" : "Loss";
                    await SaveMatchRecord(roundResult);
                    await Task.Delay(3000);
                    await Navigation.PopAsync();
                }
            }

            TimerLabel.IsVisible = false;
        }

        private async Task ShowLoadingAnimation()
        {
            LoadingLabel.Text = "Battling";
            for (int i = 0; i < 3; i++)
            {
                LoadingLabel.Text += ".";
                await Task.Delay(400);
            }
            LoadingLabel.IsVisible = false;
        }

        private async Task PlayBattleAnimation()
        {
            bool isDynamiteWin = (_player1Choice == Dynamite && _player2Choice != Dynamite) ||
                                 (_player2Choice == Dynamite && _player1Choice != Dynamite);

            await Task.WhenAll(
                Player1EmojiLabel.TranslateTo(30, 0, 200, Easing.CubicIn),
                Player2EmojiLabel.TranslateTo(-30, 0, 200, Easing.CubicIn)
            );

            ClashEmoji.Text = isDynamiteWin ? "💥" : "⚡";
            ClashEmoji.Opacity = 1;
            ClashEmoji.Scale = 0.5;
            await ClashEmoji.ScaleTo(1.3, 150, Easing.CubicOut);
            await ClashEmoji.ScaleTo(1.0, 100);

            await Task.WhenAll(
                Player1EmojiLabel.TranslateTo(0, 0, 300, Easing.CubicOut),
                Player2EmojiLabel.TranslateTo(0, 0, 300, Easing.CubicOut)
            );

            await Task.Delay(600);
            await ClashEmoji.FadeTo(0, 300);
        }

        private async Task DetermineResultAsync()
        {
            if (string.IsNullOrEmpty(_player1Choice) || string.IsNullOrEmpty(_player2Choice))
                return;

            string result;
            bool p1Wins = false;
            bool dynamiteWin = false;

            _totalGamesPlayed++;

            if (_player1Choice == _player2Choice)
            {
                result = "It's a Draw!";
                ResultLabel.TextColor = Colors.White;
            }
            else if (_player1Choice == Dynamite)
            {
                p1Wins = true;
                dynamiteWin = true;
                result = $"BOOM! {_userName} Wins! \U0001F9E8";
            }
            else if (_player2Choice == Dynamite)
            {
                result = _config.IsVsAI ? "BOOM! AI Wins! \U0001F9E8" : "BOOM! Opponent Wins! \U0001F9E8";
                ResultLabel.TextColor = Color.FromArgb("#FFB6C1");
                _currentStreak = 0;
                _roundsWonP2++;
            }
            else if ((_player1Choice == "\u270A" && _player2Choice == "\u270C\uFE0F") ||
                     (_player1Choice == "\u270B" && _player2Choice == "\u270A") ||
                     (_player1Choice == "\u270C\uFE0F" && _player2Choice == "\u270B"))
            {
                p1Wins = true;
                result = $"{_userName} Wins! \U0001F389";
            }
            else
            {
                result = _config.IsVsAI ? "AI Wins!" : "Opponent Wins!";
                ResultLabel.TextColor = Color.FromArgb("#FFB6C1");
                _currentStreak = 0;
                _roundsWonP2++;
            }

            if (p1Wins)
            {
                ResultLabel.TextColor = Color.FromArgb("#90EE90");
                _roundsWonP1++;
                _currentStreak++;
                _totalWins++;
                if (dynamiteWin) _dynamiteWins++;
                await RecordWin();
                UpdateStreakDisplay();
            }

            ScoreLabel.Text = $"{_roundsWonP1} - {_roundsWonP2}";
            ResultLabel.Text = result;

            if (!string.IsNullOrEmpty(_userId))
                await _firebase.UpdateCurrentStreakAsync(_userId, _currentStreak);

            await UpdateStatsAndCheckAchievements();
        }

        private async Task UpdateStatsAndCheckAchievements()
        {
            if (string.IsNullOrEmpty(_userId)) return;

            await _firebase.UpdateStatAsync(_userId, "totalGamesPlayed", _totalGamesPlayed);
            await _firebase.UpdateStatAsync(_userId, "dynamiteWins", _dynamiteWins);

            var stats = new PlayerStats
            {
                TotalWins = _totalWins,
                BestStreak = _bestStreak,
                CurrentStreak = _currentStreak,
                DynamiteWins = _dynamiteWins,
                TotalGamesPlayed = _totalGamesPlayed
            };

            var newlyUnlocked = _achievementService.CheckAchievements(stats, _unlockedAchievements);

            if (newlyUnlocked.Count > 0)
            {
                _unlockedAchievements.AddRange(newlyUnlocked);
                await _firebase.SaveAchievementsAsync(_userId, _unlockedAchievements);

                foreach (var id in newlyUnlocked)
                {
                    var achievement = Achievement.All.FirstOrDefault(a => a.Id == id);
                    if (achievement != null)
                        await ShowAchievementToast(achievement);
                }
            }
        }

        private async Task ShowAchievementToast(Achievement achievement)
        {
            string message = $"{achievement.Icon} Achievement Unlocked!\n{achievement.Title}: {achievement.Description}";
            if (!string.IsNullOrEmpty(achievement.ThemeReward))
            {
                var theme = GameTheme.All.FirstOrDefault(t => t.Id == achievement.ThemeReward);
                if (theme != null)
                    message += $"\n🎨 New theme unlocked: {theme.Name}!";
            }
            await DisplayAlert("🏆 Achievement!", message, "Awesome!");
        }

        private async Task RecordWin()
        {
            if (!string.IsNullOrEmpty(_userId))
            {
                await _firebase.IncrementWinsAsync(_userId, _userName);
                var totalWins = await _firebase.GetWinsAsync(_userId);
                WinCountLabel.Text = $"\U0001F3C6 Wins: {totalWins}";

                if (_currentStreak > _bestStreak)
                {
                    _bestStreak = _currentStreak;
                    await _firebase.UpdateBestStreakAsync(_userId, _bestStreak);
                    BestStreakLabel.Text = $"\U0001F525 Best: {_bestStreak}";
                    BestStreakLabel.IsVisible = true;
                }
            }
        }

        private async Task SaveMatchRecord(string result)
        {
            if (string.IsNullOrEmpty(_userId)) return;

            var opponent = _config.IsVsAI ? $"AI ({_config.Difficulty})" : "Player";
            var score = $"{_roundsWonP1} - {_roundsWonP2}";
            var matchType = _config.BestOf == 1 ? "Single" : $"Bo{_config.BestOf}";
            var date = DateTime.Now.ToString("MMM dd, yyyy HH:mm");

            await _firebase.SaveMatchRecordAsync(_userId, date, opponent, result, score, matchType, _config.SelectedTheme);
        }

        private void UpdateStreakDisplay()
        {
            if (_currentStreak >= 2)
            {
                StreakLabel.IsVisible = true;
                StreakLabel.Text = $"\U0001F525 {_currentStreak} streak!";
            }
            else
            {
                StreakLabel.IsVisible = false;
            }
        }

        private async Task ResetGameAfterDelay()
        {
            ResetProgressBar.IsVisible = true;
            ResetProgressBar.Progress = 0;

            for (int i = 0; i <= 4; i++)
            {
                ResetProgressBar.Progress = i / 4.0;
                await Task.Delay(500);
            }

            _player1Choice = null;
            _player2Choice = null;
            _isPlayer1Turn = true;

            Player1EmojiLabel.Text = "❓";
            Player2EmojiLabel.Text = "❓";
            TurnLabel.Text = $"{_userName}'s Turn";
            ResultLabel.Text = "";
            ResetProgressBar.IsVisible = false;

            if (_config.TimerEnabled)
                StartTimer(isPlayer1: true);
        }

        private void StartFloatingEmojis()
        {
            AnimateFloat(FloatEmoji1);
            AnimateFloat(FloatEmoji2);
            AnimateFloat(FloatEmoji3);
            AnimateFloat(FloatEmoji4);
            AnimateFloat(FloatEmoji5);
            AnimateFloat(FloatEmoji6);
        }

        private async void AnimateFloat(Label emoji)
        {
            while (_animating)
            {
                var x = _random.NextDouble() * 40 - 20;
                var y = _random.NextDouble() * 40 - 20;
                var duration = (uint)_random.Next(2000, 4000);
                var rotation = _random.NextDouble() * 20 - 10;

                await Task.WhenAll(
                    emoji.TranslateTo(x, y, duration, Easing.SinInOut),
                    emoji.RotateTo(rotation, duration, Easing.SinInOut)
                );
            }
        }

        private void DisableButtons()
        {
            RockButton.IsEnabled = false;
            PaperButton.IsEnabled = false;
            ScissorsButton.IsEnabled = false;
            DynamiteButton.IsEnabled = false;
        }

        private void EnableButtons()
        {
            RockButton.IsEnabled = true;
            PaperButton.IsEnabled = true;
            ScissorsButton.IsEnabled = true;

            bool dynamiteUsed = _isPlayer1Turn ? _dynamiteUsedP1 : _dynamiteUsedP2;
            DynamiteButton.IsEnabled = !dynamiteUsed;
        }
    }
}
