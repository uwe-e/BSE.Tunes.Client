# BSEtunes Client

This repository contains the modern BSEtunes client applications and shared client-side infrastructure for the BSE system (our private "neighborhood Spotify").

You can play single tracks, full albums, playlists, and randomized music from your configured BSEtunes server.

![BSEtunes](docs/images/bsetunes_android_animation.gif/)

## Clients

### .NET MAUI client
Cross-platform client for Android, iOS, and Windows.

![BSEtunes Android Homescreen](/docs/images/android-tabled-home-screen-800.jpg)

## IOS

## Authentication and access

For legal and operational reasons (copyright, server load, bandwidth), anonymous access is not supported.

- Login is required.
- User registration is not available in the app.
- Accounts are created by the BSEtunes server operator.

## Localization

The clients currently support:

- German
- English

## Key libraries

### MAUI client
- [Prism.DryIoc.Maui](https://prismlibrary.com) - MVVM and navigation framework
- [Microsoft.Maui.Graphics.Skia](https://github.com/dotnet/maui) - cross-platform 2D graphics support
- [FFImageLoading.Maui](https://github.com/microspaze/FFImageLoading.Maui) - image loading/caching
- [CommunityToolkit.Maui.MediaElement](https://github.com/CommunityToolkit/Maui) - audio/video playback control

### WinUI client
- [Windows App SDK](https://learn.microsoft.com/windows/apps/windows-app-sdk/)
- [CommunityToolkit.Mvvm](https://learn.microsoft.com/dotnet/communitytoolkit/mvvm/)
- [WinUIEx](https://github.com/dotMorten/WinUIEx)

## BSE system landscape

The complete BSE ecosystem consists of:

- **BSEadmin**: Windows client to administrate music content https://github.com/uwe-e/windows.forms
- **BSE.Identity**: Blazor Server implementation with Fluent UI Blazor components of a Microsoft.AspNetCore.Identity User Management application. https://github.com/uwe-e/BSE.Identity
- **BSEtunes Web API**: self-hosted music streaming backend built with ASP.NET Core 9. https://github.com/uwe-e/BSEtunes
