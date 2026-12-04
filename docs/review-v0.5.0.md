# Live Mod Config - v0.5.0 static review

> Historical development record. For current v2.0.1 status, see [final review](review-v2.0.1.md). Historical checklists describe their respective candidates.

Baseline: e67491c166d5cc475204416e10beacbb2ff7450a (v0.4.1, all 31 acceptance checks passed as we reported). Scope: all C# modules, build metadata, localization, docs and license; cross-check tModLoader 1.4.4 config and localization API. This is a source review, not a compiled or measured runtime audit.

## Findings and changes

| Area | Finding | Decision |
| --- | --- | --- |
| Discovery | A thrown attribute/metadata accessor skipped all sibling entries in the same config. | Catch exceptions per member, log type and member, retain other eligible entries. |
| Filtering | Public init-only properties were writable by reflection. The proposed HideInGame/HideForClient attributes are commented-out ideas in 1.4.4, not available API types. | Exclude init-only properties both during discovery and before saving. Keep existing JSON-ignore, custom UI and reload rules; no references to unimplemented attributes. |
| Editor | Pending dictionary relied on potential overridden config equality; timeout read could fail before expiration check. | Reference identity, timeout first; check editability in exception boundary. |
| Input | Another UI could claim text between update and draw. Enter was consumed before rechecking ownership. | Verify owner before consuming Enter or claiming in DrawSelf, cancel our own focus only. |
| Slider | Focus loss could submit a stale mouse position, including a host's uncommitted preview. | Cancel pending drag on loss of focus/text interaction; retain values already saved. Bound thumb on very narrow widths. |
| UI/performance | Prefix clipping measured every possible shorter string; config equality could interfere with search keys. | Binary search measured prefixes; use stable full config names. No per-frame registry scan or list rebuild. |
| Localization | Four recent ordinary values were quoted, unlike native output. | Use existing plain HJSON syntax and tabs; no new keys. |
| Packaging | Existing MIT and client-side build metadata, no dependencies, source-only repository. | Preserve. Final workshop assets, description and release documentation still needed. |

## Invariants retained

- Only active registered configs, no new ModConfig instances during discovery.
- Native GeneratePopulatedClone and SaveChanges; no direct live writes or custom packets.
- Host flag gates multiplayer server settings, server AcceptClientChanges remains authoritative.
- Client/singleplayer sliders use 200 ms throttle, server slider sends on release; no automatic retries.
- Search, favorites, icons and layout persistence; no type expansion.
- Explicit numeric limits and steps, string choice validation, plain hex colors and alpha rules.

## Residual limitations / release disclosures

- Internal registry and native localization reflection depend on tML 1.4.4; discovery fails closed and localization falls back. Other versions require validation.
- A mod may defer applying a value, throw from setters/OnChanged, or have semantic requirements not expressed by metadata. A thrown save callback is not guaranteed to roll back disk state. No blanket compatibility promise.
- Host requests are full snapshots with a best-effort five-second guard, not a correlated acknowledgement. Concurrent external editors can race; server decisions remain native. Dedicated remote admin auth is outside scope.
- Unsupported complex types, custom controls, custom NeedsReload, HSL and flags remain intentionally excluded; raw-keyboard mods may ignore native input ownership. Ordinary text is single-line native end editing, not full selection/caret support. Sensitive values in third-party string configs are not masked automatically.
- Visible config rows still poll active getters to reflect external changes. No measured frame-time or allocation claims; very large configs and extreme UI scales require runtime testing.
- No full local tML runtime or compiler in this review environment; all runtime gates below remain open for v0.5.0.

## Regression gate

1. Clean Build + Reload; check localization diff after the first build; verify English/Chinese keys, no second build due to unnecessary quotes.
2. Normal singleplayer and Host & Play/guest discovery; same mod grouped, reload/hidden/init-only excluded, bad member metadata isolated (use a test fixture if available).
3. [Movement Speed Limiter](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589), [Projectile & Effect Opacity](https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669) and [Bank Buttons](https://steamcommunity.com/sharedfiles/filedetails/?id=3010989007) numeric limits and steps; normal releases save final values, alt-tab during a drag retains last accepted value only; host preview canceled on loss of focus.
4. Native config persistence, server accepted/rejected requests, guest restriction, timeout guard; no extra protocol.
5. Numeric/hex/string input, current values, unchanged Enter, Escape, [Better Chat](https://steamcommunity.com/sharedfiles/filedetails/?id=2818520696), other text ownership, world unload/reload. No stuck input.
6. Search, favorite add/remove, icon fallback, long strings, resizing, opacity and stored layout; no visible regressions.
7. Stress test with existing large mod pack: open/close repeatedly, search quickly, switch configs, edit sliders and check logs. Record actual FPS/frame time if available, no unsupported benchmark claim.
8. Before v1.0: final public README, Workshop description, series artwork, release notes, license/build exclusions, clean tag and packaged .tmod; verify workshop install and client-only behavior.

## References

- https://github.com/tModLoader/tModLoader/blob/1.4.4/patches/tModLoader/Terraria/ModLoader/Config/ModConfig.cs
- https://github.com/tModLoader/tModLoader/blob/1.4.4/patches/tModLoader/Terraria/ModLoader/Config/ConfigManager.cs
- https://github.com/tModLoader/tModLoader/blob/1.4.4/patches/tModLoader/Terraria/ModLoader/Config/ConfigAttributes.cs
- https://github.com/tModLoader/tModLoader/blob/1.4.4/patches/tModLoader/Terraria/ModLoader/LocalizationLoader.cs

Existing independently written UI patterns referenced in README; no third-party source imported in this revision.
