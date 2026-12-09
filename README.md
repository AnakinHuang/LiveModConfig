<div align="center">

<img src="./icon.png" width="80" alt="Live Mod Config icon">

# Live Mod Config 模组实时配置器

> **v4.1.0 Joint Validation Candidate / 联合验收候选** — development branch only. Published version badges, historical screenshots and release text below are retained pending Joint III acceptance and Joint IV v4.1.1 publication. / 以下为历史发行资料，尚未授权正式发行。

**Your settings. Your control.**

*Fine-tune without interruption.*

![Version](https://img.shields.io/badge/version-3.0.0-2563eb)
![tModLoader](https://img.shields.io/badge/tModLoader-1.4.4-blue)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

<img src="./icon_workshop.png" width="480" alt="Live Mod Config artwork">

[🎮 Steam Workshop - Subscribe](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) / [🌐 English](#why-this-mod) / [🇨🇳 简体中文](#中文介绍) / [🧩 Collection](https://steamcommunity.com/sharedfiles/filedetails/?id=3850056975) / [📦 Releases](https://github.com/AnakinHuang/LiveModConfig/releases) / [💬 Issues](https://github.com/AnakinHuang/LiveModConfig/issues)

Part of Anakin's QoL Collection.

</div>

<a name="why-this-mod"></a>

## 💡 Why this mod?

In heavily modded Terraria, finding a particular setting can mean opening several menus, scrolling through long configuration pages and returning to the game just to see the result. During a boss fight or while exploring with friends, that interruption makes fine-tuning more cumbersome than it needs to be.

I wanted a small, standalone tool that lets me adjust eligible settings while the world keeps running, without replacing the native configuration system or requiring other mods to depend on it.

That's why I created Live Mod Config.

## ✨ Features

- Native client preferences: local debug diagnostics, a configurable blue phaseblade HUD button, optional Escape-to-close, and synchronized Safe mode.
- Red risk-marked generic scalar rows for eligible unverified custom editors when Safe mode is off. Native permissions, reload checks and unsupported-type exclusions remain.
- Font-independent step symbols and safer localized text fitting for narrow windows.
- Generic Read-only Panel API v1; live read-only pages for registered providers, including Movement Speed Limiter v3.0.0. No hard dependencies.

- Non-pausing, in-game floating configuration editor.
- Automatically discovers eligible settings from loaded mods; no per-mod integration required for ordinary supported controls.
- Versioned optional scalar editor compatibility API and a default-on Safe filter, adjustable only in single-player or by the Host & Play host.
- Live search by mod, configuration, setting name or tooltip, with multiple keywords.
- Per-setting favorites across mods, saved locally.
- Compact checkboxes, bounded sliders, step buttons, precise numeric input, enum and explicit string choices, single-line text and RGB/RGBA hex colors.
- Native mod icons, localized labels and tooltips when available; long tooltips wrap automatically to fit the UI viewport, with a line budget for exceptionally long text.
- Restore defaults for the selected configuration's eligible scalar settings in one confirmed save (including entries hidden by search; not unsupported lists or reload-required settings). The button is hidden on Favorites.
- Movable, resizable window, adjustable background opacity (10-100%, default 75%), locking and reset; remembers layout and last page.
- Client-only; Host & Play hosts may request eligible server settings using native server approval.
- English and Simplified Chinese. No additional mod dependencies.

## 🎮 Getting started

1. Enable Live Mod Config and enter a world.
2. Press the grave/tilde key (`OemTilde`, normally left of 1). Change it in Mod Controls if desired; existing custom bindings are retained.
3. Select a configuration on the left or use the search box. Click a star to add an individual setting to Favorites.
4. Drag a slider, use step buttons, or click a value to edit its current text. Enter applies; Esc or clicking outside cancels unsubmitted value drafts.
5. Select a configuration (not Favorites, where the button is hidden), click **Restore defaults**, then click **Confirm reset** within five seconds. This restores eligible values using native defaults and the same save/approval pipeline; it does not reset other configurations or unsupported fields.
6. Drag the title bar or bottom-right grip to move or resize. Adjust opacity or lock the window; Reset restores the centered default layout without deleting favorites.
7. Press the bound hotkey, Esc (after releasing active text focus), or X to close.

Search updates while typing, matches the current language and internal names, and is not persisted. Clear it with the native trash icon (the upper-right X closes the window). The last page, layout, safe-filter preference and favorites are stored in `<tModLoader SavePath>/LiveModConfig/layout.json`.

## 📸 Screenshots / 游戏截图

### 🎮 In-game Demonstration / 实机演示

<table>
<tr><td><img src="docs/screenshots/demo_1.png" width="400" alt="In-game demonstration 1"></td><td><img src="docs/screenshots/demo_2.png" width="400" alt="In-game demonstration 2"></td></tr>
</table>

### 🔄 Restore Defaults / 恢复默认值

<table>
<tr><th>English</th><th>简体中文</th></tr>
<tr><td><img src="docs/screenshots/demo_en_3.png" width="400" alt="English restore defaults demonstration"></td><td><img src="docs/screenshots/demo_zh_3.png" width="400" alt="中文恢复默认值演示"></td></tr>
</table>

### ⚙️ Configuration Interface / 配置界面

<table>
<tr><th colspan="2">English</th></tr>
<tr><td><img src="docs/screenshots/settings_en_1.png" width="400" alt="English configuration interface 1"></td><td><img src="docs/screenshots/settings_en_2.png" width="400" alt="English configuration interface 2"></td></tr>
<tr><th colspan="2">简体中文</th></tr>
<tr><td><img src="docs/screenshots/settings_zh_1.png" width="400" alt="中文配置界面 1"></td><td><img src="docs/screenshots/settings_zh_2.png" width="400" alt="中文配置界面 2"></td></tr>
</table>

All screenshots were captured in-game by us, including the new restore-defaults demonstrations. Some images may show earlier UI alignment or saved window preferences.

以上为我们提供的实机截图，新增恢复默认值演示；部分截图可能展示此前的文字对齐方式或已保存的窗口偏好。

## 🧩 Supported settings

| Type | Control |
| --- | --- |
| bool | Checkbox |
| int / float / double with valid explicit Range | Slider and precise input; step buttons |
| Wide ranges (over 10,000 increments) | Precise input and step buttons |
| Ordinary enum / OptionStrings | Cycle declared choices |
| Single-line string | Current-value text input, up to 4096 UTF-16 code units for new values |
| Plain Color | RGB/RGBA hex input and swatch |

Six-digit RGB preserves existing alpha; eight-digit RGBA changes it where allowed. ColorNoAlpha preserves alpha. Unsupported settings are deliberately omitted: reload-required fields, custom NeedsReload configs, JSON-ignored or read-only/init-only members, unsupported custom controls (by default), flags enums, HSL-specific colors, complex collections and nested objects. Custom scalar editors may opt in through the versioned [compatibility API](docs/api_scalar_editor.md); unregistered custom editors remain excluded by default. Single-player users and Host & Play hosts can turn off **Safe filter** in the overlay sidebar to discover eligible unregistered custom scalar fields by type and metadata. This may bypass editor-specific logic, not native saving or server permissions. Guests always use safe filtering, even with a saved off preference; the preference is local and does not affect other clients. Numeric limits require an explicit finite Range. Declared increments are used when present; otherwise the default step is 1 for int and 0.01 for float/double. No guessed range is introduced.

## 🌐 Multiplayer

| Environment | Client settings | Server settings |
| --- | --- | --- |
| Single-player | Editable | Editable when eligible |
| Host & Play host | Editable | Request native server approval |
| Ordinary multiplayer client | Editable | Hidden by this editor |

Live Mod Config itself does not need to be installed on a server or by other players. Target mods retain their own installation requirements. Remote dedicated-server admin authentication is outside scope. Host visibility is a local UI policy, not server authentication. Actual authorization is controlled by the target mod and tModLoader.

## ⚡ How it works & compatibility

The editor discovers active registered configs and submits validated populated clones through the official `ModConfig.SaveChanges()` API. Client/single-player slider writes are throttled to about 200 ms during dragging, with the final changed value submitted on release; remote server sliders preview locally and submit on release only. Native server replies report acceptance or rejection. A best-effort five-second guard limits stale same-config requests; full config snapshots and native packet-size/concurrency limitations still apply.

No custom network packets, IL patches, manually allocated textures or additional mod dependencies. The registry and label resolver use isolated reflection against tModLoader 1.4.4. Third-party setters, serialization and callbacks determine actual behavior; changes may be deferred or rejected, and exceptions after persistence are not guaranteed to roll back. Unsupported types remain omitted. Some raw-keyboard mods may ignore native focus. Sensitive strings are not masked automatically. Universal compatibility and zero performance impact are not claimed.

We passed the 27/27 joint regression with [Movement Speed Limiter](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589), 19/19 Safe filter checks, 24/24 restore-defaults checks and 4/4 final UI checks. [Opacity & Transparency Controller](https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669)'s 33/33 acceptance and [Movement Speed Limiter](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589)'s final 27/27 acceptance also covered Live Mod Config integration. See [technical review](docs/review_v2.0.1.md). We subsequently passed 35/35 final release checks and 10/10 button alignment checks, including final package and visual review. We also completed the three-mod joint regression and tooltip validation. No measured profiling is claimed.

## 📦 Installation

- 🎮 **Steam Workshop:** [Subscribe on Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384), then enable the mod in tModLoader.
- 📦 **Manual:** Download [LiveModConfig.tmod](https://github.com/AnakinHuang/LiveModConfig/releases/latest/download/LiveModConfig.tmod) from the [latest published release](https://github.com/AnakinHuang/LiveModConfig/releases/latest), place it in the tModLoader Mods directory and enable it.
- 🛠️ **From source:** Place the source folder named `LiveModConfig` in `Documents/My Games/Terraria/tModLoader/ModSources/`. Open **Workshop -> Develop Mods -> Build + Reload**, then enable it.

<a name="中文介绍"></a>

## 🇨🇳 中文介绍

**你的设置，由你掌控。**

*不中断游戏，自由微调。*

在安装了大量模组的泰拉瑞亚中，想修改一个小设置，往往需要层层打开菜单、翻找配置，再回到游戏观察效果。尤其在战斗、探索或联机过程中，反复切换界面实在不够方便。

我想要的只是一个轻量、独立、不暂停世界的配置工具，能够随时微调符合条件的设置，而不替代原生配置系统，也不要求其他模组依赖它。

于是，Live Mod Config 诞生了。

### ✨ 主要功能

- 自动发现已加载模组的可编辑配置，无额外前置依赖。
- 可选通用标量控件协议、默认开启的安全过滤，以及当前配置的二次确认恢复默认值功能。
- 游戏内实时搜索、跨模组独立收藏及模组图标。
- 复选框、滑块、加减按钮、精确数值、枚举、限定选项、单行文本和 RGB/RGBA 颜色输入。
- 浮动窗口可拖动、缩放、锁定、重置，背景不透明度 10-100%（默认 75%），自动记忆布局及收藏。
- 简体中文与英文；兼容性允许时使用原生名称及提示，长提示自动换行。
- 纯客户端；Host & Play 房主通过原生机制请求修改服务端配置。

### 🎮 使用方式

进入世界后按数字 1 左侧的反引号 / 波浪号键打开窗口（可在模组按键设置修改）。左侧选择配置，或通过顶部搜索筛选；点击搜索栏右侧垃圾桶图标清空筛选，右上角 X 则关闭窗口；点击星标收藏。点击数值或文本，在原值上编辑，回车应用，Esc 或点击外部取消未提交草稿。拖动标题栏移动窗口，右下角调整大小；重置窗口不会删除收藏。

客户端和单人配置滑块约每 200ms 限频保存，松开时提交最终值；联机服务端滑块仅松开后发送请求。普通联机玩家不显示服务端配置，最终授权仍取决于服务器和目标模组。其他玩家及服务器无需安装本工具，但目标模组本身的联机要求不变。

### 🛠️ 兼容性与限制

选择配置页后，可点击「恢复默认值」并在五秒内再次确认，一次恢复该配置中符合条件的标量设置（包括搜索隐藏项）。不重置其他配置、不支持的列表或需重载字段；收藏页隐藏恢复按钮，不支持跨模组批量恢复。

需要重载、只读、未知自定义控件（默认）、复杂集合、嵌套对象、Flags 枚举和特殊 HSL 颜色等配置暂不支持。单人及房主可在左侧栏关闭默认开启的「安全过滤」，按字段类型及元数据识别未注册的自定义标量配置；可能绕过其特殊编辑逻辑，但不绕过重载、范围及原生联机授权。普通联机玩家强制开启安全过滤。本地偏好不影响其他客户端。数值遵守原声明范围及步进；超宽范围使用精确输入。普通文本仅支持单行，新值最多 4096 个 UTF-16 代码单元；敏感字符串不会自动遮盖。第三方模组的实际应用时机、保存回调及原生完整配置同步机制存在限制，不保证兼容所有模组或零性能开销。

我们已通过 27/27 联合回归、19/19 安全过滤、24/24 恢复默认值及 4/4 最终 UI 验收；[Opacity & Transparency Controller](https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669) 33/33 与 [Movement Speed Limiter](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589) 最终 27/27 验收也覆盖了 Live Mod Config 联动。随后我们通过最终发行验收 35/35 及按钮居中验收 10/10，包含发行包及视觉核对；我们也已通过三模组联合回归及提示优化验收，未进行独立性能基准测量。默认及重置背景不透明度为 75%，已有布局偏好不受影响。可直接在 [Steam 创意工坊订阅](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384)，或从 [GitHub Release](https://github.com/AnakinHuang/LiveModConfig/releases/latest) 下载 [LiveModConfig.tmod](https://github.com/AnakinHuang/LiveModConfig/releases/latest/download/LiveModConfig.tmod) 编译文件。源码编译方法见上方 Installation。

## 📋 Changelog / 更新日志

v2.0.1 consolidates the accepted scalar compatibility API, numeric precision, Safe filter, restore-defaults workflow and series release resources. See [CHANGELOG.md](CHANGELOG.md), [release notes](RELEASE_NOTES.md) and [historical release notes](docs/releases/README.md).

v2.0.1 整合已验收的标量兼容协议、数值精度修复、安全过滤、恢复默认值及系列发行资源。

## 🧩 Anakin's QoL Collection / 同系列模组

[🔗 View the complete collection / 查看完整合集](https://steamcommunity.com/sharedfiles/filedetails/?id=3850056975)

- 🧩 [Movement Speed Limiter](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589) - [💻 GitHub](https://github.com/AnakinHuang/MovementSpeedLimiter) / [🎮 Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589)
- 🧩 [Opacity & Transparency Controller](https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669) - [💻 GitHub](https://github.com/AnakinHuang/OpacityTransparencyController) / [🎮 Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669)

All three mods work independently; integration is optional. / 三个模组均可独立运行，联动为可选功能。

## 💬 Feedback & credits / 反馈与致谢

Feedback and contributions are welcome through [GitHub Issues](https://github.com/AnakinHuang/LiveModConfig/issues).

Thanks to the tModLoader community, [Quick Mod Config](https://github.com/Valks-Terraria-Mods/QuickModConfig) for conceptual inspiration, and [Quality of Terraria](https://github.com/487666123/ImproveGame) for native UI interaction patterns. Controls were independently implemented; no third-party source copied.

## 📜 License / 开源协议

[MIT License](LICENSE).

---

<div align="center">

**Made for players who want to fine-tune Terraria without interrupting the game.**

献给每一位希望不中断游戏、自由调整泰拉瑞亚体验的玩家。

</div>

## v3.0.0 功能

- 原生客户端设置：本地调试日志、可配置的蓝色光剑快捷按钮、可关闭的 Esc 关窗行为及同步安全模式。
- 关闭安全模式后，符合条件的未验证自定义标量控件以红色风险行显示；保留原生权限、重载及不支持类型限制。
- 加减符号采用独立像素绘制，优化窄窗口的本地化文本显示。
- 通用只读面板 API v1：支持注册模组实时只读子页，包括 Movement Speed Limiter v3.0.0；无强制依赖。

### Native text and risk presentation / 原生文本与风险显示

- Preserve native color-tagged setting labels and localized enum choices with width-safe truncation; generically honor author-declared red risk tooltips without changing safety policy.
- 保留原生设置名称及本地化枚举选项的颜色标签，窄窗口安全截断；通用识别作者声明的红色风险提示，不改变安全策略。

Compact rows retain standard [c/RRGGBB:text] colors and ordinary Unicode supported by Terraria fonts. Unsupported inline icons/custom tags may be omitted; search remains plain, complete supported labels remain in hover tooltips, and author-declared risks do not alter Safe Mode permissions.

紧凑设置行保留标准颜色标签及 Terraria 字体支持的 Unicode 字符；不支持的内联图标/自定义标签可能省略，搜索仍用纯文本，悬停提示保留完整受支持名称，作者声明的风险不改变安全模式权限。

### Native section and theme compatibility / 原生分区及主题兼容

LMC mirrors eligible native sections, right-hand page/row background colors, slider colors, supported rich-text titles and leading item icons. The main shell and neutral sidebar do not inherit selected mod colors. Search and favorites show only eligible settings; empty sections are omitted. Red risk presentation takes precedence; custom UI and unrelated rendering stay owned by the original mod.

实时窗口同步可编辑的原生分区、右侧页面/设置行背景、滑块颜色及受支持的富文本标题与物品图标。主窗口和统一侧栏背景不继承所选模组主题。搜索和收藏仅显示可用设置，无空分区，红色风险警示优先，不接管第三方自定义界面。

### HUD launcher / 快捷按钮

<table>
  <tr>
    <td><img src="docs/assets/icon_44x86_hud_launcher.png" width="88" alt="Native trash slot above the Live Mod Config blue phaseblade launcher"></td>
    <td valign="bottom">👈 <strong>Click / 点击</strong></td>
  </tr>
</table>

Default inventory anchor: the Blue Phaseblade launcher is centered beneath the native trash slot. This is a documentation-only composition of native Terraria 1.4.0.1 reference textures, using the launcher's actual normal-state panel colors and dimensions, not a pixel-verified screenshot of the target Stable build. In game, the launcher always uses the installed game's native textures. See [source textures, provenance, and reproducible composition](docs/assets/README.md).

默认定位：蓝色光剑快捷按钮居中显示在原生垃圾桶槽位下方。该示意图由 Terraria 1.4.0.1 原生参考纹理按实际快捷按钮尺寸及正常状态配色程序叠加而成，仅用于文档，并非目标 Stable 版本逐像素验证的实机截图。游戏内始终使用当前安装的原生纹理。详见[原始资源、来源及合成方法](docs/assets/README.md)。
