using System;
using Microsoft.Maui.Controls;

namespace JackNPoy
{
    public partial class GoogleLoginPage : ContentPage
    {
        private readonly string _redirectUri;
        private TaskCompletionSource<string?> _taskCompletionSource;

        public GoogleLoginPage(string authUrl, string redirectUri)
        {
            InitializeComponent();
            _redirectUri = redirectUri;
            _taskCompletionSource = new TaskCompletionSource<string?>();

            LoginWebView.Source = new UrlWebViewSource { Url = authUrl };
        }

        public Task<string?> GetAuthCodeAsync() => _taskCompletionSource.Task;

        private async void OnWebViewNavigating(object sender, WebNavigatingEventArgs e)
        {
            LoadingIndicator.IsVisible = false;

            if (e.Url.StartsWith(_redirectUri, StringComparison.OrdinalIgnoreCase))
            {
                e.Cancel = true;

                var uri = new Uri(e.Url);
                var query = uri.Query?.TrimStart('?') ?? "";

                string? code = null;

                foreach (var part in query.Split('&', StringSplitOptions.RemoveEmptyEntries))
                {
                    var kv = part.Split('=', 2);
                    if (kv.Length == 2 && kv[0] == "code")
                    {
                        code = Uri.UnescapeDataString(kv[1]);
                        break;
                    }
                }

                _taskCompletionSource.TrySetResult(code);
                await Navigation.PopModalAsync();
            }
        }

        protected override bool OnBackButtonPressed()
        {
            _taskCompletionSource.TrySetResult(null);
            return base.OnBackButtonPressed();
        }
    }
}
