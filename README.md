<p align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="https://assets.appambit.com/logo-dark.svg">
    <source media="(prefers-color-scheme: light)" srcset="https://assets.appambit.com/logo-light.svg">
    <img src="https://assets.appambit.com/logo-light.svg" alt="AppAmbit" width="280">
  </picture>
</p>

<h1 align="center">Organization App Starter - .NET MAUI</h1>

<p align="center">
  A production-ready .NET MAUI app powered by <a href="https://appambit.com">AppAmbit</a>.<br>
  Clone it, point it at your own AppAmbit organization, import a content set, and you have a working
  app: home feed, article screens, push notifications, analytics, auth and theming already wired.
</p>

<p align="center">
  <a href="https://dotnet.microsoft.com/apps/maui"><img alt=".NET MAUI" src="https://img.shields.io/badge/.NET_MAUI-10-512BD4?logo=dotnet&logoColor=white&labelColor=1a1a1a"></a>
  <a href="https://learn.microsoft.com/dotnet/csharp/"><img alt="C#" src="https://img.shields.io/badge/C%23-13-239120?logo=csharp&logoColor=white&labelColor=1a1a1a"></a>
  <a href="samples/"><img alt="CMS-driven" src="https://img.shields.io/badge/content-CMS--driven-F59220?labelColor=1a1a1a"></a>
  <a href="https://docs.appambit.com"><img alt="AppAmbit Docs" src="https://img.shields.io/badge/AppAmbit-docs-26A7DF?labelColor=1a1a1a"></a>
  <a href="https://discord.com/invite/nJyetYue2s"><img alt="Discord" src="https://img.shields.io/badge/Discord-join-5865F2?logo=discord&logoColor=white&labelColor=1a1a1a"></a>
</p>

---

## What this is

**The app has no hardcoded screens.** Every card, section and article page comes from the CMS.

- One codebase can runs as a
  - Blog
  - Cinema billboard
  - Nonprofit app
  - Training app.
  - Starter app.
- Changing content needs no rebuild and no developer.
- Five ready-made content sets are in [`samples/`](samples/) — import one and the app fills up.

<table>
  <tr>
    <td width="50%"><img alt="Home feed" src="samples/screenshots/fitness/feed%20-%203.png"></td>
    <td width="50%"><img alt="Detail screen" src="samples/screenshots/fitness/feed%20-%204.png"></td>
  </tr>
  <tr>
    <td align="center"><em>Home feed — hero carousel</em></td>
    <td align="center"><em>Detail screen — image, rich text, CTA button</em></td>
  </tr>
</table>

Same build, different dataset. More captures in [`samples/screenshots/`](samples/screenshots/).

