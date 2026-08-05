# CiskoJackNPoy

A pinoy rendition of Rock Paper Scissors — a cross-platform mobile game built with .NET MAUI featuring Google and Facebook Sign-In with Firebase Authentication and Realtime Database.

## Tech Stack

### Framework & Language
- **.NET 9** — Runtime and SDK
- **.NET MAUI (Multi-platform App UI)** — Cross-platform UI framework
- **C#** — Primary programming language
- **XAML** — UI markup language for page layouts and styling

### NuGet Packages
- `Microsoft.Maui.Controls` — Core MAUI UI controls
- `Microsoft.Maui.Controls.Compatibility` — Backward compatibility layer
- `Microsoft.Extensions.Logging.Debug` — Debug logging

### Target Platforms
- Android (API 21+)
- iOS (11.0+)
- macOS Catalyst (13.1+)
- Windows (10.0.17763.0+)

## Third-Party Services & APIs

### Authentication
- **Firebase Authentication** — Backend identity management via REST API
  - Google Sign-In (OAuth 2.0) — Primary authentication method
  - Facebook Login (OAuth 2.0) — Alternative authentication method
  - Firebase Identity Toolkit API (`identitytoolkit.googleapis.com`) — Token exchange and user management
  - Firebase Project ID: `cisjnp`

