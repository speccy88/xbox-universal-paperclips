# Development guide

## Build and test

Use Windows with Developer Mode enabled, Visual Studio Community 2026 with C# UWP tools, Windows SDK 10.0.26100.0, and .NET 10 SDK for the test harness.

Open `UniversalPaperclipsXbox.sln`, restore NuGet packages, select **Debug | x64**, and set **UniversalPaperclipsXbox** as the startup project. Choose **Local Machine** and F5 for local testing.

From the repository root:

```powershell
.\scripts\Test.ps1
.\scripts\Build.ps1
```

The test harness executes the same economy, save codec, and navigation source as the app. It is an executable, not a Test Explorer adapter project. The build helper discovers Visual Studio and runs 64-bit MSBuild. Logs go to `artifacts/`; packages and dependencies go under the app's `AppPackages/` directory. Both are excluded from Git.

The app uses classic C#/XAML UWP with `Microsoft.NETCore.UniversalWindowsPlatform` 6.2.15 and minimum platform version 10.0.17763.0. It has no WebView, web server, internet capability, or runtime network dependency.

Release builds use `Build.ps1 -Configuration Release`, but **Release console deployment is not validated**. The generated package requires .NET Native Framework/Runtime 2.3.60521.0 while bundled dependencies contain 2.3.60518.0. Debug was used for successful console installation.

## Deploy to Xbox

1. Start Xbox in Developer Mode, sign in, and open Dev Home. Keep PC and console on the same local network.
2. Select **Debug | x64** and **Remote Machine** in Visual Studio.
3. Enter the current IP shown on your console and select **Universal (Unencrypted Protocol)** authentication.
4. Select **Show Visual Studio pin** on Xbox. Enter that current PIN when Visual Studio prompts. It is different from Device Portal credentials.
5. Use F5 to attempt deployment and debugging, or **Build → Deploy Solution**, then launch from Dev Home. Handle any Windows firewall prompt as appropriate for your network.

PIN pairing was unreliable on the development setup. Successful installation instead used a signed Debug MSIX and x64 dependencies through Xbox Device Portal. The project produces unsigned packages by default; this route requires a separate signing step with a development certificate matching the manifest publisher (`CN=PaperclipsDevelopment`). No certificate or private key is committed. Verify package signatures and dependency versions before upload, check installation completion, then confirm actual launch. Debugger attachment remains unverified.

`scripts/Deploy-Xbox.ps1` is an optional WinAppDeployCmd installer accepting `-XboxIp` and `-Pin`. It is not the verified Device Portal signing/upload workflow. For updates, preserve package identity and publisher and deploy over the existing app. Do not uninstall without protecting saves first.

Official references: [Xbox environment setup](https://learn.microsoft.com/en-us/previous-versions/windows/uwp/xbox-apps/development-environment-setup), [Visual Studio UWP deployment](https://learn.microsoft.com/en-us/visualstudio/debugger/deploy-windows-store-apps-from-visual-studio), [Xbox Device Portal](https://learn.microsoft.com/en-us/windows/uwp/debug-test-perf/device-portal-xbox).

## Source map

| Path | Purpose |
| --- | --- |
| `UniversalPaperclipsXbox/Game/` | Economy, production, state, simulation |
| `UniversalPaperclipsXbox/Input/` | Controller connection, button edges, stick hysteresis, navigation |
| `UniversalPaperclipsXbox/Persistence/` | Save validation, serialized writes, backup recovery |
| `UniversalPaperclipsXbox/MainPage.xaml` | Dashboard, options, diagnostics, styling |
| `UniversalPaperclipsXbox/MainPage.xaml.cs` | Controls, game orchestration, timer, lifecycle |
| `UniversalPaperclipsXbox/MainPage.Presentation.cs` | Languages, preferences, sound, animation, focus |
| `UniversalPaperclipsXbox/App.xaml.cs` | Launch, suspend deferrals, resume, system back |
| `Paperclips.Tests/` | Economy, persistence, navigation checks |

Input is polled at approximately 60 Hz; counters refresh at approximately 10 Hz and on manual actions. Delayed simulation ticks are capped at 250 ms. There are no offline gains.

Saves use the installed app's `ApplicationData.Current.LocalFolder`: `save.json` and `save.backup.json`. Preferences use LocalSettings. Unhandled errors attempt to write `last-error.txt` without suppressing the exception. Manual local registration must use the complete extracted final package layout, not the intermediate build manifest.

## Validation

Run the harness and Debug build, then check real app launch, both languages, save/relaunch, pause, sound, animation, and TV layout. On physical hardware, check one step per gesture, neutral/repress, no duplicate A/X actions, reconnect, and suspend/resume. Automated tests do not prove the Xbox navigation issue is resolved.

See [VALIDATION.md](../VALIDATION.md) for the historical record. Later version sections supersede earlier controls and presentation notes.
