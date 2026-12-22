# BSEtunes Client

BSEtunes is a private music streaming system — our own "neighborhood Spotify."

This repository contains its client applications and shared client-side services.

Connect to a configured BSEtunes server to browse your music collection and
play individual tracks, albums, playlists, or a randomized selection.

This repository contains the modern BSEtunes client applications and shared client-side infrastructure for the BSE system (our private "neighborhood Spotify").

You can play single tracks, full albums, playlists, and randomized music from your configured BSEtunes server.

![BSEtunes on Android](docs/images/bsetunes_android_animation.gif/)

## Features

- Browse and play albums, tracks, and playlists.
- Search the music library.
- Create and manage playlists.
- Play a randomized selection of tracks.
- Filter albums by genre.
- Use English or German localization.

The WinUI client also supports genre selection for random playback. The MAUI
client currently selects random tracks from the entire library.

## Client applications

### .NET MAUI client

The cross-platform client runs on Android and iOS.

![BSEtunes Android Homescreen](/docs/images/android-tabled-home-screen-800.jpg)

![BSEtunes iOS Homescreen](/docs/images/ios-responsivity.gif)

### WinUI client

The native Windows desktop client is built with WinUI 3 and the Windows App
SDK. It includes album and track search, playlist management, playback
controls, and genre-filtered random playback.

![BSEtunes Windows Client](/docs/images/BSEtunes.WinUI-Client.gif)

## Access and authentication

A configured BSEtunes server and a user account are required. Anonymous access
and in-app registration are not available. Accounts are created by the server
operator.

## Solution structure

| Project | Purpose |
|---|---|
| `BSE.Tunes.Maui.Client` | Cross-platform MAUI application and platform-specific integration |
| `BSE.Tunes.WinUI.Client` | Native Windows desktop application |
| `BSE.Tunes.Shared.Services` | Shared services, models, media abstractions, and authentication and data-access logic |
| `BSE.Tunes.MediaExtensions` | MAUI media support based on MediaElement |

The applications also reference projects from the **BSE.Maui** and
**BSEtunes** repositories. Both clients use shared services and contracts,
while platform-specific UI, settings, and media implementations remain in
their respective application projects.

## Requirements

- Visual Studio 2026 or a compatible development environment.
- The .NET SDK specified in `global.json`.
- The .NET MAUI workload for the MAUI client.
- Windows App SDK and WinUI tooling for the Windows client.
- The referenced **BSE.Maui** and **BSEtunes** repositories at the paths
  expected by the project references.
- A reachable BSEtunes server and an account provisioned by its operator.

The application projects target .NET 10. The shared services project also
targets .NET 8 and .NET 9.

## Build and run

1. Place the BSE.Maui and BSEtunes repositories where the project references
   expect them, or update those references for your local setup.
2. Open `BSE.Tunes.Client.sln` in Visual Studio.
3. Restore the NuGet packages.
4. Choose a startup project:
   - **BSE.Tunes.Maui.Client** for Android or iOS apps.
   - **BSE.Tunes.WinUI.Client** for the native Windows desktop app.
5. Select the target device or platform and run the application.
6. Configure the BSEtunes server endpoint and sign in with an account provided
   by the server operator.

## Key libraries

### MAUI client

- [Prism.DryIoc.Maui](https://prismlibrary.com) — MVVM and navigation
- [Microsoft.Maui.Graphics.Skia](https://github.com/dotnet/maui) —
  cross-platform graphics support
- [FFImageLoading.Maui](https://github.com/microspaze/FFImageLoading.Maui) —
  image loading and caching
- [CommunityToolkit.Maui.MediaElement](https://github.com/CommunityToolkit/Maui) —
  media playback

### WinUI client

- [Windows App SDK](https://learn.microsoft.com/windows/apps/windows-app-sdk/)
- [CommunityToolkit.Mvvm](https://learn.microsoft.com/dotnet/communitytoolkit/mvvm/)
- [WinUIEx](https://github.com/dotMorten/WinUIEx)

## The BSE ecosystem

- [BSEadmin](https://github.com/uwe-e/windows.forms) — Windows application
  for administering music content.
- [BSE.Identity](https://github.com/uwe-e/BSE.Identity) — user management
  application built with Blazor Server and Fluent UI Blazor.
- [BSEtunes Web API](https://github.com/uwe-e/BSEtunes) — self-hosted music
  streaming backend.