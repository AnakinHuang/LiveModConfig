# Live Mod Config

**Your settings. Your control.**

*Fine-tune without interruption.*

A planned standalone, client-side utility for tModLoader 1.4.4, part of Anakin's QoL Collection. No additional mod dependencies.

## Current status — v0.1.0 development scaffold

This is a read-only discovery prototype, not a working floating editor. Bind F8 (or change the binding in Controls), enter a world, and press it to print candidate counts. Inspect `client.log` for config names and member names. No config values are changed or logged. The prototype has not been compiled or tested in tModLoader yet.

Discovery reads registered config instances via a narrowly isolated reflection lookup of the internal `ConfigManager.Configs` registry. It excludes reload-required members, configs with custom `NeedsReload` overrides, non-editable members, JSON-ignored members, unsupported types, and multiplayer server-side configs. Arbitrary custom UI members are excluded, with a narrow exception for the existing Movement Speed Limiter scalar speed settings. Candidates are bool, int, float, double and enum; numeric ranges, enum validation and conditional options will be addressed before editing is enabled. No eligible entries means the config is omitted. Eligibility is preliminary and does not guarantee a third-party mod applies a setting live.

## Planned

- Non-pausing draggable/resizable floating window, configurable background opacity and UI scale.
- Search, favorites, native localization and last position/page persistence.
- Official `GeneratePopulatedClone` and `SaveChanges` workflow, with validation and throttled saves.
- Preserve server authority; multiplayer server config editing is deferred.
- No required changes to existing mods.

## 中文说明

**你的设置，由你掌控。**

当前为 v0.1.0 只读发现原型，尚未实现浮动编辑窗口。进入游戏后按 F8（可在按键设置中修改），查看聊天框中的候选数量及 `client.log` 内的配置成员名称。不读取输出配置值，不修改任何配置。尚未进行实际编译与运行测试。

只发现已注册的配置实例，过滤需要重载、只读、JsonIgnore、暂不支持的类型及多人联机中的服务端设置。自定义重载条件保守排除；自定义控件默认排除，现有移动速度限制器的数值字段例外。后续实现窗口拖动、缩放、透明度、搜索、收藏、官方配置保存和限频机制。

## Build / 编译

Place this folder in `Documents/My Games/Terraria/tModLoader/ModSources/LiveModConfig`. Open the project in Rider or run tModLoader **Workshop → Develop Mods → Build + Reload**. The csproj uses the adjacent `tModLoader.targets` generated/provided by tModLoader. The default key is F8.

## References / 技术参考

- [tModLoader 1.4.4 ConfigManager](https://github.com/tModLoader/tModLoader/blob/1.4.4/patches/tModLoader/Terraria/ModLoader/Config/ConfigManager.cs)
- [tModLoader 1.4.4 ModConfig](https://github.com/tModLoader/tModLoader/blob/1.4.4/patches/tModLoader/Terraria/ModLoader/Config/ModConfig.cs)
- [Quick Mod Config](https://github.com/Valks-Terraria-Mods/QuickModConfig) — conceptual inspiration; no source copied.

MIT — see [LICENSE](LICENSE).
