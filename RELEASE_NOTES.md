# Live Mod Config v4.1.3 - Documentation & Publication Alignment

**Your settings. Your control.**

*Fine-tune without interruption.*

> v4.1.3 - Documentation & Publication Alignment; source prepared, package validation and publication pending. / 文档与发行规范统一，源码已准备，编译包验收及发行待完成。
>
> Previous GitHub release: v4.1.1; the earlier Workshop update was submitted, but its public availability is not yet verified. / 上一 GitHub 正式版本为 v4.1.1；此前工坊更新已提交，尚未确认公开可用。

## ✨ What's new

- Refine bilingual README, in-game and Workshop descriptions; align feature summaries, usage guidance, compatibility warnings and series links.
- Document LMC as a live tuning tool for players and mod developers, including optional versioned APIs; restore historical HUD reference artwork and provenance without altering the original images.
- Add the original collection background to the README and organize shared artwork layers and fixed frame masters without changing image bytes. Preserve curated in-game screenshots.
- Align maintained API and release documentation, preserve historical evidence, and synchronize the shared Development Standard and publication checks.
- Preserve the accepted gameplay behavior, configuration defaults, public APIs, multiplayer scope and Icon v3 artwork.

## 🇨🇳 中文更新日志

- 完善双语 README、游戏内简介及创意工坊描述，统一功能摘要、使用说明、兼容性警告与系列链接。
- 补充 LMC 面向玩家及模组开发者的实时微调用途及可选版本化 API；无损恢复历史 HUD 示意图及来源说明。
- 在 README 中引用原始合集背景，规范共享美术图层及固定边框母版的命名与归档，不改变图片字节；保留精选实机截图。
- 统一现行 API 与发行文档，保留历史验收证据，同步共享开发规范及发行检查。
- 保留已验收的游戏行为、配置默认值、公共 API、联机安装范围及 Icon v3 正式美术。

## 🛠️ Stability & Compatibility / 稳定性与兼容性

Client-only; other players and servers need not install LMC. Target mods retain their own requirements. Guests always use Safe mode and may request only explicitly permitted supported series server settings, never the protection switch. Reload-required and unsupported complex fields remain excluded. Third-party callbacks can reject or defer requests. In the overlay, Enter submits and outside click/Esc cancels a text draft; Esc-to-close defaults off.

纯客户端；其他玩家及服务器无需安装 LMC，目标模组自身要求不变。访客始终使用安全模式，仅可请求修改明确允许的受支持系列服务端设置，不可修改权限保护开关。需重载及不支持的复杂字段仍被排除。第三方回调可能拒绝或延迟修改。实时窗口内回车提交，点击外部或 Esc 取消文本草稿；Esc 关闭窗口默认关闭。

## 📦 Installation / 安装

[🎮 Steam Workshop / 创意工坊](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) / [📦 Releases / 正式版本](https://github.com/AnakinHuang/LiveModConfig/releases)

After release, update the existing Workshop subscription or install the published `.tmod`. Other players and the server need not install this mod. / 正式发行后，更新原有工坊订阅或安装已发行编译包；其他玩家及服务器无需安装本模组。

## 📋 Validation & release scope / 验收与发行范围

The frozen v4.1.0 Joint III-F core recorded 170/170 accepted LMC automated cases at [`b7836a9`](https://github.com/AnakinHuang/LiveModConfig/tree/b7836a9a9a2d5aa90fbecd6538f1156091643a5b), within the 1,839/1,839 series run; ten native localization paths were EXACT. See the [immutable Core Freeze receipt](https://github.com/AnakinHuang/SummonBuffManager/blob/5c032bc99497c95d462da96e9368b3db2d48c607/docs/core_freeze_v4.1.0_20261210.md) for the evidence and its limits. These are historical core results, not new v4.1.3 tests.

v4.1.0 Joint III-F 冻结核心在上述提交通过本模组 170/170 项自动化用例，系列合计 1,839/1,839，十项原生本地化文件 EXACT。具体证据与边界见不可变核心冻结记录。这些是历史核心验收结果，不是 v4.1.3 新执行的测试。

The v4.1.3 documentation changes retain the previously accepted runtime scope; no new gameplay features are claimed. Shared DS/checker alignment and static document/artwork review are complete. Git tree comparison against the previous release tag confirms unchanged runtime source, native localization and root artwork. Packaged metadata and version changed; a fresh build, complete checker execution, package validation, maintainer sign-off and publication remain pending. Workshop submission and public availability are separate states.

v4.1.3 文档变更继承此前已验收的运行时范围，不宣称新增游戏功能。共享 DS/检查器统一及文档、美术静态审查已完成。与上一发行 Tag 的 Git 文件树比较确认运行时源码、原生本地化及根目录美术不变。打包元数据及版本已变更；重新构建、完整检查器执行、编译包验证、维护者签收与发行仍待完成。工坊提交与公开可用为不同状态。

## 🗂️ Previous release / 上一发行版本

[v4.1.1 GitHub release / GitHub 正式版本](https://github.com/AnakinHuang/LiveModConfig/releases/tag/v4.1.1) / [Archived original release notes / 原始发行说明归档](docs/releases/v4.1.1.md)

The archived notes are preserved byte-for-byte as historical records; their old publication-status wording is not a current availability check. / 归档说明按原始字节保留，历史发行状态措辞不代表当前公开可用性验证。

## 💬 Feedback & Project Links / 反馈与项目链接

[💻 GitHub / 开源项目主页](https://github.com/AnakinHuang/LiveModConfig)

[💬 Issues / 问题反馈](https://github.com/AnakinHuang/LiveModConfig/issues)

[📋 Changelog / 更新日志](https://github.com/AnakinHuang/LiveModConfig/blob/main/CHANGELOG.md)

[📜 MIT License / 开源协议](https://github.com/AnakinHuang/LiveModConfig/blob/main/LICENSE)

## 🧩 Anakin's QoL Collection / 同系列模组

[🔗 View the complete collection / 查看完整合集](https://steamcommunity.com/sharedfiles/filedetails/?id=3850056975)

Thanks to the tModLoader community, Quick Mod Config and Quality of Terraria for inspiration. / 感谢 tModLoader 社区、Quick Mod Config 与 Quality of Terraria 带来的启发。
