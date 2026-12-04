# Live Mod Config

**Your settings. Your control.**

*Fine-tune without interruption.*

A standalone client-side utility for tModLoader 1.4.4, part of Anakin's QoL Collection. MIT; no additional mod dependencies.

## Development v0.5.1 — Release Readiness Review

Enter a world and press the grave/tilde (`OemTilde`) key (rebindable in Controls). Choose a registered configuration on the left. Use compact checkboxes, enum cycling, or bounded numeric sliders and step buttons on the right. Click an editable value to edit its current text; Enter applies, Esc or an outside click cancels. Changes are applied via the official configuration save API. Press the configured hotkey, Escape or the close button to dismiss the window. Escape releases an active input first. Search filters eligible mod/config/member names and localized tooltips; clear with ×. Click a row's star to favorite it; the Favorites page groups settings across mods. Search is session-only; favorites and last page persist. The mod list displays loaded small icons or scaled standard icons when available. Favorite stars have a dark outline. Editable fields start with the full current value; unchanged drafts are not saved.

Only eligible configurations are shown. The discovery registry is accessed via one isolated reflection lookup. ReloadRequired, custom NeedsReload overrides, JSON-ignored/read-only/init-only members, complex types and unknown custom UI are omitted; the known Movement Speed Limiter scalar fields are an exception. Numeric members must declare a valid finite Range; ranges with more than 10,000 increments use direct input and step buttons instead of an absolute slider. Their declared limits remain unchanged. Flags enums are omitted. Explicit OptionStrings choices cycle through the declared options. Plain Color values use #RRGGBB or #RRGGBBAA input with a swatch; six digits preserve alpha, and ColorNoAlpha disallows editing alpha. Ordinary single-line strings are editable, with a 4096 UTF-16 code-unit limit on new values; whitespace and Unicode are preserved. HSL-specific colors and complex objects remain omitted. Server configurations are available in singleplayer and to the Host & Play host identified by the native host flag. Ordinary multiplayer clients remain hidden. Server requests use the native SaveChanges and AcceptClientChanges flow; the target mod and server retain authority. Remote sliders send on release only. Native chat reports acceptance or rejection. One outstanding request per config is guarded until the requested value is observed or five seconds elapse; this is a best-effort stale-snapshot guard, not a reply acknowledgement. No new networking protocol. No per-frame registry scan.

Slider writes are throttled during dragging (200 ms) and the final changed value is submitted on release. Closing the editor or losing focus during a drag retains already saved values; no unsaved preview is written. Invalid member metadata is isolated to the member. Each save uses a fresh populated clone, validates the value, and respects SaveChanges results. Third-party callbacks can still throw or defer their own behavior; universal live compatibility is not guaranteed. An exception after persistence does not guarantee rollback.

The native label/tooltip resolver is used through an isolated adapter, including enum labels and formatting arguments when available; localization keys and raw member names are fallback. Configurations are sorted by mod internal name (A–Z), client scope before server scope, then config name. The initial and reset window position is centered; saved custom positions are preserved. Drag the title bar or resize using the bottom-right grip; use the toolbar to change background opacity (20–100%), lock/unlock move/resize, or reset the layout. The layout and last config are stored locally in `<tModLoader SavePath>/LiveModConfig/layout.json`. Missing selections fall back to the first eligible config. Text and control contrast are retained; independent font/UI scaling and complex controls are outside the initial release scope.

v0.1.0 passed all ten maintainer acceptance checks. v0.2.0 passed 26/27 maintainer checks, with localization and ordering feedback. v0.2.1 passed all 19 maintainer regression checks. v0.3.0 received feedback on checkbox rendering/clicking, dragging and Escape; v0.3.2 passed 23/24 maintainer checks, including Better Chat; v0.3.3 passed all 60 reported acceptance checks (45 general and 15 targeted). v0.3.4 passed all 22 maintainer checks. v0.4.0 passed all 44 maintainer checks. v0.4.1 passed all 31 maintainer checks. v0.5.0 passed all 36 maintainer checks. v0.5.1 final source review completed; local build and targeted regression pending. Existing F8 bindings are retained; reset this mod's binding or manually assign the new default.

## 中文说明

**你的设置，由你掌控。**

进入世界后按波浪号 / 反引号键（数字 1 左侧） 打开非暂停式浮动配置窗口（可在按键设置修改绑定）。左侧选择配置，右侧使用复选框、枚举切换、滑块或加减按钮。点击可输入值保留原值编辑，回车应用，Esc 或点击外部取消。通过官方 SaveChanges 保存，拖动时约每 200ms 限频提交，松开提交最终值。按已绑定快捷键、Esc 或关闭按钮退出；Esc 优先退出当前输入。顶部实时搜索匹配模组、配置、成员内部名称、本地化名称及提示，× 清空。点击设置旁星标收藏，收藏页按模组分组；收藏及上次页面持久化，搜索词不持久化。列表显示可用的模组小图标或缩小标准图标，收藏星标带深色描边。所有输入框保留完整原值，未改动确认不提交。

