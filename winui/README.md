# Torrhelm

A native Windows 11 remote control for a Transmission server, written in C# with .NET 11 and WinUI 3.
It is an unofficial fork of Transmission Remote GUI, not affiliated with it or with the Transmission project, and was
called *Transmission Remote GUI (WinUI)* up to version 1.1.0. File, folder and project names still use `TransGui`.
It lives beside the Lazarus sources and shares their `lang/` files and `flags.zip`.

![Main window with the default theme](docs/default.png)

## Install

- [Microsoft Store](https://apps.microsoft.com/detail/9PD6KKFLVQ18): signed by Microsoft and updated automatically
- [GitHub releases](https://github.com/mvasiliev/transgui/releases): installer or zip, not signed

## Requirements

- Windows 11 (build 22000) or later, x64 or ARM64
- .NET SDK 11; Visual Studio 2026 with the WinUI workload is optional

## Build and run

Run these from the `winui` folder:

```powershell
dotnet run --project src/TransGui
dotnet test tests/TransGui.Core.Tests
dotnet publish src/TransGui -c Release -r win-x64 --self-contained -o artifacts/win-x64
```

The published folder needs no installation and no .NET runtime. For ARM64 use `-r win-arm64 -p:Platform=ARM64`.
In Visual Studio open `TransGui.slnx` and choose the x64 or ARM64 platform.

## Release

`master` accepts changes only through pull requests, so the new version number needs one too.

1. On a new branch change the number in `VERSION.txt`, then open a pull request to `master`.
2. Merge it once the *WinUI Release* builds pass.
3. Tag the merged commit on `master` with the same number and push the tag. For version 1.2.0:

   ```powershell
   git switch master
   git pull
   git tag winui-v1.2.0
   git push origin winui-v1.2.0
   ```

The *WinUI Release* workflow then tests the application and publishes a GitHub release with an installer and a zip
for x64 and ARM64. The installer works without administrator rights. The files are not signed, so Windows
SmartScreen may show a warning.

To build the same files locally run `pwsh setup/build.ps1`; the installer needs Inno Setup 6.3 or later.

## Microsoft Store

`pwsh setup/store.ps1` builds an unsigned MSIX bundle in `artifacts/store`, and `setup/store-test.ps1` installs, starts
and removes a package. [setup/store/LISTING.md](setup/store/LISTING.md) has the submission steps and the texts of the
Store page, [PRIVACY.md](PRIVACY.md) the privacy policy.

## Layout

| Folder | Content |
| --- | --- |
| `src/TransGui.Core` | RPC client, polling session, torrent model, settings, localization. No UI. |
| `src/TransGui` | WinUI 3 application |
| `tests/TransGui.Core.Tests` | Unit tests, including RPC tests against the mock daemon |
| `tools/MockDaemon` | In-memory Transmission daemon: `dotnet run --project tools/MockDaemon -- [port] [torrents] [user:password] [moveSeconds] [block]` |
| `setup` | Installer script, release build and Microsoft Store package |
| `tools/MakeIcon.ps1` | Draws `src/TransGui/Assets/transgui.ico` and the logos in `Assets/Store` |

## Settings

The first match decides where `transgui.ini` is stored:

1. `--home=<dir>`
2. `TransGui.ini` next to the executable (portable mode)
3. `%LOCALAPPDATA%\Torrhelm`. On first start the folder of version 1.1.0 and earlier, `%LOCALAPPDATA%\TransGuiWinUI`, is
   renamed to this one. Without it, the settings of the original application are copied here.

The Microsoft Store package uses its own data folder instead of the third one. On first start it copies the settings of the
first installation it finds: this application, then the original one. Uninstalling the package deletes them.

`--hidden` starts the application in the notification area. The original keys for `[Shortcuts]`, `[UserMenu]` and
`GlobalHotkey` are supported.

## Themes

Choose the theme under *Tools > Application options > General*; it changes after a restart. *Default* follows Windows.
*Deep Field* is a dark star chart and *Flight Deck* a light spaceship console, stored as `Theme=DeepField` or
`Theme=FlightDeck` in `[Interface]`. Windows contrast themes override both.
Their fonts, Exo 2, Tektur and Sofia Sans, are in `src/TransGui/Assets/Fonts` under the SIL Open Font License.

| Deep Field | Flight Deck |
| --- | --- |
| ![Deep Field theme](docs/deep-field.png) | ![Flight Deck theme](docs/flight-deck.png) |

## Differences from the original

- **Certificates are verified** for HTTPS connections. For a self-signed daemon certificate, tick
  *Accept an invalid or self-signed certificate* in the connection settings.
- Client certificates are read from a PFX file instead of separate PEM certificate and key files.
- **Passwords are encrypted** for the current Windows user when a connection is saved. An exported settings file
  therefore does not carry usable passwords to another computer or user.
- Renaming (F2) uses a dialog instead of editing inside the list.
- The update check is off by default and reads `winui/VERSION.txt` from this fork.
- Strings that are new in this port are shown in English in every language.
- After switching Windows between light and dark mode, restart the application to refresh all colors.

## License

GNU GPL v2 or later, like the original application.
