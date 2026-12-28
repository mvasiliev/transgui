# Torrhelm privacy policy

Effective 26 December 2026

Torrhelm is a remote control for a Transmission server that you choose. It has no accounts, advertising, analytics
or crash reporting, and its developer receives no data from it.

## What stays on your computer

- Connection settings: server addresses, user names, passwords, folder paths and preferences.
  Passwords that you save are encrypted by Windows for your user account.
- An error log, if an error occurs. It is never sent anywhere.

The Microsoft Store version keeps these files in its own data folder, and Windows deletes them when you uninstall it.
Other versions keep them in `%LOCALAPPDATA%\TransGuiWinUI`, where you can delete them yourself. On its first start
Torrhelm copies existing settings of Transmission Remote GUI, if it finds any.

## What Torrhelm sends, and to whom

- **Your Transmission server**, directly or through a proxy that you configure: your user name and password, commands,
  and the torrent files and links that you add. Use HTTPS if the server is not on a network you trust.
- **Your DNS service:** IP addresses of torrent peers, to show their host names. Switch this off with *Resolve host name*
  in the menu of the *Peers* tab.
- **dl.miyuru.lk**, a third party: a download of the GeoIP country database, only after you agree or choose
  *Update GeoIP database*. Like any web server it sees your IP address. Countries are then looked up on your computer.
- **GitHub:** a check for new versions, only if you request or enable it. The Microsoft Store version does not have it.

By default Torrhelm looks for torrent links in the clipboard. It ignores other content, and you can switch this off in
the application options.

Torrents are transferred by your Transmission server, not by Torrhelm. The privacy of those transfers depends on that
server.

## Contact

Questions and requests: <https://github.com/mvasiliev/transgui/issues>. Changes to this policy are published in this file.