只显示已加载且有符合条件设置的模组。过滤需重载、只读、init-only、隐藏、复杂类型及不明自定义控件；现有移动速度限制器的数值字段例外。无有效范围的数值与 Flags 枚举暂不显示；超过 10,000 个步进的数值使用精确输入及加减按钮，不改变原始范围。新增明确 OptionStrings 字符串选项及普通 Color 十六进制 RGB/RGBA 编辑，六位保留 Alpha，ColorNoAlpha 不允许改变 Alpha；普通单行字符串可编辑，新值最多 4096 个 UTF-16 代码单元，保留空格和 Unicode；HSL 特殊颜色及复杂对象仍暂不显示。单人及 Host & Play 房主可编辑服务端配置，普通联机玩家仍隐藏。联机服务端滑块仅松开后发送请求，沿用原生 SaveChanges / AcceptClientChanges；由服务器决定，聊天框显示回复。不修改服务端权限或添加同步协议。同一配置请求在目标值同步或 5 秒后才允许再次提交（尽力避免旧快照覆盖，不是精确回执）。第三方模组是否真正即时应用仍取决于其实现。

优先使用原生配置名称、枚举翻译及 Tooltip 解析，按 Mod 内部名称 A–Z 排序，同 Mod 本地配置在前、服务端在后。首次打开及重置窗口默认居中，已保存的自定义位置保留。标题栏拖动、右下角调整尺寸、背景不透明度、锁定及重置布局，自动记忆窗口及上次配置。独立字体/UI 缩放及复杂配置不在首发范围。v0.1.0 已通过全部十项验收，v0.2.0 作者验收 26/27，v0.2.1 全部 19 项验收通过，v0.3.0 作者反馈复选框、拖动及 Esc 问题；v0.3.2 作者验收 23/24（含 Better Chat）；v0.3.3 作者验收 60/60（45 项综合、15 项专项）。v0.3.4 作者验收 22/22，v0.4.0 作者验收 44/44，v0.4.1 作者验收 31/31，v0.5.0 作者验收 36/36，v0.5.1 最终源码审查完成，待编译及专项回归。已有 F8 绑定不会被强制覆盖，可单独重置本模组绑定。

## Build / 编译

Place the project in `Documents/My Games/Terraria/tModLoader/ModSources/LiveModConfig`. Use **Workshop → Develop Mods → Build + Reload** or Rider with the adjacent tModLoader.targets.

## References / 技术参考

- [tModLoader 1.4.4 ConfigManager](https://github.com/tModLoader/tModLoader/blob/1.4.4/patches/tModLoader/Terraria/ModLoader/Config/ConfigManager.cs)
- [tModLoader 1.4.4 ModConfig](https://github.com/tModLoader/tModLoader/blob/1.4.4/patches/tModLoader/Terraria/ModLoader/Config/ModConfig.cs)
- [Quick Mod Config](https://github.com/Valks-Terraria-Mods/QuickModConfig) — conceptual inspiration; no source copied.

MIT — see [LICENSE](LICENSE).

### Input compatibility / 输入兼容性

v0.3.2 follows native UI event and text ownership patterns also used by [Quality of Terraria](https://github.com/487666123/ImproveGame/tree/1.4.4/UIFramework/SUIElements). It uses independently written controls, no additional mod dependency. Better Chat passed maintainer regression testing; other input mods still require individual validation. Numeric input claims only its own text focus; raw keyboard readers in other mods are not guaranteed to respect it.

数值输入参考 Quality of Terraria 的原生输入焦点设计，独立实现，无新增依赖。Better Chat 已通过作者回归测试；其他输入模组仍需单独验证。无法保证直接读取物理键盘状态的第三方技能全部被屏蔽。

## Stability review / 稳定性审查

See [v0.5.0 review](docs/review-v0.5.0.md) for the static audit, decisions, known limitations and release gates. No new feature types or dependencies in this milestone.

本阶段不增加配置类型或依赖；静态审查、限制及发布门槛见上述文档。

## Release readiness / 发布准备

See [v0.5.1 final review](docs/release-readiness-v0.5.1.md). Multiplayer visibility is a UI policy, not server authentication: a target mod may allow all clients via its native AcceptClientChanges implementation. The native packet carries a whole config and has a size limit; overlapping external edits and slow/rejected requests remain subject to the native protocol. No new network hooks are introduced. Final icons, Workshop description, release candidate build and public distribution verification remain v0.6+/v1.0 gates.

联机可见性是本工具的 UI 策略，不是服务器认证；最终由目标模组及原生协议决定。完整配置网络快照存在大小及并发限制。v0.6+ 仍需完成图标、创意工坊描述、候选版本构建和分发验证。
