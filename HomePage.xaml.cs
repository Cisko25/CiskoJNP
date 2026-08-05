using System;
using Microsoft.Maui.Controls;
using JackNPoy.Services;

namespace JackNPoy
{
    public partial class HomePage : ContentPage
    {
        private readonly AuthService _authService;
        private readonly Random _random = new();
        private bool _animating;

        public HomePage()
        {
            InitializeComponent();
            _authService = new AuthService();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            var isLoggedIn = await _authService.IsLoggedInAsync();
            if (isLoggedIn)
            {
                var userName = await _authService.GetUserNameAsync();
                var userId = await _authService.GetUserIdAsync();
                var provider = await _authService.GetAuthProviderAsync();
                WelcomeLabel.Text = $"Hey, {userName}!";
                LoginSection.IsVisible = false;
                DividerSection.IsVisible = false;
                LogoutButton.IsVisible = true;

                if (!string.IsNullOrEmpty(userId))
                {
                    AvatarFrame.IsVisible = true;

                    if (provider == "google")
                    {
                        var photoUrl = await _authService.GetUserPhotoUrlAsync();
                        if (!string.IsNullOrEmpty(photoUrl))
                            HomeAvatarImage.Source = photoUrl;
                        else
                            AvatarFrame.IsVisible = false;
                    }
                    else
                    {
                        var token = await _authService.GetAccessTokenAsync();
                        if (!string.IsNullOrEmpty(token))
                            HomeAvatarImage.Source = $"https://graph.facebook.com/{userId}/picture?type=large&width=100&height=100&access_token={token}";
                        else
                            HomeAvatarImage.Source = $"https://graph.facebook.com/{userId}/picture?type=large&width=100&height=100";
                    }
                }
            }
            else
            {
                WelcomeLabel.Text = "Welcome to";
                LoginSection.IsVisible = true;
                DividerSection.IsVisible = true;
                LogoutButton.IsVisible = false;
                AvatarFrame.IsVisible = false;
            }

            StartEmojiWander();
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            _animating = false;
        }

        private void StartEmojiWander()
        {
            if (_animating) return;
            _animating = true;

            AnimateEmoji(EmojiRock, -80, -20);
            AnimateEmoji(EmojiPaper, -10, 10);
            AnimateEmoji(EmojiScissors, 50, -10);
        }

        private async void AnimateEmoji(Label emoji, double startX, double startY)
        {
            emoji.TranslationX = startX;
            emoji.TranslationY = startY;

            while (_animating)
            {
                var targetX = _random.NextDouble() * 120 - 60;
                var targetY = _random.NextDouble() * 60 - 30;
                var duration = (uint)(_random.Next(1500, 3000));
                var rotation = _random.NextDouble() * 30 - 15;

                await Task.WhenAll(
                    emoji.TranslateTo(targetX, targetY, duration, Easing.SinInOut),
                    emoji.RotateTo(rotation, duration, Easing.SinInOut)
                );
            }
        }

        private async void OnFacebookLoginClicked(object sender, EventArgs e)
        {
            try
            {
                FacebookLoginButton.IsEnabled = false;

                var authUrl = _authService.GetFacebookAuthUrl();
                var redirectUri = _authService.GetRedirectUri();

                var loginPage = new FacebookLoginPage(authUrl, redirectUri);
                await Navigation.PushModalAsync(loginPage);

                var code = await loginPage.GetAuthCodeAsync();

                if (!string.IsNullOrEmpty(code))
                {
                    var success = await _authService.HandleFacebookCodeAsync(code);

                    if (success)
                    {
                        var userName = await _authService.GetUserNameAsync();
                        var userId = await _authService.GetUserIdAsync();
                        await Navigation.PushAsync(new GameModeSelectionPage(userName, userId));
                    }
                    else
                    {
                        await DisplayAlert("Error", "Failed to complete login. Please try again.", "OK");
                    }
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"An error occurred: {ex.Message}", "OK");
            }
            finally
            {
                FacebookLoginButton.IsEnabled = true;
            }
        }

