# Release metadata / 发行文档规范

Use `Live Mod Config vX.Y.Z - Update theme` and the same bilingual sections used by [Movement Speed Limiter](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589). Historical notes retain version-specific behavior and assets.

| Version | Title | Notes |
| --- | --- | --- |
| v1.0.0 | Live Mod Config v1.0.0 - Initial Stable Release | [Notes](v1.0.0.md) |
| v2.0.1 | Live Mod Config v2.0.1 - Series Integration | [Notes](../../RELEASE_NOTES.md) |

## Repository About description

Live Mod Config - standalone, non-pausing in-game mod configuration editor for Terraria and tModLoader 1.4.4. Search, favorites, precise input, native configuration saving, English and Simplified Chinese. Client-only, no additional mod dependencies.

The description applies to both the published and integration versions. GitHub repository metadata is independent of Git commits. If the repository connection cannot edit the public metadata, run the following commands from the integration branch with an authenticated GitHub CLI:

```powershell
gh auth status
gh repo edit AnakinHuang/LiveModConfig --description "Live Mod Config - standalone, non-pausing in-game mod configuration editor for Terraria and tModLoader 1.4.4. Search, favorites, precise input, native configuration saving, English and Simplified Chinese. Client-only, no additional mod dependencies."
gh release edit v1.0.0 --repo AnakinHuang/LiveModConfig --title "Live Mod Config v1.0.0 - Initial Stable Release" --notes-file docs/releases/v1.0.0.md
```

Do not move a tag, replace an old binary or publish v2.0.1 yet. Version-specific v2.0.1 tag and binary links in the prepared release notes become active only upon publication. Final publication follows series acceptance.
