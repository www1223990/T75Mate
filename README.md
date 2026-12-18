# 键盘拓展（T75Mate）

狼途 T75 / 迈从 Ace 68 V2 / 狼蛛 WIN 60 HE PRO 键盘的 Windows 扩展工具（非官方，社区/个人项目）。程序界面显示名为“键盘拓展”；为兼容旧配置、计划任务和快捷方式，内部文件名/任务名仍保留 `T75Mate`。

> 本项目与狼途/LANGTU 官方无关。原驱动未被修改；内部协议结论来自公开软件的逆向分析。使用需自行承担风险。

## 功能

- **组合键 OSD 面板**：按住左 Ctrl / Win / Alt 显示对应的桌面快捷键面板；右 Ctrl 显示 Fn 面板（按 `FnPanelMs` 延时隐藏）。
- **多键盘档案**：
  - 狼途 T75（`vid_1a2c`）：完整功能（自定义快捷键、AI 键、组合键面板、Fn 面板）。
  - 迈从 Ace 68 V2（`vid_3837&pid_3024`）：只需保留组合键面板展示，不启用全局自定义快捷键/AI 键；Fn 面板使用迈从自己的 35 条 68 键映射，布局为 `KbLayout.RowsAce68V2`。
  - 狼蛛 WIN 60 HE PRO（`vid_1ca2&pid_1902`）：保留组合键/Fn 面板展示，不启用 AI 键与 T75 专属 Fn 合并；**启用全局自定义快捷键**（与 T75 共用 `hotkeys` 配置），可在 Aula Hub 改键页把某个键映射成 `PrintScreen`/`Pause`/`浏览器搜索`/`计算器` 等来触发。Fn 面板使用 45 条默认映射、61 键 5 行布局 `KbLayout.RowsWin60HEPro`（含 F1–F12、媒体、灯光、方向、Home/Ins/End/PgUp/PgDn/Del 等）。
  - **狼蛛三层 Fn**：在托盘菜单“Fn 层面板显示”中可切换右 Ctrl 面板显示 Fn1 / Fn2 / Fn3（层号保存为 `fnLayer`）；Aula Hub 的 Win Fn2 / Win Fn3 默认是空层（全显示 `Fn`），因此同步后只有 Fn1 有条目，层里配置了自定义功能后重新同步即可显示。托盘菜单“从 Aula Hub 同步 Fn 三层…”会读取 Aula Hub 当前改键页的 Win Fn1/Win Fn2/Win Fn3（只读，不写键盘）并保存到 `profile\aula_layers.txt`；同步时需先打开 Aula Hub 并停在“改键设置”页面。该同步通过 Windows UI Automation 读取界面文本，属于实验性功能。
  - 其他键盘：只要在 `KbProfile.cs` 的 `KbProfiles.All` 里新增一个 `KbProfile` 即可扩展（Tokens、Rows、FullFeatures、HotkeysEnabled、FnItems）。
  - 运行时通过 RawInput 的设备路径识别当前输入键盘；启动/轮询时也会按 HID 存在性推断。
- **自定义快捷键**：全局热键，支持打开/关闭/开关程序、打开/开关网页、运行命令、预览提示（OSD）等动作。
- **AI 键**：把指定按键（默认 `vk 0x91`）映射为开关 DeepSeek Harness 窗口；可在托盘里学习新键。
- **托盘程序**：设置界面、快捷键总览、开机自启开关、仅在检测到当前键盘时生效等。

## 系统要求

- Windows 10/11（x64 或 x86 均可）
- .NET Framework 4.x（系统自带）
- 需要以管理员身份运行（High IL）。Windows 的 UIPI 会阻止低权限进程读取低层键盘钩子/全局异步键状态/RawInput，因此计划任务需要“最高权限”且运行在同一交互桌面。

## 快速开始

1. 下载 release 包（或自行编译）。
2. 右键 `install.bat` → 以管理员身份运行，它会自动提权将 `build\T75Mate.exe` 安装到 `C:\Program Files\T75Mate\T75Mate.exe`（并备份旧版）。
3. 首次运行可手动启动一次，或创建计划任务在登录时以最高权限启动：

```cmd
schtasks /Create /TN T75Mate /TR "\"C:\Program Files\T75Mate\T75Mate.exe\"" /SC ONLOGON /RL HIGHEST /F
```

也可以创建一个计划任务 `T75MateLaunch`（无触发器、最高权限、交互式登录）并把快捷方式指向：

