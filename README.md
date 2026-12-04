<div align="center">

<img src="./icon.png" width="80" alt="Live Mod Config icon">

# Live Mod Config

**Your settings. Your control.**

*Fine-tune without interruption.*

![Version](https://img.shields.io/badge/version-1.0.0-2563eb)
![tModLoader](https://img.shields.io/badge/tModLoader-1.4.4-blue)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

<img src="./icon_workshop.png" width="480" alt="Live Mod Config artwork">

[Steam Workshop — Subscribe](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) · [English](#why-this-mod) · [简体中文](#中文介绍) · [Releases](https://github.com/AnakinHuang/LiveModConfig/releases) · [Issues](https://github.com/AnakinHuang/LiveModConfig/issues)

Part of Anakin's QoL Collection.

</div>

## Development branch

This branch contains the v1.1.0 scalar editor compatibility API candidate. The stable published version remains v1.0.0. See [developer API](docs/scalar-editor-api.md) and [validation gate](docs/release-v1.1.0.md).

本分支为 v1.1.0 通用标量控件兼容协议开发版，尚未正式发布。

## Why this mod?

In heavily modded Terraria, finding a particular setting can mean opening several menus, scrolling through long configuration pages and returning to the game just to see the result. During a boss fight or while exploring with friends, that interruption makes fine-tuning more cumbersome than it needs to be.

I wanted a small, standalone tool that lets me adjust eligible settings while the world keeps running, without replacing the native configuration system or requiring other mods to depend on it.

That's why I created Live Mod Config.

## ✨ Features

- Non-pausing, in-game floating configuration editor.
- Automatically discovers eligible settings from loaded mods; no per-mod integration required for ordinary supported controls.
- Live search by mod, configuration, setting name or tooltip, with multiple keywords.
- Per-setting favorites across mods, saved locally.
- Compact checkboxes, bounded sliders, step buttons, precise numeric input, enum and explicit string choices, single-line text and RGB/RGBA hex colors.
- Native mod icons, localized labels and tooltips when available.
- Restore defaults for the selected configuration's eligible scalar settings in one confirmed save (including entries hidden by search; not unsupported lists or reload-required settings).
- Movable, resizable window, adjustable background opacity (20–100%, default 75%), locking and reset; remembers layout and last page.
- Client-only; Host & Play hosts may request eligible server settings using native server approval.
- English and Simplified Chinese. No additional mod dependencies.

## 🎮 Getting started

1. Enable Live Mod Config and enter a world.
2. Press the grave/tilde key (`OemTilde`, normally left of 1). Change it in Mod Controls if desired; existing custom bindings are retained.
3. Select a configuration on the left or use the search box. Click a star to add an individual setting to Favorites.
4. Drag a slider, use step buttons, or click a value to edit its current text. Enter applies; Esc or clicking outside cancels unsubmitted value drafts.
5. Select a configuration (not Favorites), click **Restore defaults**, then click **Confirm reset** within five seconds. This restores eligible values using native defaults and the same save/approval pipeline; it does not reset other configurations or unsupported fields.
6. Drag the title bar or bottom-right grip to move or resize. Adjust opacity or lock the window; Reset restores the centered default layout without deleting favorites.
6. Press the bound hotkey, Esc (after releasing active text focus), or × to close.

Search updates while typing, matches the current language and internal names, and is not persisted. Clear it with ×. The last page, layout and favorites are stored in `<tModLoader SavePath>/LiveModConfig/layout.json`.

## 📸 Screenshots / 游戏截图

### In-game Demonstration / 实机演示

<table>
<tr><td><img src="docs/screenshots/demo_1.png" width="400" alt="In-game demonstration 1"></td><td><img src="docs/screenshots/demo_2.png" width="400" alt="In-game demonstration 2"></td></tr>
</table>

### Configuration Interface / 配置界面

<table>
<tr><th colspan="2">English</th></tr>
<tr><td><img src="docs/screenshots/setting_en_1.png" width="400" alt="English configuration interface 1"></td><td><img src="docs/screenshots/setting_en_2.png" width="400" alt="English configuration interface 2"></td></tr>
<tr><th colspan="2">简体中文</th></tr>
<tr><td><img src="docs/screenshots/setting_zh_1.png" width="400" alt="中文配置界面 1"></td><td><img src="docs/screenshots/setting_zh_2.png" width="400" alt="中文配置界面 2"></td></tr>
</table>

All screenshots were captured in-game by the maintainer; updated demonstrations show the accepted pre-reset candidate. Refresh the relevant screenshots after the new restore-defaults UI is accepted.

以上均为维护者提供的游戏内实机截图，可能展示此前保存的窗口偏好。

## Supported settings

| Type | Control |
| --- | --- |
| bool | Checkbox |
| int / float / double with valid explicit Range | Slider and precise input; step buttons |
| Wide ranges (over 10,000 increments) | Precise input and step buttons |
| Ordinary enum / OptionStrings | Cycle declared choices |
| Single-line string | Current-value text input, up to 4096 UTF-16 code units for new values |
| Plain Color | RGB/RGBA hex input and swatch |

Six-digit RGB preserves existing alpha; eight-digit RGBA changes it where allowed. ColorNoAlpha preserves alpha. Unsupported settings are deliberately omitted: reload-required fields, custom NeedsReload configs, JSON-ignored or read-only/init-only members, unsupported custom controls (by default), flags enums, HSL-specific colors, complex collections and nested objects. Custom scalar editors may opt in through the versioned [compatibility API](docs/scalar-editor-api.md); unregistered custom editors remain excluded by default. Single-player users and Host & Play hosts can turn off **Safe filter** in the overlay sidebar to discover eligible unregistered custom scalar fields by type and metadata. This may bypass editor-specific logic, not native saving or server permissions. Guests always use safe filtering, even with a saved off preference; the preference is local and does not affect other clients. Numeric limits and increments follow declared metadata; no guessed range is introduced.

## Multiplayer

| Environment | Client settings | Server settings |
| --- | --- | --- |
| Single-player | Editable | Editable when eligible |
| Host & Play host | Editable | Request native server approval |
| Ordinary multiplayer client | Editable | Hidden by this editor |

Live Mod Config itself does not need to be installed on a server or by other players. Target mods retain their own installation requirements. Remote dedicated-server admin authentication is outside scope. Host visibility is a local UI policy, not server authentication. Actual authorization is controlled by the target mod and tModLoader.

## ⚡ How it works & compatibility

The editor discovers active registered configs and submits validated populated clones through the official `ModConfig.SaveChanges()` API. Client/single-player slider writes are throttled to about 200 ms during dragging, with the final changed value submitted on release; remote server sliders preview locally and submit on release only. Native server replies report acceptance or rejection. A best-effort five-second guard limits stale same-config requests; full config snapshots and native packet-size/concurrency limitations still apply.

No custom network packets, IL patches, manually allocated textures or additional mod dependencies. The registry and label resolver use isolated reflection against tModLoader 1.4.4. Third-party setters, serialization and callbacks determine actual behavior; changes may be deferred or rejected, and exceptions after persistence are not guaranteed to roll back. Unsupported types remain omitted. Some raw-keyboard mods may ignore native focus. Sensitive strings are not masked automatically. Universal compatibility and zero performance impact are not claimed.

The maintainer accepted v0.5.1 after single-player, Host & Play, guest, Better Chat, large mod pack and persistence regression tests. The accepted C# and HJSON files remain unchanged except for the two default/reset background opacity values (85% to 75%). Existing saved preferences are retained. The maintainer also passed all 19 final v0.7.0 checks, including build, multiplayer and candidate package validation. v1.0.0 promotes that accepted implementation without C# or HJSON changes. See the [release readiness review](docs/release-readiness-v0.5.1.md) and [final RC validation](docs/release-v0.7.0.md).

## 📦 Installation

- **Steam Workshop:** [Subscribe on Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384), then enable the mod in tModLoader.
- **Manual:** Download [LiveModConfig.tmod](https://github.com/AnakinHuang/LiveModConfig/releases/latest/download/LiveModConfig.tmod) from the [latest published release](https://github.com/AnakinHuang/LiveModConfig/releases/latest), place it in the tModLoader Mods directory and enable it.
- **From source:** Place the source folder named `LiveModConfig` in `Documents/My Games/Terraria/tModLoader/ModSources/`. Open **Workshop → Develop Mods → Build + Reload**, then enable it.

## 中文介绍

**你的设置，由你掌控。**

*不中断游戏，自由微调。*

在安装了大量模组的泰拉瑞亚中，想修改一个小设置，往往需要层层打开菜单、翻找配置，再回到游戏观察效果。尤其在战斗、探索或联机过程中，反复切换界面实在不够方便。

我想要的只是一个轻量、独立、不暂停世界的配置工具，能够随时微调符合条件的设置，而不替代原生配置系统，也不要求其他模组依赖它。

于是，Live Mod Config 诞生了。

### 主要功能

- 自动发现已加载模组的可编辑配置，无额外前置依赖。
- 游戏内实时搜索、跨模组独立收藏及模组图标。
- 复选框、滑块、加减按钮、精确数值、枚举、限定选项、单行文本和 RGB/RGBA 颜色输入。
- 浮动窗口可拖动、缩放、锁定、重置，背景不透明度 20–100%（默认 75%），自动记忆布局及收藏。
- 简体中文与英文；兼容性允许时使用原生名称及 Tooltip。
- 纯客户端；Host & Play 房主通过原生机制请求修改服务端配置。

### 使用方式

进入世界后按数字 1 左侧的反引号 / 波浪号键打开窗口（可在模组按键设置修改）。左侧选择配置，或通过顶部搜索筛选；点击星标收藏。点击数值或文本，在原值上编辑，回车应用，Esc 或点击外部取消未提交草稿。拖动标题栏移动窗口，右下角调整大小；重置窗口不会删除收藏。

客户端和单人配置滑块约每 200ms 限频保存，松开时提交最终值；联机服务端滑块仅松开后发送请求。普通联机玩家不显示服务端配置，最终授权仍取决于服务器和目标模组。其他玩家及服务器无需安装本工具，但目标模组本身的联机要求不变。

### 兼容性与限制

选择配置页后，可点击「恢复默认值」并在五秒内再次确认，一次恢复该配置中符合条件的标量设置（包括搜索隐藏项）。不重置其他配置、不支持的列表或需重载字段；收藏页不可批量恢复。

需要重载、只读、未知自定义控件（默认）、复杂集合、嵌套对象、Flags 枚举和特殊 HSL 颜色等配置暂不支持。单人及房主可在左侧栏关闭默认开启的「安全过滤」，按字段类型及元数据识别未注册的自定义标量配置；可能绕过其特殊编辑逻辑，但不绕过重载、范围及原生联机授权。普通联机玩家强制开启安全过滤。本地偏好不影响其他客户端。数值遵守原声明范围及步进；超宽范围使用精确输入。普通文本仅支持单行，新值最多 4096 个 UTF-16 代码单元；敏感字符串不会自动遮盖。第三方模组的实际应用时机、保存回调及原生完整配置同步机制存在限制，不保证兼容所有模组或零性能开销。

v0.5.1 已由维护者通过单人、房主及访客联机、Better Chat、大型整合包等回归验收。v0.7.0 已通过全部 19 项最终验收，包括构建、联机及候选发行包验证。v1.0.0 在此基础上晋升为首个正式版本，不修改已验收的 C# 源码、本地化及视觉资源。默认及重置背景不透明度为 75%，已有布局偏好不受影响。可直接在 [Steam 创意工坊订阅](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384)，或从 [GitHub Release](https://github.com/AnakinHuang/LiveModConfig/releases/latest) 下载 [LiveModConfig.tmod](https://github.com/AnakinHuang/LiveModConfig/releases/latest/download/LiveModConfig.tmod) 编译文件。源码编译方法见上方 Installation。

## Changelog / 更新日志

v1.0.0 is the initial stable version, promoted from the accepted v0.7.0 candidate without implementation or artwork changes. See [CHANGELOG.md](CHANGELOG.md), [release notes](RELEASE_NOTES.md) and [review](docs/release-readiness-v0.5.1.md).

v1.0.0 为首个正式版本，基于已通过验收的 v0.7.0 晋升，不修改核心实现及视觉资源。

## 💬 Feedback & credits / 反馈与致谢

Feedback and contributions are welcome through [GitHub Issues](https://github.com/AnakinHuang/LiveModConfig/issues). Thanks to the tModLoader community, [Quick Mod Config](https://github.com/Valks-Terraria-Mods/QuickModConfig) for conceptual inspiration, and [Quality of Terraria](https://github.com/487666123/ImproveGame) for native UI interaction patterns. Controls were independently implemented; no third-party source copied.

Other mods in the series (optional, not dependencies):

- Movement Speed Limiter — [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589) · [GitHub](https://github.com/AnakinHuang/MovementSpeedLimiter)
- Projectile & Effect Opacity Controller — [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669) · [GitHub](https://github.com/AnakinHuang/ProjectileEffectOpacity)

## License / 开源协议

[MIT License](LICENSE).

---

<div align="center">

**Made for players who want to fine-tune Terraria without interrupting the game.**

献给每一位希望不中断游戏、自由调整泰拉瑞亚体验的玩家。

</div>
