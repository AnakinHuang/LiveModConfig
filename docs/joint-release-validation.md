# Anakin's QoL Collection v2.0.1 - joint release regression

All three individual RC gates were accepted by us: [MSL](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589) 27/27, [LMC](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) 35/35 (the previously unchecked [MSL](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589) integration item was confirmed as passed, not a defect), [LMC](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) button alignment 10/10, [PEOC](https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669) 33/33. Earlier feature gates remain historical. No independently executed runtime or measured benchmark is claimed.

## Release candidates

- [Movement Speed Limiter](https://github.com/AnakinHuang/MovementSpeedLimiter/tree/dev/v2.0.1) - [Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589)
- [Live Mod Config](https://github.com/AnakinHuang/LiveModConfig/tree/dev/v2.0.1) - [Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384)
- [Projectile & Effect Opacity Controller](https://github.com/AnakinHuang/ProjectileEffectOpacity/tree/dev/v2.0.1) - [Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669)

## Final joint gate (pending)

- [ ] Pull all three integration branches, record exact source SHAs; both Python checker modes and git diff --check pass in each repo.
- [ ] Rebuild all three v2.0.1 packages after text-resource changes; clean build/logs, correct versions, icons, HJSON, descriptions, both MIT notices in [PEOC](https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669).
- [ ] Install/load each independently, then all three together; no hard dependencies or extra packets from client-only mods.
- [ ] [MSL](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589) six fields in both scopes, [LMC](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) safe and relaxed modes, exact zero/tenths/endpoints, restore native defaults and independent scopes.
- [ ] [PEOC](https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669) eight values and Enabled in [LMC](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384), 0/100/200, restore defaults preserves all three rule lists; hover previews and game rendering remain normal.
- [ ] Search/favorites, reset confirmation, layout and hotkey/focus, language switch, restart and persistence.
- [ ] Single-player, Host & Play, ordinary guest, independent client settings, dedicated server with [MSL](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589) only; server/local switch and native authorization.
- [ ] [Calamity](https://steamcommunity.com/sharedfiles/filedetails/?id=2824688072)/large modpack play, no noticeable new regression or log exceptions; no claim of measured FPS improvement.
- [ ] Final .tmod package inspection, exact source/package identity and hashes; clean working trees. Verify cross-links and release text.
- [ ] Only after this gate, merge and tag tested source, attach tested binaries, update existing Workshop items and verify subscriptions, then collection.

Links are informational, not dependencies. No new release or tag is created by this document.

## Latest joint test and final text pass

We reported 27/31 joint checks passed before this tooltip and typography refinement: all 8 source/package, 10 combined feature and 9 multiplayer/stability checks. The four publication preparation items remain open. Retest tooltip display and both static checks, rebuild the packages after resource changes, and complete the four remaining items before release. No new gameplay feature or publication.