```cmd
schtasks /run /tn T75MateLaunch
```

4. 配置保存到 `C:\Program Files\T75Mate\profile\config.json`（首次运行会自动生成默认配置）。`config.example.json` 是带注释性示例配置的副本（纯 JSON）。

## 编译

需要 PowerShell/CMD 和 .NET Framework 4 的 `csc.exe`（Windows 自带）：

```cmd
build.bat
```

`build.bat` 会自动收集 `src\` 下所有 `.cs` 文件并输出 `build\T75Mate.exe`。源码使用 C# 5 语法以兼容 .NET Framework 4 `csc`。

## 配置说明

主要字段（JSON，`config.example.json` 为完整示例）：

- `hotkeys`：全局热键列表，`mods` 如 `ctrl+alt`，`key` 如 `N`、`PrintScreen`、`Pause`、`Search`、`Calculator`，`action.type` 支持 `toggle`（开关程序）、`url`（打开网页）、`urltoggle`（开关网页应用窗口）、`appwin`（开关应用窗口）、`cmd`（运行命令）、`osd`（预览提示）等。
- `ctrlKeys` / `winKeys` / `altKeys` / `fnKeys` / `comboKeys`：各面板条目（`combo`、`desc`，组合组需 `group`）。
- `holdMode`、`rightCtrlFn`、`fnPanelMs`、`osdHoldMs`：面板显示与隐藏行为。
- `fnLayer`：狼蛛 WIN 60 HE PRO 右 Ctrl Fn 面板默认显示的层，`1` / `2` / `3`（默认 `1`）。
- `aiVk`：AI 键的虚拟键码（0 表示用 Win+D 兜底触发 AI 键）。
- `requireKeyboard`：是否仅在检测到当前档案键盘时启用相关功能（当前档案由按下的键盘自动切换；用于控制 T75 专属功能）。
- `autoStart`：是否启用登录自启动计划任务 `T75Mate`。

AI 键默认会查找 `%LOCALAPPDATA%\Programs\DeepSeek Harness\DeepSeek Harness.exe` 等常见路径；如安装位置不同，可设置环境变量：

```cmd
set T75MATE_DSH_EXE=D:\path\DeepSeek Harness.exe
set T75MATE_DSH_DIR=D:\path
```

## 原驱动协议结论（仅供学习/兼容参考）

- 原驱动 `DeviceDriver.exe`（32 位）未被修改。
- 写键功能命令帧 64 字节：`AA 55 CC 33` + 命令字节 + 参数；`0x04` = 设置键功能（byte5=层+1，byte6=功能码，byte7=数量，随后键索引/映射数据）；`0x10` = Fn 开关（参数 `0x00/0x01`，在部分固件/驱动覆盖下可能不持久）。
- 按键功能码示例：210=打开程序、211=打开网站、212=发送文字、218=打开文件、297=Fn 层、299=Fn 开关。
- AI 键在驱动/布局 XML 中 `key_index=104 code=0x64`，硬件上报 VK `0x91`(145)。
- Fn 组合键由键盘固件处理，单独 Fn 没有 PC 事件；部分组合键上报媒体/应用键，部分无上报。

## 目录结构

- `src\`：C# 源码（`T75Mate\*.cs` 与 `Properties\AssemblyInfo.cs`）
- `build.bat`：编译脚本
- `install.bat`：管理员安装脚本（复制 exe 并备份旧版）
- `config.example.json`：示例配置
- `build\T75Mate.exe`：编译产物（仓库内提供现成 exe）

## 已知限制

- 需要管理员/High IL 运行，否则在其他应用前台时无法捕获键盘状态或显示置顶 OSD。
- OSD 需要在该显示器所在交互桌面运行；某些远程/多桌面环境可能不可见。
- 修改原厂驱动或固件不在本项目范围内。
- Aula Hub 三层同步依赖 Aula Hub 窗口和其 UI Automation 文本；Aula Hub 未打开、未停在“改键设置”页，或界面版本变化时可能同步失败。当前只读取 Aula Hub 中编辑的层配置，不会把本程序中的修改写入键盘固件。
- 狼蛛启用了全局热键后，若在 Aula Hub 中把某键映射成与现有热键相同的键值（例如默认 Fn1 的 `]` 是计算器键 `0xB7`），可能触发对应的自定义动作而不是原功能；可在 Aula Hub 中改键或在本程序设置页调整热键。

## License

本项目仅供个人学习与自用；请勿用于商业分发或违反当地法律/厂商协议的用途。
