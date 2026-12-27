<h1 align="center">Access</h1>

<p align="center">
  <b>English</b> · <a href="README.zh-CN.md">简体中文</a> · <a href="README.fa.md">فارسی</a>
</p>

<p align="center">
  An unofficial Windscribe client for Windows, built for networks that block standard VPN connections.
</p>

<p align="center">
  <a href="https://github.com/acylicide/access/releases/latest"><img alt="Latest release" src="https://img.shields.io/github/v/release/acylicide/access?label=release"></a>
  <a href="LICENSE"><img alt="License: GPL-3.0-or-later" src="https://img.shields.io/badge/license-GPL--3.0--or--later-blue"></a>
  <img alt="Windows 10 and 11, 64-bit" src="https://img.shields.io/badge/Windows-10%20%7C%2011%20(64--bit)-0078D6">
</p>

<p align="center">
  <img src="docs/screenshots/connected.png" width="270" alt="Access connected to Warsaw, Poland, with the public IP and live speed">
  <img src="docs/screenshots/countries.png" width="270" alt="The server wheel: countries with their ping times">
  <img src="docs/screenshots/account.png" width="270" alt="The account screen: plan, data used, appearance and language">
</p>

Windscribe's browser extension often works where its VPN app is blocked, but it only covers one browser. Access uses the same kind of servers for **every app on your PC**.

- **Whole PC:** browsers, Store apps, command-line tools and launchers, with nothing to set up in each one.
- **Kill switch, no DNS leaks:** if the server stops responding, internet stays blocked until it recovers or you disconnect.
- **Private:** your password is never stored.
- **TCP only:** UDP is blocked while connected, so many games and voice or video calls won't work. If the Windscribe app works for you, use that instead.

## Install

You need a Windscribe account and Windows 10 or 11 (64-bit).

1. Download the zip from the [latest release](https://github.com/acylicide/access/releases/latest).
2. Right-click it, choose **Extract All**, and pick a folder to keep the app in.
3. Run **Access.exe** and approve the admin prompt.

The app isn't code-signed, so Windows may show **Windows protected your PC**: click **More info**, then **Run anyway**.

## Use

1. Sign in with your Windscribe account.
2. Click the server at the bottom, then pick a country and a city. The button at the top orders the list A–Z, by ping, or the way Windscribe does.
3. Press **Connect**. To change servers later, pick another one and press **Switch**.

Closing the window keeps Access running in the notification area. To exit, right-click its icon and choose **Quit**.

The app is in English, Simplified Chinese and Persian. Change it on the sign-in screen or under **Account → Language**.

## Troubleshooting

- **No internet after a crash:** open Access and click **Reset network** (circular arrows, top left).
- **"Windscribe desktop app is running":** quit that app first.
- **Using Edge:** turn off the Windscribe extension there while connected.
- **Anything else:** click **Troubleshoot** (pulse icon, top left), then **Copy diagnostics**, and paste it into an [issue](https://github.com/acylicide/access/issues). Passwords and tokens are removed for you.

## More

[More information](docs/MORE-INFO.md) covers updating, uninstalling, what is and isn't protected, privacy, how it works and [building from source](docs/MORE-INFO.md#build-from-source).

Access is an independent project, not affiliated with Windscribe or sing-box. It uses Windscribe's private API with your own account, so it can break if that changes, and Windscribe's terms may restrict it.

Licensed under [GPL-3.0-or-later](LICENSE), with no warranty. See also the [third-party notices](THIRD-PARTY-NOTICES.md).
