# Release metadata / 发行文档规范

Use `Live Mod Config vX.Y.Z - Update theme` and the same bilingual sections used by [Movement Speed Limiter](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589). Historical notes retain version-specific behavior and assets.

| Version | Title | Notes |
| --- | --- | --- |
| v1.0.0 | Live Mod Config v1.0.0 - Initial Stable Release | [Notes](v1.0.0.md) |
| v2.0.1 | Live Mod Config v2.0.1 - Series Integration | [Notes at source tag](https://github.com/AnakinHuang/LiveModConfig/blob/v2.0.1/RELEASE_NOTES.md) |
| v3.0.0 | Live Mod Config v3.0.0 - Live Extensions & Diagnostics | [Archived notes](v3.0.0.md) |
| v4.1.1 | Live Mod Config v4.1.1 - Series Consolidation | [Current notes](../../RELEASE_NOTES.md) |

## Historical release metadata / 历史发行元数据

Historical titles and notes may be corrected without changing historical tags or binaries. These commands are reference only, not part of the current release.

```powershell
gh release edit v1.0.0 --repo AnakinHuang/LiveModConfig --title "Live Mod Config v1.0.0 - Initial Stable Release" --notes-file docs/releases/v1.0.0.md
```

## Repository About / 仓库简介

Live Mod Config (LMC) - Non-pausing live settings, precise input, search, favorites, safe mode and read-only statistics. Terraria / tModLoader 1.4.4. Client-only. EN/ZH. No extra mod dependencies.

Website: https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384

Topics: `terraria`, `terraria-mod`, `tmodloader`, `tmodloader-mod`.

Repository About is separate from Git commits. Apply this version-neutral metadata via GitHub About or authenticated GitHub CLI:

```powershell
gh repo edit AnakinHuang/LiveModConfig --description "Live Mod Config (LMC) - Non-pausing live settings, precise input, search, favorites, safe mode and read-only statistics. Terraria / tModLoader 1.4.4. Client-only. EN/ZH. No extra mod dependencies." --homepage "https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384"
```

## Series presentation / 系列排版

Use the same bilingual heading order and semantic emoji in current publication documents. Workshop sibling rows: Steam Workshop (🎮) first, GitHub (💻) second, collection (🔗) above; canonical MSL, LMC, OTC, SBM, EVS order excluding self. Preserve individual slogans, warnings, credits, native identity, actual versions and historical evidence. Do not change binaries for page formatting.
