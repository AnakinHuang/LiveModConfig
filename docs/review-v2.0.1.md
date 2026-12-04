# LMC v2.0.1 final source audit and release gate

Reviewed all 15 C# files, both HJSON files, configuration and packaging metadata, documentation and the GitHub release baseline. Accepted feature baseline: `e68c9ca77de094da70182129080f3806a3070c03`. Maintainer reports: 27/27 MSL/LMC joint regression (9562eac), 19/19 Safe filter (3692f3d), 24/24 restore defaults (15e381d), 4/4 final UI (e68c9ca), PEOC 33/33 and MSL final 27/27 including integration. These are maintainer-reported results, with overlapping checks, not independently reproduced tests or benchmarks.

## Findings and disposition

| Area | Finding / disposition |
| --- | --- |
| Discovery | Active registry only; per-member and per-config exception isolation; no config instantiation during discovery. Internal ConfigManager.Configs field is verified against 1.4.4; missing registry fails closed. |
| Filtering | Public writable supported scalar fields/properties only, explicit finite numeric range, valid options, no flags/HSL/complex types, JsonIgnore/reload/init-only excluded. Configs overriding NeedsReload excluded as a unit. No named MSL whitelist. |
| Optional protocol | Exact loaded owner/editor/value tuple, concrete ConfigElement type and assembly match. API version 1, idempotent registrations and clear on unload. Declaration, not authentication or proof of custom editor semantics. Independent third-party fixture test remains pending. |
| Safe filter | Default on, preference local, ordinary guests always safe; eligibility and access rechecked at save. Discovery rebuilt on open or effective relaxed-state change. If a mod changes host status while the overlay is open and effective relaxed state stays unchanged, server rows can remain stale until reopening/search rebuild; writes still check access. Dedicated remote admin authentication is outside scope. Test the unusual role-transition scenario separately. |
| Numeric | Canonical float conversion via shortest round-trip text, decimal grid snapping and endpoint preservation; fallback double for extreme ranges, finite checks. No fixed decimal precision. Very tiny steps or extreme floating-point ranges may exceed representable precision. |
| Save/authorization | Populated clone and native SaveChanges; no direct active config mutation by LMC, no custom packets. Host UI policy is not authentication; native server approval remains authoritative. |
| Pending requests | Reference-keyed dictionary, all changed values checked after restore, best-effort five-second guard. Not a correlated server acknowledgement; concurrent full snapshots, server rejection and delayed replies may race. No automatic retry or optimistic local write. |
| Restore defaults | Native serializer reset on a separate clone, then apply eligible scalar changes to another pending clone and save once. Finite in-range defaults retain author precision; NoAlpha preserves alpha. Invalid default aborts; third-party setters/clone/serialization callbacks may alter related members or cause effects, including after persistence. No transactional rollback guarantee. |
| Input/UI | One focused input; physical mouse release, Enter/Esc ownership, IME and close on map/menu/fancy UI. Restore confirmation tied to selected page, filter and timeout; Favorites detaches button. Raw-input mods may bypass native focus. |
| Layout | Bounds and finite checks, local JSON, temporary file replace, unchanged write skipped, preserve favorites/filter on reset. No change to config schemas or hotkey ID. |
| Localization | Native resolver reflection cached by method, fallback to keys/member names. Both HJSON files preserved. |
| Performance | No background threads, no per-frame global registry scan, no custom packets or texture allocation. Overlay indexes on open/filter change, batches list creation and rebuilds search on query changes. Active rows still reflect values and format input display on UI updates; UIList is not virtualized. Favorite marks use repeated small sprite draws, and local saves serialize full config; slider writes throttled to ~200 ms, remote commits on release. Large lists/expensive getters can cost time. No profiler evidence justifies speculative caching or UI rewrites. |
| Lifecycle | Close and clear pending requests on world unload and unload; clear API registrations on unload. Native mod icon assets remain owned by tML. Closed overlay still polls keyboard in PostUpdateInput; no registry scan or row updates when closed. |
| Packaging | Client side; no required or weak mod dependencies; common buildIgnore matches MSL. MIT and conceptual credits retained. |
| Resources | Three original icon blobs, six unique screenshot blobs; current screenshots predate final reset-button revision. Refresh representative images, preserve naming and verify rendered README. |
| Typography | Only two C# files differ from accepted baseline, solely six unavailable-value placeholders and one numeric range separator in ConfigRow plus one ordering comment in LiveConfigUIState (U+2013/U+2014 to ASCII hyphen). Mathematical minus buttons are unchanged. All runtime logic, localization and PNGs unchanged. |

Native source references: [ConfigManager.cs](https://github.com/tModLoader/tModLoader/blob/1.4.4/patches/tModLoader/Terraria/ModLoader/Config/ConfigManager.cs), [ModConfig.cs](https://github.com/tModLoader/tModLoader/blob/1.4.4/patches/tModLoader/Terraria/ModLoader/Config/ModConfig.cs). Configs, GetLocalizedLabel/GetLocalizedTooltip, GeneratePopulatedClone, serializerSettings, native Reset and SaveChanges were checked against those sources. This is a static audit; no independent build or measured performance result.

No demonstrated release-blocking defect in the accepted behavior was found. Keep functional freeze, no speculative refactor. Final visual, exceptional compatibility and package checks remain open; see [API](scalar-editor-api.md), [feature freeze](v2.0.1-feature-freeze.md) and [reset acceptance](restore-defaults-validation.md). Published main, tag and package remain unchanged.

## Final acceptance (pending)

- [ ] Both Python checks, clean Git, six screenshot paths, unique images, three original icons; visually inspect bilingual UI and final reset button present only on config pages.
- [ ] Build + Reload v2.0.1, no errors/warnings or unexpected HJSON modifications; actual .tmod metadata/exclusions checked; separate client/profile installation.
- [ ] Search/favorites, hotkey, UI focus, window layout, opacity/reset, safe preference persistence, min size and bilingual labels; no world pause.
- [ ] Exact zero, +/- across zero, decimal/endpoint/wide range and tiny values, invalid numbers, enum/option strings, free text and colors.
- [ ] Separate third-party registration fixture: valid owner/type, wrong owner/type, duplicate, wrong API version/arguments, unload/reload, unregistered editors; safe/relaxed behavior.
- [ ] Restore current page only, confirm/cancel/timeout, unsupported lists and non-editable fields preserved, off-grid valid defaults, invalid defaults and throwing/linked setters understood; no reset button on Favorites.
- [ ] Single-player, host, guest with saved relaxed preference, remote approval/rejection/pending request handling, role change/reopen, independent client installs and MSL/PEOC integration.
- [ ] Large modpack and UI coexistence, no new log exceptions or noticeable regressions; measure repeatable frame times only if making performance claims.
- [ ] Final screenshots, exact source and package; tag/release and Workshop only after coordinated series acceptance.
