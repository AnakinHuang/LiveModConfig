# v1.0.1 compatibility candidate

Baseline: published v1.0.0 plus post-release README links (e8b7588bcd4856ab0c5976073d5f0cdf592082b6). Development branch only. Movement Speed Limiter v2.0.0 candidate: 5d39bf7ac82b8f566f8e21802f54f4a6ca504dd3.

The original filter allowed only SpeedAdjustment among custom UI fields. Extend to six exact public float fields in the two known config classes of MovementSpeedLimiter, with the exact known custom editor type from the same assembly. Continue requiring explicit valid numeric metadata. Existing visibility, reload, read-only and save checks are unchanged. No dependency added; no new localization or UI assets.

## Local integration checks (pending)

- Clean Build + Reload of both mods; no new warnings or HJSON rewrites.
- Close/reopen Live Mod Config; all six fields appear under Local Settings. In single-player and Host & Play host, Server Settings exposes six fields plus ControlMode; ordinary multiplayer guest must not see server config.
- Search by name in both languages, favorite, slide and type each value; native range and step match target mod, including acceleration 0.05.
- Verify both Server/Local modes, live saving, target mod's OnChanged sync, persistence and actual gameplay effects.
- Original v1.1.3 SpeedAdjustment remains discoverable with the same editor; unrelated custom UI remains excluded.
- No extra server dependency; multiplayer clients without Live Mod Config still join normally. No publication until verified.

If even the old SpeedAdjustment or whole config is missing, first close/reopen overlay after reload, clear search and favorites-only filter, and check the correct config scope. If still absent, inspect client.log for discovery warnings and verify loaded mod versions.
