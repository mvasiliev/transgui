# Transmission Remote GUI for Windows 11

[![WinUI Release](https://github.com/mvasiliev/transgui/actions/workflows/winui-release.yml/badge.svg)](https://github.com/mvasiliev/transgui/actions/workflows/winui-release.yml)

A native Windows 11 application to control a Transmission daemon remotely. It is a port of
[Transmission Remote GUI](https://github.com/transmission-remote-gui/transgui), written in C# with WinUI 3.

![Main window with the default theme](../winui/docs/default.png)

## Features

- Torrent list with filters by state, folder, label and tracker
- Details about files, peers, trackers and downloaded pieces of each torrent
- Choice of the files to download and their priority
- Torrent files and magnet links from the command line, by drag and drop or from a watched folder
- Several connections, notification area icon and keyboard shortcuts
- Encrypted passwords and verified HTTPS certificates
- Translations shared with the original application

## Themes

The default theme follows Windows. Two more can be chosen under *Tools > Application options > General*.
They were added after version 1.0.0, so until the next release they need a [build from source](../winui/README.md#build-and-run).

| Deep Field | Flight Deck |
| --- | --- |
| ![Deep Field: a dark star chart with a ringed planet](../winui/docs/deep-field.png) | ![Flight Deck: a light spaceship console with a planet horizon](../winui/docs/flight-deck.png) |

## Installation

Windows 11 (build 22000) or later is required, on x64 or ARM64.

Download the installer or the zip for your processor from the [Releases](https://github.com/mvasiliev/transgui/releases/latest) page.
Neither needs administrator rights or a .NET runtime. The files are not signed, so Windows SmartScreen may show a warning.

On first start the settings of the original application are copied.

## More information

- [WinUI application](../winui/README.md): building, releases, settings and differences from the original
- [Original application](../README.md) for Windows, Linux and macOS, written in Lazarus and Free Pascal; its sources are still in this repository

## License

GNU GPL v2 or later, like the original application. See [LICENSE](../LICENSE).
