# Live Mod Config v1.0.0 — Initial Stable Release

**Your settings. Your control.**

*Fine-tune without interruption.*

A lightweight, standalone, non-pausing configuration editor for Terraria and tModLoader 1.4.4. Part of Anakin's QoL Collection.

## Highlights

- Initial stable version of Live Mod Config, promoted from the v0.7.0 candidate accepted by the maintainer (19/19 final checks).
- Non-pausing configuration editor with search, cross-mod favorites, native mod icons and localized controls.
- Supported scalar settings, precise numeric and single-line text input, enum/declared choices and plain hex colors.
- Movable, resizable, lockable window with persistent layout and 75% default background opacity.
- Client-only, native Host & Play approval for eligible server settings, English and Simplified Chinese, MIT, no additional mod dependencies.
- No C# source, HJSON or artwork changes from v0.7.0.

## Getting started

Enable the mod and enter a world. Press the grave/tilde key (normally left of 1; rebindable in Mod Controls). Select a configuration or search for a setting, click a star to favorite it, and use the supported controls to edit eligible values. Enter applies a text draft; Esc or clicking outside cancels it.

## Multiplayer & compatibility

Live Mod Config itself is client-only; other players and the server do not need to install it. Target mods retain their own requirements. Host & Play hosts may request eligible server changes through native approval; ordinary clients do not see server settings in this editor. Reload-required and unsupported complex settings are omitted. Actual application depends on the target mod and tModLoader; universal compatibility and zero performance impact are not claimed.

## Validation

The maintainer reported 36/36 v0.5.0 checks, 32/32 v0.5.1 checks, and 19/19 final v0.7.0 checks, including clean builds, layout persistence, multiplayer behavior and candidate package inspection. v1.0.0 is a metadata/documentation promotion of the accepted candidate. See [final RC validation](https://github.com/AnakinHuang/LiveModConfig/blob/main/docs/release-v0.7.0.md).

## 中文说明

**你的设置，由你掌控。**

*不中断游戏，自由微调。*

- Live Mod Config 首个正式版本，基于维护者最终验收 19/19 通过的 v0.7.0 晋升。
- 非暂停式游戏内配置窗口，支持实时搜索、跨模组收藏、原生模组图标及本地化控件。
- 支持符合条件的标量配置、精确数值及单行文本输入、枚举与限定选项及普通十六进制颜色。
- 窗口可拖动、缩放、锁定，记忆布局，默认背景不透明度 75%。
- 纯客户端；房主通过原生机制请求符合条件的服务端配置。简体中文与英文，MIT，无额外前置依赖。
- 相较 v0.7.0，C# 源码、HJSON 及视觉资源完全不变。

进入世界后按反引号 / 波浪号键（可改键），选择配置或实时搜索，点击星标收藏。使用相应控件调整符合条件的设置。回车应用文本草稿，Esc 或点击外部取消未提交草稿。

本工具本身为纯客户端模组，其他玩家及服务器无需安装；目标模组自身的联机要求不变。需要重载及不支持的复杂配置不会显示，实际应用与授权取决于目标模组及 tModLoader。不保证兼容所有模组或零性能开销。

## Installation / 安装

See the [README](https://github.com/AnakinHuang/LiveModConfig#readme) for installation, usage and known limitations. Distribution links are provided as packages become available.

[Source / 开源项目](https://github.com/AnakinHuang/LiveModConfig) · [Issues / 反馈](https://github.com/AnakinHuang/LiveModConfig/issues) · [Changelog / 更新日志](https://github.com/AnakinHuang/LiveModConfig/blob/main/CHANGELOG.md) · [MIT License](https://github.com/AnakinHuang/LiveModConfig/blob/main/LICENSE)
