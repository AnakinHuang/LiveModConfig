<div align="center">

<img src="icon.png" width="80" alt="Live Mod Config icon">

<h1 align="center"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/assets/live_mod_config/title_dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/assets/live_mod_config/title_light.svg"><img src="docs/assets/live_mod_config/title_light.svg" width="486" alt="Live Mod Config 模组实时配置器"></picture></h1>

<picture><source media="(prefers-color-scheme: dark)" srcset="docs/assets/live_mod_config/slogan_dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/assets/live_mod_config/slogan_light.svg"><img src="docs/assets/live_mod_config/slogan_light.svg" alt="Your settings. Your control."></picture>

**你的设置，由你掌控。**  
*Fine-tune without interruption.*

![Source version](https://img.shields.io/badge/version-v4.2.0-83B9F5) ![tModLoader](https://img.shields.io/badge/tModLoader-1.4.4-blue) [![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

<img src="icon_workshop.png" width="360" alt="Live Mod Config artwork">

[🎮 Steam Workshop / 创意工坊](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) / [📦 Releases / 正式版本](https://github.com/AnakinHuang/LiveModConfig/releases) / [💬 Issues / 问题反馈](https://github.com/AnakinHuang/LiveModConfig/issues) / [🧩 Collection / 合集](https://steamcommunity.com/sharedfiles/filedetails/?id=3850056975)

[English](#english) / [简体中文](#simplified-chinese) / [HUD launcher / 快捷按钮](#hud-launcher) / [Screenshots / 游戏截图](#screenshots)

</div>

<a id="english"></a>
<a name="why-this-mod"></a>

## 🌐 English

### 💡 Why we made this mod

In heavily modded Terraria, changing one setting often means opening several menus, scrolling through long configuration pages and returning to the world to see the result. We wanted a standalone editor that lets me fine-tune eligible settings while the world keeps running, without replacing the native configuration system.

### ✨ Features

- **Live configuration:** Automatically discover eligible loaded-mod settings in a non-pausing floating window. Checkboxes, bounded sliders, precise numeric input, +/- buttons, enums, declared string choices, single-line text and RGB/RGBA hex colors.
- **Search and favorites:** Search by mod, configuration, setting or tooltip using multiple keywords; save individual favorites across mods.
- **Native presentation:** Mirror supported native sections, rich-text labels, item icons, page/row themes and slider colors. Keep a neutral shell, wrapped tooltips, optional source-mod attribution and distinct risk warnings.
- **Safe editing:** Safe mode defaults on; only single-player users and Host & Play hosts may turn it off. Confirm restoration of the selected configuration's eligible defaults within five seconds.
- **HUD and shortcuts:** Inventory-only (default), always visible or hidden launcher with the series icon, optional original blue phaseblade appearance, right-drag positioning, native Status Buff and rebindable hotkey. Move, resize, lock or reset the window; background opacity 10-100%, default 75%.
- **Optional integrations:** Versioned scalar editor, text palette, tooltip catalog and read-only panel registration. View registered providers' statistics with typed V2 states and legacy V1 support; SBM optionally preserves the native right-click action. LMC itself exposes 24 aggregate statistics, not a separate editable statistics configuration.
- **Quality of life:** Bilingual tooltips, optional welcome guide, locally saved favorites/layout and opt-in bounded metadata diagnostics.

### 🛠️ For mod developers

LMC can serve as an in-game configuration and tuning companion during development. Ordinary eligible native configurations are discovered automatically; no LMC-specific integration is required. Test small parameter changes in a running world, inspect supported values and keep the native save, reload and authorization lifecycle intact.

For deeper optional integration, probe LMC with `ModLoader.TryGetMod` and negotiate the relevant `Mod.Call` API version during the documented lifecycle. No hard or weak mod reference is required. Declare compatible custom scalar editors, supply supported text palette or tooltip catalog metadata, or register a read-only panel backed by your own data. LMC owns its editor and panel UI; the provider retains validation, side effects and data ownership. Custom-editor registration is a compatibility declaration, not an execution of the original editor or a bypass of Safe mode, native validation or server permissions.

Start with the [scalar editor API](docs/api_scalar_editor.md), [read-only panel API](docs/api_read_only_panel_v1.md), [Statistics V2 contract](docs/api_statistics_v2.md) and [HUD & Statistics V1](docs/api_public_v1.md). The versioned panel and statistics contracts retain V1 compatibility and support typed V2 value states. Keep registration optional and handle absence or unsupported versions gracefully.

- **Linked series controls:** LMC respects the AQoL scaling and slot-limit guards and supports EVS batch appearance controls without relaxing Safe Mode.

### 🎮 Getting started

Enter a world, left-click the launcher below the inventory trash slot, press the grave/tilde hotkey (rebindable in Controls), or right-click the Status Buff to open or close live config. Right-drag the launcher to reposition it. The launcher defaults to inventory-only; choose always visible or hidden in Local Settings. Automatic positioning protects manual coordinates; right-drag to move it. The Status Buff occupies one native slot, waits when full and grants no gameplay bonuses.

Select an eligible page on the left, search or star individual settings. Drag a slider, use step buttons or click the value to edit. In the **LMC overlay**, Enter submits; Esc or clicking outside cancels the draft. The optional Esc-to-close setting defaults off; Esc still cancels active text input. The trash icon clears search, not the window. Native configuration inputs supplied by series mods have their own commit rules.

On an editable configuration page, click **Restore defaults**, then **Confirm reset** within five seconds. Eligible scalar settings hidden by search are included; other configurations, unsupported lists and reload-required fields are preserved. Favorites and read-only panels do not offer reset. Drag the title bar or resize grip; reset layout preserves favorites. Layout, favorites and last page are stored locally in `<tModLoader SavePath>/LiveModConfig/layout.json`; Safe mode is a native local preference.

LMC's own settings are hidden from its live list by default. Enable **Show own settings** in native Mod Configuration to pin the eligible page; the visibility switch itself is native-only.

### 🛠️ Stability & Compatibility

| Setting type | Supported control |
| --- | --- |
| Boolean | Checkbox |
| int / float / double with explicit finite Range | Slider, precise input and step buttons |
| Wide numeric range (over 10,000 increments) | Precise input and step buttons |
| Ordinary enum / OptionStrings | Declared choices |
| Single-line string | Text input (new values up to 4096 UTF-16 code units) |
| Plain Color | RGB/RGBA hex input and swatch |

Six-digit RGB preserves alpha; eight-digit RGBA changes it where allowed. ColorNoAlpha preserves alpha. Declared steps are respected; otherwise int uses 1 and float/double 0.01. Reload-required or custom reload-predicate settings, read-only/ignored members, complex collections, nested objects, flags enums and specialized HSL colors remain excluded. Unregistered custom scalar editors are excluded by default; relaxed mode may bypass custom editor logic, never native permissions or reload checks. Guests always use Safe mode regardless of their saved preference.

LMC is client-only; other players and servers need not install it. Target mods retain their own requirements. Single-player and Host & Play hosts can request eligible server settings via native saving and approval. Ordinary guests cannot edit arbitrary server configurations; supported MSL, SBM and EVS server pages may allow eligible requests when the owner explicitly permits them. Guests cannot change the protection setting itself. Native server authorization remains authoritative; remote dedicated-server admin authentication is outside scope.

Client/single-player slider writes are throttled; remote server sliders submit on release. A locally observed expected value is not a correlated acknowledgement; see native server replies. Third-party setters, serialization and callbacks may defer, reject or have side effects; unsupported types are deliberately omitted. Sensitive strings are not automatically masked. Read-only panels display provider data, not editable settings; unavailable data is not zero. No custom network packets, no additional mod dependencies, no universal compatibility or zero-overhead claim. English and Simplified Chinese.

<a id="simplified-chinese"></a>
<a name="中文介绍"></a>

## 🇨🇳 简体中文

**你的设置，由你掌控。**  
*不中断游戏，自由微调。*

### 💡 开发初衷

在大型泰拉瑞亚整合包中，想修改一个设置，往往需要层层打开菜单、翻找配置，再回到游戏观察效果。我们希望拥有一个独立的配置工具，在世界继续运行时自由微调符合条件的设置，而不替代原生配置系统。

### ✨ 主要功能

- **实时配置：** 非暂停式浮动窗口，自动发现已加载模组符合条件的设置。支持复选框、有限范围滑块、精确输入、加减按钮、枚举、限定选项、单行文本及 RGB/RGBA 十六进制颜色。
- **搜索与收藏：** 按模组、配置、设置及悬停提示进行多关键词搜索，支持跨模组独立收藏。
- **原生样式：** 同步受支持的原生分区、富文本名称、物品图标、页面与设置行主题及滑块颜色。保持中性窗口外壳、自动换行提示、可选所属模组显示及独立风险提示。
- **安全编辑：** 安全模式默认开启，仅单人及 Host & Play 房主可关闭；五秒内二次确认恢复当前配置符合条件的默认值。
- **HUD 与快捷操作：** 快捷按钮可选仅在背包内（默认）、始终显示或隐藏，使用系列图标，可选原始蓝色光剑外观，支持右键拖动、原生状态 Buff 及可改键快捷键。窗口可拖动、缩放、锁定及重置；背景不透明度 10-100%，默认 75%。
- **可选联动：** 版本化标量控件、文本调色板、悬停提示目录及只读面板注册协议。查看已注册模组的统计，支持 V2 类型化状态及旧版 V1；SBM 可选联动保留原生右键操作。LMC 自身提供 24 项汇总统计，而非独立的可编辑统计配置。
- **体验优化：** 双语悬停提示、可选欢迎语、本地保存收藏与布局、默认关闭且有界的元数据调试日志。

### 🛠️ 面向模组开发者

LMC 也可作为开发过程中的游戏内配置与参数微调工具。普通符合条件的原生配置可自动发现，无需针对 LMC 专门适配。可在世界继续运行时测试小幅参数变化、查看受支持的数值，并保留原生保存、重载与授权生命周期。

如需更深入的可选联动，可通过 `ModLoader.TryGetMod` 探测 LMC，在协议约定的生命周期内协商相应 `Mod.Call` API 版本，无需强制或弱引用前置。可声明兼容的自定义标量控件、提供受支持的文本调色板或悬停提示目录元数据，或注册由自身数据支持的只读面板。LMC 负责编辑及面板 UI，提供者保留验证、副作用及数据归属。自定义控件注册是兼容性声明，不会执行原控件，也不会绕过安全模式、原生验证或服务端权限。

从[标量控件协议](docs/api_scalar_editor.md)、[只读面板协议](docs/api_read_only_panel_v1.md)、[统计 V2 契约](docs/api_statistics_v2.md)及 [HUD 与统计 V1](docs/api_public_v1.md)入手。版本化面板及统计协议兼容 V1，并支持 V2 类型化数值状态。保持注册可选，并妥善处理未安装或版本不支持的情况。

- **系列设置联动：** 支持 AQoL 倍率及栏位数量保护、EVS 批量外观控制，不放宽安全模式。

### 🎮 使用方式

进入世界后，左键点击背包垃圾桶下方的快捷按钮、按反引号 / 波浪号快捷键（可在控制设置修改），或右键状态 Buff，即可打开或关闭实时配置。右键拖动快捷按钮可调整位置。快捷按钮默认仅在背包打开时显示，也可始终显示或隐藏。自动定位时保护手动坐标，右键拖动可调整位置。状态 Buff 占用一个原生 Buff 栏位，满栏时等待空位，不提供额外属性。

在左侧选择符合条件的配置页，搜索或点击星标收藏。拖动滑块、点击加减按钮或数值输入框进行编辑。**LMC 实时窗口内**回车提交，Esc 或点击外部取消草稿；Esc 关闭窗口默认关闭，但仍可取消正在编辑的文本。垃圾桶图标清空搜索，不关闭窗口。系列模组提供的原生配置输入框遵循各自的提交规则。

在可编辑配置页点击「恢复默认值」，五秒内点击「确认重置」。恢复包含被搜索隐藏的符合条件的标量设置，保留其他配置、不支持的列表及需重载字段；收藏页和只读面板不提供恢复按钮。拖动标题栏或缩放手柄，重置布局不会删除收藏。布局、收藏及上次页面保存在本地 `<tModLoader SavePath>/LiveModConfig/layout.json`；安全模式为原生本地偏好。

LMC 自身设置默认不出现在实时列表；在原生模组配置启用「显示自身设置」后，符合条件的页面置顶，该显示开关只能在原生设置修改。

### 🛠️ 稳定性与兼容性

| 设置类型 | 支持的控件 |
| --- | --- |
| 布尔值 | 复选框 |
| 声明有限 Range 的 int / float / double | 滑块、精确输入及加减按钮 |
| 超宽数值范围（超过 10,000 个步进） | 精确输入及加减按钮 |
| 普通枚举 / OptionStrings | 声明的选项 |
| 单行字符串 | 文本输入（新值最多 4096 个 UTF-16 代码单元） |
| 普通 Color | RGB/RGBA 十六进制输入及色块 |

六位 RGB 保留 Alpha，八位 RGBA 在允许时调整 Alpha；ColorNoAlpha 保留 Alpha。遵循声明的步进，否则 int 默认 1，float/double 默认 0.01。需重载或自定义重载判断、只读或忽略成员、复杂集合、嵌套对象、Flags 枚举及特殊 HSL 颜色仍不支持。安全模式默认过滤未注册自定义标量控件；关闭后可能绕过自定义编辑逻辑，但不会绕过原生权限或重载检查。普通联机玩家无论保存偏好如何，始终使用安全模式。

LMC 为纯客户端，其他玩家及服务器无需安装，目标模组自身的联机要求不变。单人及 Host & Play 房主通过原生保存与授权机制请求修改符合条件的服务端设置。普通玩家不能任意编辑服务端配置；MSL、SBM、EVS 明确允许访客修改时，可请求修改其受支持的服务端页面中的符合条件设置，但不可修改权限保护开关本身。最终授权由原生服务端决定，不提供远程专用服务器管理员认证。

客户端及单人滑块限频保存，远程服务端滑块松开时提交。本地观察到预期值不等于收到对应的授权确认，实际回复以原生服务端消息为准。第三方 setter、序列化及回调可能延迟、拒绝修改或产生副作用；不支持的类型有意排除，敏感字符串不会自动遮盖。只读面板展示提供者的数据，不是可编辑设置；不可用数据不等于零。无自定义网络包或额外前置依赖，不保证兼容所有模组或零性能开销。中英双语。

<a id="hud-launcher"></a>

## 🎮 HUD launcher - classic to current / HUD 快捷按钮 / 从经典到新版

<div align="center">

<table>
<tr><th>Classic Blue Phaseblade<br>经典蓝色光剑</th><th></th><th>Current LMC icon<br>新版 LMC 图标</th></tr>
<tr><td align="center"><img src="docs/assets/hud/icon_44x86_hud_launcher.png" width="44" height="86" alt="Classic blue phaseblade launcher below the native inventory trash slot"></td><td align="center"><strong>-></strong></td><td align="center"><img src="docs/assets/hud/icon_44x86_hud_launcher_v3.png" width="44" height="86" alt="Current LMC icon launcher below the same native inventory trash slot"></td></tr>
<tr><td align="center">Still selectable / 仍可选用</td><td></td><td align="center">Default / 默认外观</td></tr>
</table>

👈 <strong>Left-click / 左键点击</strong> - Toggle live config / 打开或关闭实时配置  
<strong>Right-drag / 右键拖动</strong> - Reposition / 调整位置

</div>

The original blue phaseblade is part of LMC's identity, not a removed feature. The current default is the series icon, but you can enable **Enable alternate launcher appearance** in Local Settings -> Launcher to keep the classic blade. Both appearances use the same launcher, placement and interactions.

蓝色光剑是 LMC 的经典特色，并未被移除。当前默认使用系列图标；喜欢经典光剑的玩家，可在本地设置 -> 快捷按钮中开启 **启用备用快捷按钮外观**。两种外观共用同一个快捷按钮，位置及交互方式完全一致。

*Native texture reference compositions, not screenshots; 44 x 86 px each. Only the button icon differs. See [asset provenance and reproduction](docs/assets/hud/README.md) and the real [in-game gallery](#screenshots). / 原生纹理合成示意，并非实机截图；每张 44 x 86 像素，仅按钮图标不同。资源来源及复现方式见上方链接。*

<a id="screenshots"></a>

## 📸 Screenshots / 游戏截图

> These real in-game captures retain the original Icon v2 appearance. Current approved artwork uses Icon v3; historical screenshots are preserved without retouching. / 真实实机截图保留拍摄时的 Icon v2 外观，现行正式美术采用 Icon v3；历史截图保留原样，不进行修饰。

Real in-game captures from the accepted core. Paired images show the same feature, not necessarily identical settings, providers or search queries. / 已验收核心的真实实机画面；双语组展示同类功能，不一定采用相同设置、提供者或搜索条件。

### Live scalar editors and precise input / 实时标量编辑与精确输入

| English | 简体中文 |
| --- | --- |
| <img src="docs/screenshots/screenshot_scalar_editors_en.png" width="420" alt="Live scalar editors and precise input"> | <img src="docs/screenshots/screenshot_scalar_editors_zh.png" width="420" alt="实时标量编辑与精确输入"> |

### Inventory launcher and hover actions / 背包快捷按钮及悬停操作

| English | 简体中文 |
| --- | --- |
| <img src="docs/screenshots/screenshot_launcher_en.png" width="420" alt="Inventory launcher and hover actions"> | <img src="docs/screenshots/screenshot_launcher_zh.png" width="420" alt="背包快捷按钮及悬停操作"> |

### Search and favorite settings / 搜索与收藏设置

| English | 简体中文 |
| --- | --- |
| <img src="docs/screenshots/screenshot_search_favorites_en.png" width="420" alt="Search and favorite settings"> | <img src="docs/screenshots/screenshot_search_favorites_zh.png" width="420" alt="搜索与收藏设置"> |

### External provider read-only statistics / 跨模组只读统计

| English | 简体中文 |
| --- | --- |
| <img src="docs/screenshots/screenshot_read_only_panel_en.png" width="420" alt="External provider read-only statistics"> | <img src="docs/screenshots/screenshot_read_only_panel_zh.png" width="420" alt="跨模组只读统计"> |

## 📦 Installation / 安装

- 🎮 [Steam Workshop / 创意工坊](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) - subscribe and enable in tModLoader / 订阅并在 tModLoader 启用。
- 📦 [GitHub Releases / 正式版本](https://github.com/AnakinHuang/LiveModConfig/releases) - install a matching published `.tmod` in the Mods folder / 下载已发行的对应版本并放入 Mods 目录。
- 🛠️ Source / 源码：place `LiveModConfig` under `ModSources`, keep the native `tModLoader.targets`, then Workshop -> Develop Mods -> Build + Reload. / 将同名源码目录放入 ModSources，保留原生 targets 文件，构建并重载。
- Multiplayer / 联机：client-only; other players and the server need not install this mod / 纯客户端，其他玩家及服务器无需安装本模组。

## 📋 Changelog & documentation / 更新日志与文档

[CHANGELOG.md](CHANGELOG.md) / [Release notes / 发行说明](RELEASE_NOTES.md) / [Development Standard / 开发规范](docs/development_standard.md) / [Historical releases / 历史版本](docs/releases/README.md)

[Scalar editor API / 标量控件协议](docs/api_scalar_editor.md) / [Read-only Panel API / 只读面板协议](docs/api_read_only_panel_v1.md) / [Statistics V2 / 统计协议](docs/api_statistics_v2.md) / [HUD & Statistics V1](docs/api_public_v1.md) / [HUD artwork / HUD 示意图与资源来源](docs/assets/hud/README.md)

## 🧩 Anakin's QoL Collection / 同系列模组

<div align="center">

<a href="https://steamcommunity.com/sharedfiles/filedetails/?id=3850056975"><img src="docs/assets/collection/background/background.png" width="720" alt="Anakin's QoL Collection artwork / 模组合集美术"></a>

**Your game. Your control. / 你的游戏，由你掌控。**

*Five independent quality-of-life mods. One consistent experience.*  
*五个独立的体验优化模组，一套统一的游玩体验。*

[🎮 View the collection / 查看合集](https://steamcommunity.com/sharedfiles/filedetails/?id=3850056975)

</div>

- <img src="docs/assets/movement_speed_limiter/icon_small.png" width="30" height="30" alt="MovementSpeedLimiter icon"> <picture><source media="(prefers-color-scheme: dark)" srcset="docs/assets/movement_speed_limiter/title_dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/assets/movement_speed_limiter/title_light.svg"><img src="docs/assets/movement_speed_limiter/title_light.svg" width="316" height="30" alt="Movement Speed Limiter 移动速度限制器"></picture> - [🎮 Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589) / [💻 GitHub](https://github.com/AnakinHuang/MovementSpeedLimiter)
- <img src="docs/assets/opacity_transparency_controller/icon_small.png" width="30" height="30" alt="OpacityTransparencyController icon"> <picture><source media="(prefers-color-scheme: dark)" srcset="docs/assets/opacity_transparency_controller/title_dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/assets/opacity_transparency_controller/title_light.svg"><img src="docs/assets/opacity_transparency_controller/title_light.svg" width="376" height="30" alt="Opacity &amp; Transparency Controller 透明度控制器"></picture> - [🎮 Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669) / [💻 GitHub](https://github.com/AnakinHuang/OpacityTransparencyController)
- <img src="docs/assets/summon_buff_manager/icon_small.png" width="30" height="30" alt="SummonBuffManager icon"> <picture><source media="(prefers-color-scheme: dark)" srcset="docs/assets/summon_buff_manager/title_dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/assets/summon_buff_manager/title_light.svg"><img src="docs/assets/summon_buff_manager/title_light.svg" width="331" height="30" alt="Summon &amp; Buff Manager 召唤与Buff管理器"></picture> - [🎮 Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3854022157) / [💻 GitHub](https://github.com/AnakinHuang/SummonBuffManager)
- <img src="docs/assets/equipment_vanity_switch/icon_small.png" width="30" height="30" alt="EquipmentVanitySwitch icon"> <picture><source media="(prefers-color-scheme: dark)" srcset="docs/assets/equipment_vanity_switch/title_dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/assets/equipment_vanity_switch/title_light.svg"><img src="docs/assets/equipment_vanity_switch/title_light.svg" width="349" height="30" alt="Equipment &amp; Vanity Switch 装备与时装切换器"></picture> - [🎮 Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3854015368) / [💻 GitHub](https://github.com/AnakinHuang/EquipmentVanitySwitch)

All five mods are independently usable; integrations are optional. / 五个模组均可独立使用，联动为可选功能。

## 💬 Feedback & credits / 反馈与致谢

[GitHub Issues](https://github.com/AnakinHuang/LiveModConfig/issues). Thanks to the tModLoader community, [Quick Mod Config](https://github.com/Valks-Terraria-Mods/QuickModConfig) for conceptual inspiration and [Quality of Terraria](https://github.com/487666123/ImproveGame) for native UI interaction patterns. Controls were independently implemented; no third-party source copied. / 感谢 tModLoader 社区、Quick Mod Config 带来的概念启发及 Quality of Terraria 的原生 UI 交互参考；控件独立实现，未复制第三方源码。

## 📜 License / 开源协议

[MIT License](LICENSE). Native game-art references retain their original ownership / 原生游戏美术参考资源保留原有权属。

---

<div align="center">

**Made for players who want to fine-tune Terraria without interrupting the game.**

献给每一位希望不中断游戏、自由调整泰拉瑞亚体验的玩家。

</div>
