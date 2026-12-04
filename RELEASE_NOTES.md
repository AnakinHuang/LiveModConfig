# Live Mod Config v0.7.0 — Final Release Candidate

**Your settings. Your control.**

*Fine-tune without interruption.*

This is the final release candidate before v1.0.0, not a published Steam or GitHub binary release.

## Highlights

- In-game, non-pausing editor for eligible loaded mod settings.
- Search, cross-mod favorites, native icons, movable/resizable window, opacity and persistent layout.
- Checkboxes, numeric controls, enums, declared string choices, single-line strings and plain hex colors.
- Native saving and Host & Play server requests; client-only, no additional dependencies.
- English and Simplified Chinese.

## What's new in v0.7.0

- Integrate the three official blue/gold icons and six real in-game screenshots; finalize the bilingual README and release resource checks.
- Set default/reset background opacity to 75% (previously 85%); retain saved user preferences and restore the search clear button's original text scale.
- Preserve all other accepted v0.5.1 C# source and both HJSON files; no new dependencies, configuration types or networking changes.
- Final local build, targeted regression and package validation remain required before v1.0.0.

## Validation

v0.5.0 passed the maintainer's 36-item regression gate; v0.5.1 passed all 32 final checks. Relative to v0.5.1, only two default-value lines in WindowLayout.cs differ among C# and HJSON files. Final v0.7.0 build, regression and package checks remain separate local gates. No performance benchmark or universal compatibility claim.

## 中文说明

v0.7.0 为正式发布前的最终候选版本。

- 整合三个正式蓝金系列图标及六张实机截图，完善双语 README 与发布资源检查。
- 窗口默认及重置背景不透明度由 85% 调整为 75%，保留已有布局偏好，恢复搜索清除按钮原有文字缩放。
- 其余已验收的 v0.5.1 C# 源码及两份 HJSON 保持不变；无新增依赖、配置类型或联机机制变更。
- 正式发布 v1.0.0 前仍需完成最新本地构建、增量回归及发行包验证。

## Installation / 安装

Build from source using tModLoader 1.4.4 as described in [README](README.md). Published packages will appear under [GitHub Releases](https://github.com/AnakinHuang/LiveModConfig/releases) only after publication.

See [known limitations](README.md#-how-it-works--compatibility) and [final RC checklist](docs/release-v0.7.0.md).
