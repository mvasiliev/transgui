# Microsoft Store submission

The product is reserved in Partner Center as **Torrhelm**, Store ID `9PD6KKFLVQ18`. `Store.props` has its identity.

## Steps

1. Turn on Developer Mode in Windows, then build and test the package from the `winui` folder:

   ```powershell
   pwsh setup/store.ps1
   pwsh setup/store-test.ps1 -Package artifacts/store/packages/Torrhelm-<version>-x64.msix -Dir <empty folder>
   ```

2. Upload `artifacts/store/Torrhelm-<version>.msixbundle`. Every update needs a higher number in `VERSION.txt`.

## Properties

| Field | Value |
| --- | --- |
| Price | Free |
| Category | Utilities & tools |
| Privacy policy | https://github.com/mvasiliev/transgui/blob/master/winui/PRIVACY.md |
| Website | https://github.com/mvasiliev/transgui |
| Support | https://github.com/mvasiliev/transgui/issues |
| License terms | GNU General Public License, version 2 or later: https://github.com/mvasiliev/transgui/blob/master/LICENSE |
| Search terms | torrent remote, seedbox, NAS, RPC client, magnet links, home server |
| Screenshots | `docs/default.png`, `docs/deep-field.png`, `docs/flight-deck.png` |

## Short description

Remote control for a Transmission server on your NAS, home server or another PC.

## Description

Torrhelm requires a Transmission server with remote access enabled. It does not download torrents itself.

Manage the torrents on your NAS, home server, seedbox or another PC from a native Windows 11 application.

Torrhelm is an unofficial fork of Transmission Remote GUI. It is not affiliated with that project or with the
Transmission project. It is free software under the GNU General Public License, version 2 or later. Source code:
https://github.com/mvasiliev/transgui

The interface is in English and partly translated into other languages.

## Features

- Several servers, with HTTPS, proxy and client certificate support
- Filter by status, folder, label and tracker, and search
- Files, peers, trackers and statistics of every torrent
- File priorities, speed limits, queue and server settings
- .torrent files, magnet links and a watched folder
- Path mapping: open downloaded files through a network share
- Saved passwords encrypted by Windows
- Three themes
- Imports the settings of Transmission Remote GUI

## Notes for certification

The application is a client and needs a Transmission server. Give the testers one of these:

- the address, user name and password of a test server that stays online during certification, or
- these steps: install Transmission from https://transmissionbt.com, enable *Edit > Preferences > Remote > Allow remote
  access*, then connect Torrhelm to host `127.0.0.1`, port `9091`.

Reason for the `runFullTrust` capability: Torrhelm is a WinUI 3 desktop application. It shows a notification area icon,
opens files on network shares and watches a folder that the user chooses.
