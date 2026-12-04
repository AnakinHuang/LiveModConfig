# Live Mod Config

**Your settings. Your control.**

*Fine-tune without interruption.*

A standalone client-side utility for tModLoader 1.4.4, part of Anakin's QoL Collection. MIT; no additional mod dependencies.

## Development v0.2.1 — Localization & Ordering Fix

Enter a world and press F8 (rebindable in Controls). Choose a registered configuration on the left. Use toggles, enum cycling, or bounded numeric sliders and step buttons on the right. Changes are applied via the official configuration save API. Press F8 or the close button to dismiss the window.

Only eligible configurations are shown. The discovery registry is accessed via one isolated reflection lookup. ReloadRequired, custom NeedsReload overrides, JSON-ignored/read-only members, complex types and unknown custom UI are omitted; the known Movement Speed Limiter scalar fields are an exception. Numeric members must declare a valid finite Range; flags enums are omitted. Server configurations are available in singleplayer only. No new networking protocol. No per-frame registry scan.

Slider writes are throttled during dragging (200 ms) and the final changed value is submitted on release. Closing the editor during a drag retains already saved values; no unsaved preview is written. Each save uses a fresh populated clone, validates the value, and respects SaveChanges results. Third-party callbacks can still throw or defer their own behavior; universal live compatibility is not guaranteed. An exception after persistence does not guarantee rollback.

The native label/tooltip resolver is used through an isolated adapter, including enum labels and formatting arguments when available; localization keys and raw member names are fallback. Configurations are sorted by mod internal name (A–Z), client scope before server scope, then config name. Typed numeric entry, window dragging/resizing/opacity, search, favorites and complex controls are planned, not implemented.

v0.1.0 passed all ten maintainer acceptance checks. v0.2.0 passed 26/27 maintainer checks, with localization and ordering feedback. v0.2.1 fixes those issues; rebuild and regression testing pending.

## 中文说明

**你的设置，由你掌控。**

进入世界后按 F8 打开非暂停式浮动配置窗口（可在按键设置修改绑定）。左侧选择配置，右侧调整开关、枚举、有显式范围的数值滑块或加减按钮。通过官方 SaveChanges 保存，拖动时约每 200ms 限频提交，松开提交最终值。按 F8 或关闭按钮退出。

只显示已加载且有符合条件设置的模组。过滤需重载、只读、隐藏、复杂类型及不明自定义控件；现有移动速度限制器的数值字段例外。无有效范围的数值与 Flags 枚举暂不显示。联机仅可编辑客户端配置，不修改服务端权限或添加同步协议。第三方模组是否真正即时应用仍取决于其实现。

优先使用原生配置名称、枚举翻译及 Tooltip 解析，按 Mod 内部名称 A–Z 排序，同 Mod 本地配置在前、服务端在后。精确数字键入、窗口拖动/缩放/透明度、搜索、收藏及复杂配置为后续功能。v0.1.0 已通过全部十项验收，v0.2.0 作者验收 26/27，本地化及排序问题在 v0.2.1 修复，尚待重新编译及实测。

## Build / 编译

Place the project in `Documents/My Games/Terraria/tModLoader/ModSources/LiveModConfig`. Use **Workshop → Develop Mods → Build + Reload** or Rider with the adjacent tModLoader.targets.

## References / 技术参考

- [tModLoader 1.4.4 ConfigManager](https://github.com/tModLoader/tModLoader/blob/1.4.4/patches/tModLoader/Terraria/ModLoader/Config/ConfigManager.cs)
- [tModLoader 1.4.4 ModConfig](https://github.com/tModLoader/tModLoader/blob/1.4.4/patches/tModLoader/Terraria/ModLoader/Config/ModConfig.cs)
- [Quick Mod Config](https://github.com/Valks-Terraria-Mods/QuickModConfig) — conceptual inspiration; no source copied.

MIT — see [LICENSE](LICENSE).
