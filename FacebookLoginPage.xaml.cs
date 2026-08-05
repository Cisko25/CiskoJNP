using System;
using Microsoft.Maui.Controls;

namespace JackNPoy
{
    public partial class FacebookLoginPage : ContentPage
    {
        private readonly string _redirectUri;
        private TaskCompletionSource<string?> _taskCompletionSource;

        public FacebookLoginPage(string authUrl, string redirectUri)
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
                var fragment = uri.Fragment?.TrimStart('#') ?? "";
                var allParams = query + "&" + fragment;

                string? code = null;
                string? accessToken = null;

                foreach (var part in allParams.Split('&', StringSplitOptions.RemoveEmptyEntries))
                {
                    var kv = part.Split('=', 2);
                    if (kv.Length == 2)
                    {
                        if (kv[0] == "code")
                            code = Uri.UnescapeDataString(kv[1]);
                        else if (kv[0] == "access_token")
                            accessToken = Uri.UnescapeDataString(kv[1]);
                    }
                }

                _taskCompletionSource.TrySetResult(code ?? accessToken);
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
