# Organization App Starter — .NET MAUI

A .NET MAUI port of the [organization-app-starter-react-native](../organization-app-starter-react-native) companion app. Uses the **AppAmbit SDK** for backend services (CMS, DBaaS, Push Notifications, Analytics).

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download) (or later)
- MAUI workload installed: `dotnet workload install maui`
- **Android**: Android SDK (API 21+), JDK 17+
- **iOS/Mac Catalyst**: Xcode 16+ on macOS

## AppAmbit Configuration

This app relies entirely on [AppAmbit](https://appambit.com) for its backend. You need to set up the following in your AppAmbit dashboard before the app will function.

### 1. Create an App & Get Your Keys

1. Log in to the [AppAmbit Dashboard](https://dashboard.appambit.com)
2. Create a new app (or use an existing one)
3. Copy the **App Key** for each platform (Android / iOS)

### 2. Environment File

Create a `.env` file in the project root (copy from `.env.example`):

```bash
cp .env.example .env
```

Fill in the real keys:

```
APPAMBIT_KEY_ANDROID=your-android-app-key-here
APPAMBIT_KEY_IOS=your-ios-app-key-here
```

> **Important**: The `.env` file is embedded as a `MauiAsset` with `LogicalName="env"` (no leading dot) because Android's AAPT silently drops dotfiles. If missing at runtime, the app crashes with `FileNotFoundException`.

The app key is passed to `.UseAppAmbit("<YOUR-APPKEY>")` in `MauiProgram.cs` — update this with your key or integrate `EnvConfig` loading.

### 3. Set Up DBaaS (Database)

The app uses AppAmbit's SQLite DBaaS for user auth and sessions. The tables are created automatically at runtime via `CREATE TABLE IF NOT EXISTS`, but you need to **enable DBaaS** for your app in the AppAmbit dashboard.

Tables created by the app:

| Table | Columns | Used By |
|-------|---------|---------|
| `users` | `id` (PK auto), `name`, `email` (unique), `password_hash`, `created_at` | `AuthService` — registration & login |
| `sessions` | `token` (PK), `user_id`, `created_at`, `expires_at` | `SessionService` — session management |

### 4. Set Up CMS Collections

The home feed is driven by CMS content. Create these collections in the AppAmbit CMS:

| Collection | Purpose | Key Fields |
|------------|---------|------------|
| `feed_carousel` | Top-level feed sections | `title`, `subtitle`, `card_type` (`featured`/`large`/`small`), `display_order`, `carousel` (array), `is_collection` |
| `content_details` | Content groups with ordered entry lists | `content` (array of entry IDs) |
| `content_detail_items` | Renderable blocks | `type` (`text`/`image`/`video`/`button`), `lookup_key`, plus type-specific fields |

**Feed structure**: Each `feed_carousel` entry has a `carousel` array of items. Each item can reference `content_detail_items` via inline content, relation IDs, a `content_details` group, or a `lookup_key` fallback.

**Card types**:
- `featured` — large hero-style cards, merged across all featured sections
- `large` — prominent cards with image and text
- `small` — compact cards in a horizontal scroll

### 5. Set Up Push Notifications

#### Android (Firebase/FCM)

1. Create a Firebase project at [console.firebase.google.com](https://console.firebase.google.com)
2. Add an Android app with package name `com.companyname.organizationappstartermaui`
3. Download `google-services.json` and place it in `Platforms/Android/`
4. In AppAmbit Dashboard → Push Notifications, add your **FCM Server Key** (or Service Account JSON for FCM v1)

#### iOS (APNs)

1. In Apple Developer Portal, enable **Push Notifications** for your App ID
2. Generate an APNs Auth Key (`.p8`) or certificate
3. In AppAmbit Dashboard → Push Notifications, upload the APNs key/certificate
4. The iOS bundle ID is `com.AppAmbit.TestAppSwift` (overridden in the csproj for iOS)
5. iOS requires `Entitlements.plist` with `aps-environment` and App Group `group.com.AppAmbit.TestAppSwift`

> **Note**: The Notification Service Extension (`NotificationServiceExtension/`) intercepts pushes when the app is killed, storing them in the App Group's `NSUserDefaults` (max 50). On app launch/resume, the queue is drained into the local notification store.

### 6. Analytics (Optional)

Analytics events are tracked automatically via `AppAmbit.Analytics.TrackEvent`. No additional setup required — events appear in the AppAmbit dashboard once the app key is configured. Tracked events:

- `User Logged In` / `User Registered` / `User Logged Out`
- `Notification Opened`
- `Account Deleted`
- `Category Selected` / `Resource Opened` / `Content Opened` / `Video Played`

## Build & Run

```bash
# Mac Catalyst (fastest local iteration)
dotnet run -f net10.0-maccatalyst

# Android
dotnet build -f net10.0-android

# iOS (requires Mac + Xcode)
dotnet build -f net10.0-ios

# All targets
dotnet build
```

There are no automated tests. Validation is done by running on device/simulator.

## Project Structure

```
├── Services/               # AppAmbit SDK wrappers (Auth, Session, CMS, Push, Analytics)
│   └── Helpers/            # AuthValidation, ContentBlockParser, ImageUriResolver
├── ViewModels/             # MVVM ViewModels (CommunityToolkit.Mvvm source generators)
│   └── Auth/               # Login, Register, AuthGate
├── Views/                  # XAML pages
│   ├── Auth/               # AuthGatePage (login/register)
│   ├── Controls/           # Reusable controls (Cards, Auth inputs, HorizontalCarousel)
│   └── Selectors/          # HomeSectionTemplateSelector (card type → template)
├── Models/                 # AuthUser, FeedModel, StoredNotification
├── Converters/             # XAML value converters
├── Theme/                  # Typography and Spacing constants
├── Platforms/              # Platform-specific code (Android, iOS, MacCatalyst, Windows)
└── Resources/              # Icons, fonts, images, styles
```

## Key Architecture Decisions

- **Custom 6-tab navigation** in `MainPage` instead of Shell `TabBar` (avoids the 5-tab "More" overflow)
- **AppSession singleton** fires `Changed` events on auth state transitions for reactive UI updates
- **Session restore on launch** with background remote validation and auto-logout on invalidation
- **NotificationStore** uses local JSON file (not DBaaS) with `SemaphoreSlim` thread safety and dedup via payload signatures
- **XAML source generation** enabled (`MauiXamlInflator=SourceGen`) for faster builds