> This is a .NET MAUI port of the
> [React Native starter](https://github.com/AppAmbit/organization-app-starter-react-native), built on
> the same CMS content model. Nearly every service, ViewModel, view and helper carries an XML-doc
> comment of the form `/// <summary>Ports \`src/...\`.</summary>` pointing at the exact RN source file
> it came from — check that file when a data-shape or parsing quirk looks odd here.

---

## Quick start

Five steps, about 20 minutes.

**Before you start**, have the environment set up:

- [.NET 10 SDK](https://dotnet.microsoft.com/download) (or later)
- MAUI workload: `dotnet workload install maui`
- **Android**: Android SDK (API 21+), JDK 17+
- **iOS/Mac Catalyst**: the Xcode version required by your installed .NET iOS workload (27.x for the current .NET 10 one)

### 1. Install

```sh
git clone https://github.com/AppAmbit/organization-app-starter-maui.git
```

```sh
cd organization-app-starter-maui
dotnet restore
```

### 2. Set your app keys

1. Create an app in the [AppAmbit dashboard](https://appambit.com) — **one per platform**.
2. Copy the env template:

   ```sh
   cp .env.example .env
   ```

3. Paste your keys:

   ```
   APPAMBIT_KEY_ANDROID=<your android app key>
   APPAMBIT_KEY_IOS=<your ios app key>
   ```

The keys are loaded by [`EnvConfig`](Services/Helpers/EnvConfig.cs) and passed to `.UseAppAmbit(...)`
in [`MauiProgram.cs`](MauiProgram.cs). `.env` is embedded as an `EmbeddedResource` with logical name
`.env` at build time — nothing to edit in code, but without this file the SDK has no app key, so
login and content will not work. Rebuild after changing it.

### 3. Enable Database

Unlike the reference apps, this port gates the feed behind register/login, backed by AppAmbit's
SQLite Database — **enable DBaaS for your app** in the AppAmbit dashboard or the auth gate has nothing
to write to. The table itself needs no manual setup —
[`AuthService`](Services/AuthService.cs) creates it at runtime on first use:

```sql
CREATE TABLE IF NOT EXISTS users (
  id INTEGER PRIMARY KEY AUTOINCREMENT,
  name TEXT NOT NULL,
  email TEXT NOT NULL UNIQUE,
  password_hash TEXT NOT NULL,
  created_at TEXT NOT NULL,
  token TEXT,
  expires_at TEXT
);
```

There is no separate sessions table — the hashed session token and its expiry live on the user row
(`users.token` / `users.expires_at`), 30 days by default, managed by
[`SessionService`](Services/SessionService.cs).

> Run the statement above by hand only if you want the table to exist before the first register.

### 4. Import content

Without content the feed is empty. [`samples/`](samples/) has everything you need:

```
samples/schema/content-types.json    ← the 4 content types, import once
samples/datasets/movies.json         ← or blog · nonprofit · fitness · starter-demo
```

Two ways to load it:

| | What it is | Time |
| --- | --- | --- |
| ⚡ **[Automated](samples/AUTOMATED-SETUP.md)** | Connect the AppAmbit MCP server and paste one prompt. It creates the content types, every entry with its relations resolved, **and** your `.env` — steps 2 and 4 in one go. (It can't flip the DBaaS toggle for you — that's still step 3, by hand.) | ~5 min |
| ✋ **[Manual](samples/README.md#manual-import)** | Import through the dashboard yourself, step by step. | ~20 min |

> **Images are left empty on purpose.** Each dataset tells you the exact ratio and size every card
> slot wants — see [samples/README.md → Images](samples/README.md#images).

### 5. Run

Mac Catalyst — fastest local iteration:

```sh
dotnet run -f net10.0-maccatalyst
```

Android (emulator or connected device):

```sh
dotnet build -t:Run -f net10.0-android
```

iOS simulator (requires macOS + Xcode):

```sh
dotnet build -t:Run -f net10.0-ios
```

The app opens on the auth gate first — **register an account** (there is no guest mode; see
[Session / auth flow](#session--auth-flow) below). Once logged in it lands on the home feed with your
imported content.

---

## How content drives the UI

Four CMS content types, one relation chain:

```
feed_carousel ──carousel──> carousel_items ──content_detail──┐
      │                                                      ├──> content_details ──> content_detail_items
      └──────────────────────content─────────────────────────┘
```

- **`feed_carousel`** — the home feed sections, parsed by
  [`CmsService.GetFeedSectionsAsync`](Services/CmsService.cs). `card_type` (`featured` / `large` /
  `small`) plus `is_collection` decide whether a section renders as the hero carousel, a horizontal
  carousel, or a single full-width banner — via
  [`HomeSectionTemplateSelector`](Views/Selectors/HomeSectionTemplateSelector.cs). `display_order`
  sorts them.
- **`carousel_items`** — the cards inside a section, parsed into
  [`CollectionItemModel`](Models/FeedModel.cs).
- **`content_details`** — an ordered list of blocks for one detail screen.
- **`content_detail_items`** — the blocks themselves: `text` (rich HTML), `image`, `video`, `button`,
  rendered by [`ContentBlockView`](Views/Controls/Common/ContentBlockView.xaml).

Full renderer tables and the authoring rules are in [**samples/README.md**](samples/README.md#how-the-data-drives-the-ui).

---

## What's included

| | |
| --- | --- |
| **CMS-driven feed** | [`HomePage`](Views/HomePage.xaml) + [`HomeViewModel`](ViewModels/HomeViewModel.cs) turn `feed_carousel` into featured / large / small sections |
| **Article screens** | [`ItemDetailPage`](Views/ItemDetailPage.xaml) + [`ItemDetailViewModel`](ViewModels/ItemDetailViewModel.cs) resolve ordered blocks — rich text, images, video, CTA buttons |
| **Session / auth** | Register/login gate backed by AppAmbit DBaaS, with local session restore + background remote validation — see [`AppSession`](Services/AppSession.cs) / [`SessionService`](Services/SessionService.cs) |
| **Push notifications** | Foreground/opened/background handling, plus an iOS Notification Service Extension + App Group so notifications that arrive while the app is killed are still captured — see [`PushNotificationService`](Services/PushNotificationService.cs) |
| **Analytics** | AppAmbit SDK analytics on content opens, notification opens, auth events ([`AnalyticsService`](Services/AnalyticsService.cs)) |
| **Theming** | [`Resources/Styles/`](Resources/Styles/) (`Colors.xaml`, `Styles.xaml`) plus [`Theme/`](Theme/) for typography and spacing constants |
| **Navigation** | Custom 6-tab bar — Home, Categories, Resources, Notifications (unread badge), About, Profile — built in [`MainPage`](Views/MainPage.xaml.cs) instead of Shell's `TabBar` (avoids the 5-tab "More" overflow) |

> **Note:** the `Categories` and `Resources` tabs are intentionally light placeholders. The tabs are
> wired up — the screens are yours to build.

---

## Make it yours

### Required to ship as your own app

- **App keys** — `.env` ([step 2](#2-set-your-app-keys)).
- **App name** — a single place: [`organization-app-starter-maui.csproj`](organization-app-starter-maui.csproj)
  → `<ApplicationTitle>` (MAUI applies it to Android's label, iOS's `CFBundleDisplayName`, etc. at
  build time).
- **Bundle id / package** — currently `com.companyname.organizationappstartermaui` (default) /
  `com.AppAmbit.TestAppSwift` (iOS override):
  - `organization-app-starter-maui.csproj` → `<ApplicationId>` (top-level default, plus the
    iOS-specific `<PropertyGroup>` override further down)
  - `NotificationServiceExtension/NotificationServiceExtension.csproj` → `<ApplicationId>`
    (`com.AppAmbit.TestAppSwift.NotificationServiceExtension` — must stay `<main id>.NotificationServiceExtension`)
- **Icons & splash** — `<MauiIcon>` / `<MauiSplashScreen>` in the `.csproj`, pointing at
  [`Resources/AppIcon/`](Resources/AppIcon/) and [`Resources/Splash/`](Resources/Splash/).
- **Push credentials** — your own Firebase file and iOS certificates. See
  [Push notifications setup](#push-notifications-setup).
- **App Group id** — iOS only, and only if you keep killed-app notification capture. The id
  `group.com.AppAmbit.TestAppSwift` appears in **four** places and all four must match:
  - `Platforms/iOS/Entitlements.plist`
  - `Platforms/iOS/PushNotificationService.iOS.cs`
  - `NotificationServiceExtension/Entitlements.plist`
  - `NotificationServiceExtension/NotificationService.cs`

### Optional

- **Org name, contact and links** — [`AboutViewModel.cs`](ViewModels/AboutViewModel.cs)
- **Brand colors and type** — [`Resources/Styles/Colors.xaml`](Resources/Styles/Colors.xaml),
  [`Resources/Styles/Styles.xaml`](Resources/Styles/Styles.xaml), [`Theme/`](Theme/)
- **Tabs and screens** — [`Views/`](Views/), [`ViewModels/`](ViewModels/)

---

## Push notifications setup

The app runs fine without this. Do it when you want to actually deliver notifications.

> See full documentation about Push Notifications in [docs](https://docs.appambit.com/push-notifications/)

### Android

Firebase is the delivery channel, so Android needs a `google-services.json` from **your** Firebase
project.

Steps:

1. Open the [Firebase console](https://console.firebase.google.com/) → your project → **Project
   settings** → **Your apps** → add an Android app.
2. Use the same package name as `<ApplicationId>` in
   [`organization-app-starter-maui.csproj`](organization-app-starter-maui.csproj) —
   `com.companyname.organizationappstartermaui` unless you changed it. **A mismatch here is the usual
   reason push silently never arrives.**
3. Download `google-services.json` and drop it in `Platforms/Android/` — the `.csproj` wires it up
   via `<GoogleServicesJson Include="Platforms\Android\google-services.json" />`. The file is
   required: the Android build fails without it.
4. Rebuild with `dotnet build -f net10.0-android`. The build task reads the file at build time, so a
   hot reload is not enough.
5. In AppAmbit Dashboard → Push Notifications, add your **FCM Server Key** (or Service Account JSON
   for FCM v1).

### iOS

1. In Apple Developer Portal, enable **Push Notifications** for your App ID.
2. Generate an APNs Auth Key (`.p8`) or certificate and upload it in the AppAmbit dashboard.
3. `Platforms/iOS/Entitlements.plist` already declares `aps-environment` and the App Group — if you
   keep the killed-app capture feature, align the App Group id in all four files listed in
   [Make it yours](#make-it-yours).

### iOS signing

Those entitlements — `aps-environment` and the App Group — can only be signed with a real Apple
Developer certificate and a matching provisioning profile. Applied to a **simulator** build they
would fail with `No valid iOS code signing keys found in keychain` on any machine without one, so
both `.csproj` files drop them for simulator builds via a `_DropEntitlementsForSimulator` target
keyed on the SDK's own `_SdkIsSimulator`:

```sh
# Simulator — builds unsigned, no Apple Developer account needed
dotnet build organization-app-starter-maui.csproj -f net10.0-ios -r iossimulator-arm64
```

Remote push doesn't work on the simulator anyway, so nothing is lost locally. **Device** builds keep
the entitlements and do require a certificate — that error on `-r ios-arm64` is expected and
correct.

> Build the `.csproj`, not the `.slnx`. A `RuntimeIdentifier` can't be applied at solution level —
> MSBuild rejects it with `NETSDK1134`.

> **Note:** the Notification Service Extension (`NotificationServiceExtension/`) intercepts pushes
> when the app is killed, storing them in the App Group's `NSUserDefaults` (max 50). On app
> launch/resume, [`PushNotificationService.DrainPendingNotificationsAsync`](Services/PushNotificationService.cs)
> drains that queue into the local notification store.

---

## Project structure

```
├── samples/                 Importable CMS schema + 5 content sets + screenshots (see samples/README.md)
├── Services/                AppAmbit SDK wrappers (Auth, Session, CMS, Push, Analytics)
│   └── Helpers/             AuthValidation, ContentBlockParser, ImageUriResolver, EnvConfig
├── ViewModels/               MVVM ViewModels (CommunityToolkit.Mvvm source generators)
│   └── Auth/                 Login, Register, AuthGate
├── Views/                   XAML pages
│   ├── Auth/                 AuthGatePage (login/register)
│   ├── Controls/              Reusable controls (Cards, Auth inputs, HorizontalCarousel)
│   └── Selectors/              HomeSectionTemplateSelector (card type → template)
├── Models/                  AuthUser, FeedModel, StoredNotification
├── Converters/              XAML value converters
├── Theme/                   Typography and Spacing constants
├── Platforms/               Platform-specific code (Android, iOS, MacCatalyst, Windows)
├── Resources/               Icons, fonts, images, styles
├── NotificationServiceExtension/   iOS app-extension project (killed-app push capture)
└── Tests/                   xUnit tests, linked against source files with no MAUI dependency
```

---

## Commands

| Command | Does |
| --- | --- |
| `dotnet workload install maui` | Install the MAUI workload (one-time) |
| `dotnet restore` | Install/restore dependencies |
| `dotnet run -f net10.0-maccatalyst` | Build and run on Mac Catalyst (fastest local iteration) |
| `dotnet build -f net10.0-android` | Build for Android |
| `dotnet build -f net10.0-ios` | Build for iOS (requires Mac + Xcode) |
| `dotnet build` | Build all targets |
| `dotnet test` | Run unit tests (`Tests/organization-app-starter-maui.Tests.csproj`, xUnit) |

There is no automated UI testing — app-level validation is done by running on device/simulator.

---

## Session / auth flow

Unlike the reference apps, this port gates the feed behind a lightweight auth flow backed by
AppAmbit's DBaaS:

- **[`AppSession`](Services/AppSession.cs)** (singleton) holds the current user in memory and fires a
  `Changed` event on any state transition.
- **[`SessionService`](Services/SessionService.cs)** creates/hashes session tokens and
  validates/rejuvenates them against DBaaS (`users.token` / `users.expires_at`).
- On launch, the local session restores optimistically, then a background remote validation confirms
  it; on resume, the session is re-validated and any pending push notifications are drained.
- **[`AppShell`](AppShell.xaml.cs)** only navigates to the main feed once the user is authenticated —
  there is currently no guest/skip-login path.

---

## Troubleshooting

| Symptom | Fix |
| --- | --- |
| **Login and feed never work** | `.env` is missing or was changed without rebuilding — copy `.env.example` and fill in your app keys. |
| **Feed is empty** | Content was not imported, or entries are `draft` — only `published` reaches the SDK. See [samples/README.md](samples/README.md). |
| **A section shows only one card** | `feed_carousel.carousel` is still a single relation. Switch it to a **many** relation in the dashboard. |
| **Cards render without images** | Expected on a fresh import. Upload art and set `image` / `banner_image` — [Images](samples/README.md#images). |
| **Push never arrives on Android** | The Firebase `package_name` does not match your `<ApplicationId>`. |
| **iOS build fails with "No valid iOS code signing keys found"** | On a **device** build this is real — device builds need an Apple Developer certificate. For local work use the simulator: `dotnet build organization-app-starter-maui.csproj -f net10.0-ios -r iossimulator-arm64` (`iossimulator-x64` on Intel), which builds unsigned. See [iOS signing](#ios-signing). |
| **Can't get past the auth gate** | There is no guest mode — register an account first; see [Session / auth flow](#session--auth-flow). |

---

## Learn more

- [**samples/README.md**](samples/README.md) — the data model, the datasets and the image slots
- [**samples/AUTOMATED-SETUP.md**](samples/AUTOMATED-SETUP.md) — configure the backend with one prompt
- [AppAmbit documentation](https://docs.appambit.com) — platform, CMS, SDKs
- [AppAmbit on GitHub](https://github.com/AppAmbit) — SDKs and open source projects
- [AppAmbit Discord](https://discord.com/invite/nJyetYue2s) — community and support
- [.NET MAUI docs](https://learn.microsoft.com/dotnet/maui/)
