# Live Mod Config v3.0.0 - Live Extensions & Diagnostics

**Your settings. Your control.**

*Fine-tune without interruption.*

## ✨ What's new

- Lower window opacity to 10%; refine outlined pixel +/- icons; use a blue phaseblade launcher below the native trash slot with right-drag positioning and optional inventory-only visibility (on by default); Escape-to-close defaults off; red risk warnings appear only in hover tooltips, with red native Safe Mode row.

- Native client preferences: local debug diagnostics, a configurable blue phaseblade HUD button, optional Escape-to-close, and synchronized Safe mode.
- Red risk-marked generic scalar rows for eligible unverified custom editors when Safe mode is off. Native permissions, reload checks and unsupported-type exclusions remain.
- Preserve native color-tagged setting labels and localized enum choices with width-safe truncation; generically honor author-declared red risk tooltips without changing safety policy.
- Font-independent step symbols and safer localized text fitting for narrow windows.
- Generic Read-only Panel API v1; live read-only pages for registered providers, including Movement Speed Limiter v3.0.0. No hard dependencies.

- Add a versioned optional scalar editor compatibility API; remove the [Movement Speed Limiter](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589)-specific whitelist.
- Add the default-on Safe filter toggle for single-player users and Host & Play hosts. Relaxed mode discovers eligible unregistered custom scalar controls; guests always use safe mode.
- Correct decimal step arithmetic, including exact zero, slider refresh and ordinary float representation, without restricting other mods to a fixed precision.
- Add confirmed restore defaults for the selected configuration's eligible scalar fields using native defaults and a single native save/approval request. Preserve unsupported lists; hide the button in Favorites.
- Center button labels and automatically wrap long overlay tooltips according to screen size and UI scale.
- Consolidate bilingual release resources, series links and static checks. Preserve standalone client-only operation, MIT licensing and no additional mod dependencies.

## 🇨🇳 中文更新日志

- 保留原生设置名称及本地化枚举选项的颜色标签，窄窗口安全截断；通用识别作者声明的红色风险提示，不改变安全策略。
- 窗口最低不透明度降至 10%；统一更小的描边加减图标；蓝色光剑快捷按钮默认仅在物品栏显示（可关闭限制），默认位于垃圾桶下方并支持右键拖动；Esc 关窗默认关闭；红色风险提示仅在悬停时显示，保留原生安全模式红色设置行。

- 原生客户端设置：本地调试日志、可配置的蓝色光剑快捷按钮、可关闭的 Esc 关窗行为及同步安全模式。
- 关闭安全模式后，符合条件的未验证自定义标量控件以红色风险行显示；保留原生权限、重载及不支持类型限制。
- 加减符号采用独立像素绘制，优化窄窗口的本地化文本显示。
- 通用只读面板 API v1：支持注册模组实时只读子页，包括 Movement Speed Limiter v3.0.0；无强制依赖。

- 新增版本化可选标量控件兼容协议，移除 [Movement Speed Limiter](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589) 专属白名单。
- 增加默认开启的安全过滤开关，仅单人及房主可修改。关闭后识别符合条件的未注册自定义标量控件，普通联机玩家始终开启。
- 修复十进制步进、精确零值、滑块刷新及浮点数显示，不限制其他模组的数值精度。
- 新增当前配置标量设置的二次确认恢复默认值功能，使用原生默认值及一次原生保存或授权请求，保留不支持的列表；收藏页隐藏恢复按钮。
- 统一按钮文字居中，并根据屏幕尺寸及 UI 缩放自动换行悬停提示。
- 统一双语发行资源、系列交叉链接及静态检查，保留独立纯客户端架构、MIT 许可及无额外前置依赖。

## 🛠️ Compatibility / 兼容性

Client-only; other players and servers do not need Live Mod Config. Target mods retain their own requirements. Native authorization is authoritative. Safe filter off may bypass custom UI semantics, not native permission or reload checks. Older [Movement Speed Limiter](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589) v1.x custom UI is excluded in safe mode; the v2 series registers its editor. Reset restores eligible scalar defaults only and third-party callbacks may have side effects. Universal compatibility and zero overhead are not claimed.

纯客户端，其他玩家及服务器无需安装 Live Mod Config，目标模组的安装要求不变。最终授权遵循原生机制。关闭安全过滤可能绕过自定义界面逻辑，但不绕过权限或重载检查。旧版 [Movement Speed Limiter](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589) v1.x 自定义控件在安全模式下被过滤，v2 系列通过协议注册。恢复仅涉及符合条件的标量默认值，第三方回调仍可能产生副作用。不保证兼容所有模组或零性能开销。

[Technical review / 技术审查](https://github.com/AnakinHuang/LiveModConfig/blob/v2.0.1/docs/review-v2.0.1.md) / [Scalar editor API / 开发者协议](https://github.com/AnakinHuang/LiveModConfig/blob/v2.0.1/docs/scalar-editor-api.md)

## 📦 Installation / 安装

- 🎮 [Steam Workshop / 创意工坊](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) - subscribe and enable the mod / 订阅后启用模组。
- 📦 [LiveModConfig.tmod / 编译包](https://github.com/AnakinHuang/LiveModConfig/releases/download/v2.0.1/LiveModConfig.tmod) - install the matching version manually / 手动安装对应版本。
- 🛠️ [Source and build instructions / 源码与构建说明](https://github.com/AnakinHuang/LiveModConfig/tree/v2.0.1) - build from the matching source tag / 从对应源码标签构建。

## 🔗 Project links / 项目链接

[💻 GitHub](https://github.com/AnakinHuang/LiveModConfig) / [📦 Releases / 正式版本](https://github.com/AnakinHuang/LiveModConfig/releases) / [💬 Issues / 问题反馈](https://github.com/AnakinHuang/LiveModConfig/issues) / [📋 Changelog / 更新日志](https://github.com/AnakinHuang/LiveModConfig/blob/v2.0.1/CHANGELOG.md) / [📜 MIT License / 开源协议](https://github.com/AnakinHuang/LiveModConfig/blob/v2.0.1/LICENSE)

[🧩 Anakin's QoL Collection / 同系列模组合集](https://steamcommunity.com/sharedfiles/filedetails/?id=3850056975)

Thanks to the tModLoader community, [Quick Mod Config](https://steamcommunity.com/sharedfiles/filedetails/?id=3719994375) and [Quality of Terraria](https://steamcommunity.com/sharedfiles/filedetails/?id=2797518634) for inspiration. / 感谢 tModLoader 社区、[Quick Mod Config](https://steamcommunity.com/sharedfiles/filedetails/?id=3719994375) 与 [Quality of Terraria](https://steamcommunity.com/sharedfiles/filedetails/?id=2797518634) 带来的启发。