- **Google OAuth 2.0** — User authentication via authorization code flow
  - Google OAuth API (`accounts.google.com`) — Authorization and token exchange
  - Google UserInfo API (`googleapis.com/oauth2/v2/userinfo`) — Name and profile photo
  - MAUI `WebAuthenticator` (Chrome Custom Tabs on Android) — System browser OAuth (Google blocks embedded WebViews)
  - Redirect URI: `https://cisjnp.netlify.app/google-callback.html`
  - App deep-link callback: `com.cisko.jacknpoy://authorize`
  - Google Cloud Console ([console.cloud.google.com](https://console.cloud.google.com)) — OAuth client configuration

- **Facebook Login (OAuth 2.0)** — Alternative user authentication
  - Facebook Graph API (`graph.facebook.com`) — User profile data retrieval
  - Meta for Developers ([developers.facebook.com](https://developers.facebook.com)) — App registration and configuration
  - App ID: `2454335718407966`
  - App Type: Consumer

### Database
- **Firebase Realtime Database** — Cloud-hosted NoSQL database for persistent user data
  - REST API (no SDK) — Direct HTTP calls to Firebase
  - Database URL: `https://cisjnp-default-rtdb.asia-southeast1.firebasedatabase.app`
  - Google Firebase Console ([console.firebase.google.com](https://console.firebase.google.com))
  - Stores per user: wins, bestStreak, currentStreak, achievements, stats (dynamiteWins, totalGamesPlayed), selectedTheme, matchHistory

### Hosting
- **Netlify** ([cisjnp.netlify.app](https://cisjnp.netlify.app/)) — Static hosting for docs and OAuth callback
  - Site: `https://cisjnp.netlify.app/`
  - Privacy Policy: `https://cisjnp.netlify.app/privacy-policy.html`
  - Data Deletion: `https://cisjnp.netlify.app/data-deletion.html`
  - Google OAuth callback: `https://cisjnp.netlify.app/google-callback.html`

## Development Tools

- **Visual Studio 2022** — IDE for .NET MAUI development
- **Cursor** — AI-assisted code editor
- **Android Emulator / Physical Device** — Testing and debugging

## Project Structure

```
CiskoJackNPoy/
├── App.xaml / App.xaml.cs              — App entry point and lifecycle
├── AppShell.xaml / AppShell.xaml.cs    — Navigation shell
├── MauiProgram.cs                     — MAUI app builder and DI configuration
├── HomePage.xaml / .cs                — Login page (Google / Facebook / Guest) + How to Play
├── GameModeSelectionPage.xaml / .cs   — Mode picker (opponent, match type, timer)
├── MainPage.xaml / .cs                — Game page with battle animations and all gameplay logic
├── FacebookLoginPage.xaml / .cs       — WebView-based Facebook OAuth flow
├── Models/
│   ├── GameConfig.cs                  — Game configuration (AI, best-of-N, timer, theme)
│   ├── Achievement.cs                 — Achievement definitions and PlayerStats model
│   ├── MatchRecord.cs                 — Match history record model
│   └── GameTheme.cs                   — Theme definitions (gradient colors, button colors)
├── AchievementsPage.xaml / .cs        — Achievements list view (locked/unlocked)
├── MatchHistoryPage.xaml / .cs        — Match history list view
├── Services/
│   ├── AuthService.cs                 — Google/Facebook OAuth + Firebase Auth + SecureStorage
│   ├── AchievementService.cs          — Achievement condition checking and theme unlocking
│   └── FirebaseService.cs             — Firebase REST API for wins, stats, achievements, themes
├── Platforms/
│   ├── Android/
│   │   ├── MainActivity.cs            — Android entry + OAuth resume handling
│   │   ├── MainApplication.cs         — Android application class
│   │   ├── AndroidManifest.xml        — Permissions and app config
│   │   └── WebAuthenticationCallbackActivity.cs — Deep-link handler for Google OAuth
│   ├── iOS/
│   ├── MacCatalyst/
│   ├── Windows/
│   └── Tizen/
├── Resources/
│   ├── Styles/                        — Global styles and color definitions
│   ├── Fonts/                         — OpenSans font files
│   ├── AppIcon/                       — App icon SVG assets
│   └── Splash/                        — Splash screen assets
├── docs/
│   ├── index.html                     — Landing page for hosted docs
│   ├── privacy-policy.html            — Privacy Policy (required by app stores)
│   ├── data-deletion.html             — Data Deletion instructions (required by app stores)
│   └── google-callback.html           — Google OAuth redirect → app deep link
└── store-listing/
    └── store-listing-text.txt         — Google Play store description copy
```

## Authentication Flow

### Google Sign-In
1. User taps **Continue with Google**
2. App opens Google OAuth via MAUI `WebAuthenticator` (Chrome Custom Tabs)
3. Google redirects to `https://cisjnp.netlify.app/google-callback.html` with an authorization code
4. Callback page deep-links back into the app (`com.cisko.jacknpoy://authorize?code=...`)
5. App exchanges the code for tokens, signs in to Firebase Auth, and loads the Google profile (name + photo)
6. Progress is saved under the Firebase UID

### Facebook Login
1. User taps **Continue with Facebook**
2. App opens Facebook OAuth in a WebView
3. Authorization code is exchanged; user is signed into Firebase Auth
4. Profile name/photo come from Facebook Graph API; progress is saved under the Firebase UID

### Guest
- Tap **Start Game** without signing in
- You can play immediately, but wins, streaks, and achievements are not synced to Firebase

## How to Play

1. **Sign In** — Prefer **Continue with Google** (or Facebook) to save wins, streaks, achievements, and themes across devices. Or tap **Start Game** to play as Guest.

2. **Game Setup** — Before each match, choose:
   - **Opponent**: vs Player (local 2P) or vs AI (Easy / Medium / Hard)
   - **Match Type**: Single round, Best of 3, or Best of 5
   - **Timer**: Toggle a 3-second countdown per pick
   - **Theme**: Select any unlocked color theme

3. **Rules**:
   | Move | Beats |
   |------|-------|
   | Rock (✊) | Scissors (✌️) |
   | Scissors (✌️) | Paper (✋) |
   | Paper (✋) | Rock (✊) |
   | Dynamite (🧨) | Rock, Paper, AND Scissors — but limited to 1 use per match! |

4. **Streaks** — Win consecutive games to build your streak (🔥). Your streak persists between matches; losing resets it to zero. Draws do not break your streak.

5. **Achievements** — Unlock 8 badges by hitting milestones. Some achievements also unlock new themes:
   | Achievement | Condition | Reward |
   |-------------|-----------|--------|
   | First Blood | Win 1 game | — |
   | On Fire | 5 wins in a row | Sunset theme |
   | Unstoppable | 10 wins in a row | Neon theme |
   | Getting Good | 10 total wins | — |
   | Veteran | 50 total wins | Ocean theme |
   | Legend | 100 total wins | Galaxy theme |
   | Boom Master | 5 Dynamite wins | — |
   | Dedicated | Play 100 rounds | — |

6. **Themes** — 5 color themes that change the game background and button colors:
   - **Default** (always available) — purple/blue/pink
   - **Sunset** (streak_5) — orange/red/yellow
   - **Neon** (streak_10) — dark purple/cyan/green
   - **Ocean** (wins_50) — deep blue/teal/aqua
   - **Galaxy** (wins_100) — dark navy/purple/silver

## Features

### Authentication & Social
- Google Sign-In via WebAuthenticator + Firebase Authentication
- Facebook Login via WebView + Firebase Authentication
- Persistent cloud data tied to Firebase UID (wins, streaks, achievements, themes, match history)
- Player avatar from Google or Facebook profile photo (home + game screens)
- Personalized greeting (`Hey, {name}!`) when signed in
- Logout support with guest mode fallback

### Gameplay Modes
- **vs Player** — local 2-player on the same device
- **vs AI** — single player with 3 difficulty levels (Easy, Medium, Hard)
- **Best-of-N** — single round, Best of 3, or Best of 5 match types
- **Timed Mode** — 3-second countdown per pick; forfeit on timeout

### Power-ups & Progression
- **Dynamite (🧨)** — beats Rock/Paper/Scissors, limited to 1 use per match
- **Win Streaks** — consecutive win counter persisted across sessions (🔥)
- **Best Streak** — all-time best streak saved per account
- **Achievements** — 8 unlockable badges with milestone conditions
- **Unlockable Themes** — 5 color themes earned by reaching achievement milestones
- **Theme Selection** — picker on game mode screen; persisted to Firebase
- **Match History** — full record of past matches viewable in-app

### UI & Animations
- Game mode selection screen with theme picker and achievements button
- Playful floating emojis on login and game pages
- Battle clash animation (⚡ / 💥 for dynamite)
- Countdown timer with visual urgency
- Achievement unlock popup notifications
- Match winner celebration overlay
- Cross-platform (Android, iOS, Windows, macOS)

## Building & Deploying (Android)

```bash
# Debug install to a connected device (recommended for testing)
dotnet build -f net9.0-android36.0 -c Debug -t:Install -p:EmbedAssembliesIntoApk=true

# Note: plain `adb install` of a Debug APK can crash on launch if Fast Deployment
# assemblies were not embedded. Prefer `-t:Install` with EmbedAssembliesIntoApk=true.
```

## Security Notes

- Google Client Secret and Facebook App Secret are embedded in client code (acceptable for development; should be moved to a backend service for production)
- OAuth tokens and Firebase ID tokens are stored in device SecureStorage
- Firebase Authentication is used for identity management
- Firebase Realtime Database is in test mode (add security rules before production)