        private async void OnGoogleLoginClicked(object sender, EventArgs e)
        {
            try
            {
                GoogleLoginButton.IsEnabled = false;

                var code = await _authService.AuthenticateWithGoogleAsync();

                if (!string.IsNullOrEmpty(code))
                {
                    var result = await _authService.HandleGoogleCodeAsync(code);

                    if (result.success)
                    {
                        var userName = await _authService.GetUserNameAsync();
                        var userId = await _authService.GetUserIdAsync();
                        await Navigation.PushAsync(new GameModeSelectionPage(userName, userId));
                    }
                    else
                    {
                        await DisplayAlert("Error", $"Google login failed: {result.error}", "OK");
                    }
                }
            }
            catch (TaskCanceledException)
            {
                // User cancelled the sign-in
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"An error occurred: {ex.Message}", "OK");
            }
            finally
            {
                GoogleLoginButton.IsEnabled = true;
            }
        }

        private async void OnLogoutClicked(object sender, EventArgs e)
        {
            await _authService.LogoutAsync();
            WelcomeLabel.Text = "Welcome to";
            LoginSection.IsVisible = true;
            DividerSection.IsVisible = true;
            LogoutButton.IsVisible = false;
            AvatarFrame.IsVisible = false;
        }

        private async void OnEnterGameClicked(object sender, EventArgs e)
        {
            var userName = await _authService.GetUserNameAsync();
            var userId = await _authService.GetUserIdAsync();
            await Navigation.PushAsync(new GameModeSelectionPage(userName, userId));
        }

        private async void OnFAQClicked(object sender, EventArgs e)
        {
            string faqContent =
            "HOW TO PLAY\n\n" +
            "1. SIGN IN\n" +
            "   - Continue with Google (recommended) or Facebook to sync wins, streaks, achievements, and themes via Firebase across devices\n" +
            "   - Your name and profile photo appear on the home and game screens\n" +
            "   - Or tap Start Game as Guest (progress won't be saved)\n\n" +
            "2. GAME SETUP\n" +
            "   Choose your mode before each match:\n" +
            "   - vs Player (local 2-player) or vs AI\n" +
            "   - AI difficulty: Easy, Medium, or Hard\n" +
            "   - Match type: Single round, Best of 3, or Best of 5\n" +
            "   - Timer: 3 seconds per pick (optional)\n" +
            "   - Theme: Pick your unlocked color theme!\n\n" +
            "3. RULES\n" +
            "   - Rock (\u270A) crushes Scissors (\u270C\uFE0F)\n" +
            "   - Scissors (\u270C\uFE0F) cuts Paper (\u270B)\n" +
            "   - Paper (\u270B) covers Rock (\u270A)\n" +
            "   - Dynamite (\U0001F9E8) beats ALL \u2014 but you only get 1 per match!\n\n" +
            "4. STREAKS & ACHIEVEMENTS\n" +
            "   - Win consecutive games to build your streak (\U0001F525)\n" +
            "   - Streaks persist across matches \u2014 only a LOSS resets it\n" +
            "   - Draws do NOT break your streak!\n" +
            "   - Unlock 8 achievements by reaching milestones\n" +
            "   - Some achievements unlock new color themes!\n\n" +
            "5. THEMES\n" +
            "   - Default theme is always available\n" +
            "   - Sunset: Win 5 in a row\n" +
            "   - Neon: Win 10 in a row\n" +
            "   - Ocean: Win 50 total games\n" +
            "   - Galaxy: Win 100 total games\n\n" +
            "6. TIPS\n" +
            "   - Use Dynamite wisely \u2014 save it for crucial rounds\n" +
            "   - Hard AI counters your last move 70% of the time\n" +
            "   - Check your achievements from the Game Setup screen\n" +
            "   - Same choices = Draw (no one scores)\n" +
            "   - Log out anytime from the home screen\n\n" +
            "Jack N Poy \u2014 Sino matalo?!";

            await DisplayAlert("How to Play", faqContent, "OK");
        }
    }
}
