# Release Readiness Review - Live Mod Config v0.5.1

> Historical development record. For current v2.0.1 status, see [final review](review-v2.0.1.md). Historical checklists describe their respective candidates.

Baseline: v0.5.0, commit 7d665b968da16447cec2c5400d068bfb7956240c. Maintainer reported 36/36 passing checks, including actual Host & Play, [Better Chat](https://steamcommunity.com/sharedfiles/filedetails/?id=2818520696), large mod pack, and clean HJSON rebuild. Scope: all 26 baseline tracked files, all C# modules, native 1.4.4 config paths, metadata, docs and packaging. Review status: source review complete, local compilation and targeted regression pending; not a published release.

## Findings and decisions

| Severity | Area | Finding / action |
| --- | --- | --- |
| Medium | Numeric validation | Non-divisible ranges such as 0..104 step 10 could snap the upper endpoint back to 100. Preserve both declared endpoints, retain interior snapping, reject invalid proposals at the save boundary. Non-finite active values no longer throw from step buttons; direct input can repair them. |
| Medium | Input | Slider fallback mixed Main.MouseScreen with UI event coordinates and used consumable mouseLeft. Use UserInterface.MousePosition and physical release after native press; preserve focus-loss cancellation. Text outside-click uses same coordinate space. Reject edits during foreign text ownership or vanilla chat. |
| Medium | Lifecycle | Partial overlay initialization or a missing Vanilla: Mouse Text anchor could leave an invisible interactive UI. Guard opening and persistence, always detach on close, close if anchor absent, clear input latches on world unload. |
| Medium | Metadata | MemberInfo.IsDefined on overridden properties does not reliably inherit annotations. Use Attribute.IsDefined with inheritance for supported attributes, including JSON ignore, reload, custom controls, option strings and colors. Retain narrow MovementSpeedLimiter exception. |
| Low | Performance | Favorite key concatenation on each draw and repeated numeric input recalculation on value changes were avoidable. Cache per-row keys, recalculate field size only on width changes, retain cached search and batched list rebuilds. |
| Low | Identity | ConfigDescriptor record comparison could use third-party config equality; use reference identity for active selection. |
| Low | Packaging | Match ignored local artifacts in buildIgnore, preserve MIT license and Client side, no modReferences/weakReferences. Keep canonical HJSON unchanged. Clarify docs and historical acceptance. |

## Architecture and API review

Common/Discovery owns registry and eligibility; Common/Editing owns access, type validation and save; Common/Systems owns keybind and world/input/UI lifecycle; Common/UI owns presentation and local layout. No circular mod dependency, no custom network protocol, no IL/detours, no manually allocated GPU textures or background threads. The registry and localized labels use isolated internal reflection; missing registry fails closed, localization falls back. The native API owns textures, config cloning, reload checks, saving and callbacks. Keep existing public class and binding IDs. Avoid broad structural refactoring after acceptance.

Native references reviewed:
- https://github.com/tModLoader/tModLoader/blob/1.4.4/patches/tModLoader/Terraria/ModLoader/Config/ConfigManager.cs
- https://github.com/tModLoader/tModLoader/blob/1.4.4/patches/tModLoader/Terraria/ModLoader/Config/ModConfig.cs
- https://github.com/tModLoader/tModLoader/blob/1.4.4/patches/tModLoader/Terraria/ModLoader/Config/ConfigAttributes.cs
- https://github.com/tModLoader/tModLoader/blob/1.4.4/patches/tModLoader/Terraria/ModLoader/ModPacket.cs
- https://github.com/tModLoader/tModLoader/blob/1.4.4/patches/tModLoader/Terraria/UI/UserInterface.cs.patch

## Multiplayer review

Host flag is a local visibility/edit policy, not server authentication. Native SaveChanges sends the complete compact serialized config; server checks load-time NeedsReload and both AcceptClientChanges overloads, may modify the pending object, saves accepted config and broadcasts it; rejection is returned to requester. Default AcceptClientChanges permits changes unless the target mod restricts them. This utility cannot protect another mod against requests made by other clients/tools. The native reply hook belongs to the target config; no generic correlated acknowledgement is consumed here. The existing five-second guard is best effort (target value observation or timeout); external editors, server normalization, latency and concurrent changes remain possible. Native ModPacket rejects packets larger than ushort.MaxValue (65,535 bytes including headers); very large configs can fail, and server-mutated replies may differ in size. No custom serialization preflight or interception added: avoid duplicate serialization and protocol assumptions. No optimistic local changes, no automatic retry, no extra server installation required by this client-only mod; target mods retain their own requirements.

## Performance and risk

When closed, no config registry scan, row polling, overlay draws or saves; keyboard state is still polled by the input hook. When open, discovery/search index built once; lists rebuild on relevant changes; visible page row updates may poll getters even when scrolled offscreen. Cost scales with rendered/instantiated controls and third-party getter/serialization/callback costs. During continuous client drag the 200 ms interval is roughly five periodic saves/sec plus endpoint events; each save serializes a full config and writes/reloads via native API, so slow disks or expensive callbacks can stall the game. Server sliders submit on release. No quantitative FPS or memory benchmark was run. Do not promise zero overhead or universal live compatibility.

Residual limitations: internal API version drift; arbitrary third-party getters/setters, custom Clone implementations, JSON converters and OnChanged may throw or mutate other state (native clone/save is not a transaction; no guaranteed rollback); custom NeedsReload/complex types/HSL/flags/custom controls intentionally excluded; custom server administrator auth unsupported; other mods may read raw physical keys; single-line end-editing and sensitive strings not automatically masked; extreme viewports smaller than the nominal 480x320 minimum may clip controls; no automatic retry for rejected requests. Existing local layout schema and favorite IDs remain compatible. No new dependencies or new HJSON strings.

## Release gate

- v0.5.1: build and targeted test below, retain clean working tree and record actual results.
- v0.6 RC: add original blue/gold series icon.png (80x80), icon_small.png (30x30), icon_workshop.png (512x512), bilingual Workshop BBCode, final README screenshots/usage/limitations, release notes and changelog.txt; check assets and package exclusions, MIT license, source link, version/side/languages/categories. Do not claim publication.
- v1.0.0: build final .tmod from clean commit, check actual package contents and installation on a separate client, host/guest with client-only tool, tag matching source, attach final asset, publish existing/new Workshop item as intended, verify subscription, add to collection. No tag or release created in v0.5.1.

## Targeted regression checklist

1. Build + Reload once, no warnings, HJSON unchanged, run static checker.
2. Standard numeric endpoints and non-divisible range fixture (0..104 step10), precise input 104, slider right end, plus at 100; normal speed/opacity/[Bank Buttons](https://steamcommunity.com/sharedfiles/filedetails/?id=3010989007) unchanged. Non-finite active float fixture: step refused, direct finite value repairs if native accepts.
3. Normal slider and physical release outside, UI scale, alt-tab and host preview cancellation; no extra server request when another UI consumes mouse input.
4. Input focus transfer, other text owner, Enter/Esc and [Better Chat](https://steamcommunity.com/sharedfiles/filedetails/?id=2818520696); normal chat after close, unload/reload; missing draw anchor/failed initialization fixture if available.
5. Inherited ReloadRequired/JsonIgnore/custom UI fixtures; normal config discovery and favorites remain unchanged.
6. Host accepted/rejected requests, ordinary guest hidden, timeout guard, client controls independent; no extra packets from Live Mod Config.
7. Search, icons, long string, favorite toggle and layout persistence, repeated open/close and large mod pack logs.
8. Check repository metadata and final review docs. Fixtures not available in normal mod pack can be recorded N/A, not pass. No actual compile/runtime tests performed by reviewer.

## Review verdict

Source-level candidate ready for local v0.5.1 validation. Public release is conditional on the remaining regression, artwork, package and distribution gates. No claim of security certification, measured performance or complete third-party compatibility.

## Maintainer acceptance

All 32 final v0.5.1 checks subsequently passed according to the maintainer. The source freeze is established for v0.6.0; see [RC gate](release-v0.6.0.md) for remaining release resources and actual package validation.
