<h1 align="center">Access</h1>

<p align="center">
  <a href="README.md">English</a> · <b>简体中文</b> · <a href="README.fa.md">فارسی</a>
</p>

<p align="center">
  非官方的 Windows 版 Windscribe 客户端，专为屏蔽常规 VPN 连接的网络而设计。
</p>

<p align="center">
  <a href="https://github.com/acylicide/access/releases/latest"><img alt="最新版本" src="https://img.shields.io/github/v/release/acylicide/access?label=release"></a>
  <a href="LICENSE"><img alt="许可证：GPL-3.0-or-later" src="https://img.shields.io/badge/license-GPL--3.0--or--later-blue"></a>
  <img alt="Windows 10 和 11，64 位" src="https://img.shields.io/badge/Windows-10%20%7C%2011%20(64--bit)-0078D6">
</p>

<p align="center">
  <img src="docs/screenshots/zh-CN/connected.png" width="270" alt="Access 已连接到波兰华沙，显示公网 IP 和实时速度">
  <img src="docs/screenshots/zh-CN/countries.png" width="270" alt="服务器滚轮：国家及其延迟">
  <img src="docs/screenshots/zh-CN/account.png" width="270" alt="账户页面：套餐、已用流量、外观和语言">
</p>

在 Windscribe 的 VPN 应用被屏蔽的地方，它的浏览器扩展往往仍然可用，但扩展只能覆盖一个浏览器。Access 使用同类服务器，覆盖**电脑上的所有应用**。

- **整台电脑：** 浏览器、商店应用、命令行工具和启动器，无需逐个设置。
- **断网保护，无 DNS 泄漏：** 如果服务器停止响应，网络会保持阻断，直到服务器恢复或您断开连接。
- **保护隐私：** 从不保存您的密码。
- **仅支持 TCP：** 连接期间 UDP 会被阻断，因此许多游戏以及语音、视频通话无法使用。如果 Windscribe 官方应用可用，请使用官方应用。

## 安装

您需要一个 Windscribe 账户，以及 64 位的 Windows 10 或 11。

1. 从[最新版本](https://github.com/acylicide/access/releases/latest)下载 zip 文件。
2. 右键点击该文件，选择**全部解压缩**，并选择一个用来存放应用的文件夹。
3. 运行 **Access.exe**，并同意管理员权限提示。

本应用没有代码签名，因此 Windows 可能会显示 **Windows 已保护你的电脑**：点击**更多信息**，然后点击**仍要运行**。

## 使用

1. 使用您的 Windscribe 账户登录。
2. 点击底部的服务器，然后选择国家和城市。顶部的按钮可以切换列表顺序：按名称、按延迟，或按 Windscribe 自己的顺序。
3. 点击**连接**。之后要更换服务器，选择另一个服务器并点击**切换**。

关闭窗口后，Access 会继续在通知区域运行。要退出，请右键点击它的图标并选择**退出**。

应用提供英文、简体中文和波斯文界面。可在登录页面或**账户 → 语言**中更改。

## 故障排查

- **崩溃后无法上网：** 打开 Access，点击**重置网络**（左上角的环形箭头图标）。
- **提示“Windscribe 桌面应用正在运行”：** 请先退出该应用。
- **使用 Edge 时：** 连接期间请关闭 Edge 中的 Windscribe 扩展。
- **其他问题：** 点击**故障排查**（左上角的脉搏图标），再点击**复制诊断信息**，然后粘贴到 [issue](https://github.com/acylicide/access/issues) 中。密码和令牌会自动移除。

## 更多

[更多信息（英文）](docs/MORE-INFO.md)介绍了更新、卸载、保护范围、隐私、工作原理以及[从源代码构建](docs/MORE-INFO.md#build-from-source)。

Access 是独立项目，与 Windscribe 和 sing-box 均无关联。它通过您自己的账户使用 Windscribe 的私有 API，因此该 API 变更时应用可能失效，Windscribe 的服务条款也可能限制此类使用。

采用 [GPL-3.0-or-later](LICENSE) 许可证，不提供任何担保。另见[第三方声明](THIRD-PARTY-NOTICES.md)。
