# Development roadmap

> Historical development record. The [v2.0.1 review](review_v2.0.1.md) describes that version only. See [current release notes](../RELEASE_NOTES.md), [release index](releases/README.md) and [current shared standard](development_standard.md) for present release scope. Historical checklists describe their respective candidates, not current gates.

## First gate

1. Build + Reload on the installed tModLoader 1.4.4 stable build.
2. Press F8 in a world. Check counts and client.log. No crash on reload/unload.
3. Confirm ProjectileEffectOpacity exposes Enabled and eight opacity sliders, while its lists are omitted.
4. Confirm MovementSpeedLimiter exposes scalar speed settings and the server mode enum in singleplayer; server settings are omitted in multiplayer.
5. Check that mods with no eligible members disappear, disabled mods are absent, and ReloadRequired fields never appear.
6. Confirm nothing writes other mods' JSON or invokes OnChanged during discovery.

## Next gate

Implement native UserInterface/UIState overlay and scalar editors; use fresh populated clones and official SaveChanges. Validate ranges, increments, finite numeric values, enum values, and save results before enabling edits. Do not bypass custom reload logic or server authorization. Cache descriptors only for a loaded session. Refresh on world/UI changes and dispose state on unload. Keep the world running; consume mouse interactions over the panel, not global keyboard input. Add drag, resize, opacity, search and favorites incrementally. Do not implement unsupported placeholder controls.

## v0.2.0 acceptance gate

We reported all ten v0.1.0 acceptance checks passed. Verify this new revision independently:

1. Build + Reload, no errors/warnings. Enter a world and toggle F8 repeatedly; no pause or stale UI after world exit/reload.
2. Choose ProjectileEffectOpacity; toggle Enabled and test all eight sliders. Verify values, appearance, native config screen and persistence after restart.
3. Singleplayer MovementSpeedLimiter: test server/local mode, -5 to 10 range, 0.1 step. Multiplayer: client configuration only, verify existing synchronization in local mode.
4. Test third-party bool, non-flags enum and ranged number controls; confirm omitted reload-required/unsupported options and empty mods. Verify Chinese/English labels.
5. Drag sliders, release outside the track; verify final saved value and no repeated saves for unchanged values. Test close during drag (already saved values retained).
6. Scroll over lists without changing hotbar; click controls without firing a weapon. Test map, fancy UI, chat and world exit. Verify normal gameplay outside panel.
7. Observe client.log for getter/setter failures; verify failed saves do not repeatedly retry. Check UI at common resolutions and UI scales.

Next: typed numeric input, draggable/resizable window, background opacity and persisted layout; then search/favorites and broader compatibility testing. Multiplayer server editing remains deferred.

## v0.2.1 regression gate

- We confirmed 26/27 v0.2.0 checks; localization/ordering feedback remains.
- Pull before building. tModLoader can rewrite source HJSON automatically; inspect git status/diff before pulling again. Do not commit generated conflict markers or duplicate localization keys.
- Test both languages, including MovementSpeedControlMode Server/Local labels and tooltips, long CJK/English labels, scope indicators and numeric values.
- Confirm mod internal names are sorted A-Z, configurations of the same mod are adjacent and client comes before server. Confirm first displayed entry is selected and order does not change on reopening.
- Repeat core slider, toggle, save and multiplayer checks. No changes intended to persistence or networking. Native localization resolver is internal and falls back if unavailable.

## v0.3.0 acceptance gate

v0.2.1 passed all 19 checks as we reported. Repeat core discovery, ordering, localization, server restrictions, and save tests. New tests:

- Move by title only; resize by grip only; release outside window, alt-tab during drag, and ensure controls do not fire weapons or switch hotbar. Lock prevents both gestures, unlock restores them; reset restores 620x500, 85% opacity, default position (clamped to viewport).
- Test 20-100% background opacity, readable text and sliders, no change to projectile opacity. Change screen resolution/UI scale, ensure window remains recoverable. Reopen and restart; verify position, size, opacity, lock and last eligible config; missing config falls back. Corrupt layout JSON should warn and load defaults.
- Boolean rows are compact; clicking once changes one value, native config remains synchronized. Enum localization unchanged. Numeric input accepts finite in-range values, respects step, Enter commits and Esc/outside click cancels; invalid/out-of-range input does not save. Test decimals, negative numbers, input focus loss, IME, chat and closing the overlay while editing. Keyboard skill suppression by third-party mods is not guaranteed.
- Confirm no change to config discovery, save API, server rules or 200 ms throttle. No writes to layout on every drag frame; check client.log for warnings.

Independent UI/font scaling remains deferred; resize adjusts layout dimensions, not Terraria's global UI scale. Search and favorites follow after UI regression tests.

## v0.3.1 focused regression

- Confirm checkbox unchecked/checked renders within its 22px bounds, one click on checkbox or row changes one value, tooltip and native config reflect it. Test multiple mods.
- Test moving by title and resizing by grip, release outside, lock/unlock, reset and screen bounds. Test with [Better Chat](https://steamcommunity.com/sharedfiles/filedetails/?id=2818520696) and other enabled UI mods.
- Escape closes overlay when no number is focused; while editing, first Escape cancels only the draft, second Escape closes overlay. Check no accidental inventory toggle, and native Escape behavior returns after release/close.
- Repeat remaining v0.3.0 checks, especially typed numeric entry and persistence. No changes to config validation/save/discovery/networking. Actual tModLoader compilation and runtime verification required.

## v0.3.2 targeted regression

The reported v0.3.0 screenshot showed oversized check strokes; 0.3.1 already switched to bounded rectangles. Verify current head, not the older build. Test toggles by clicking both text and square; check exactly one change per press. Drag title and resize grip at different UI scales, including release outside. Test Enter while typing (including held Enter), Esc cancel then Esc close, focus transfer, and regular chat after close, both with and without [Better Chat](https://steamcommunity.com/sharedfiles/filedetails/?id=2818520696). Verify sliders, enums, opacity and server restrictions remain intact. No new dependency; references: [ImproveGame](https://steamcommunity.com/sharedfiles/filedetails/?id=2797518634) OptionToggle, SUIPanel and SUIEditableText, and tModLoader ExampleDraggableUIPanel. Compilation/runtime pending.

## v0.3.3 targeted regression

Our reported 23/24 v0.3.2 checks passed; wide-range [Bank Buttons](https://steamcommunity.com/sharedfiles/filedetails/?id=3010989007) positions were the remaining slider concern. Source: https://github.com/patmanf/tmod-bank-buttons/blob/main/Config.cs (Range 0..int.MaxValue, Increment 10, defaults 570/230). Verify that these rows show direct input with step buttons, no absolute slider, correct range hint, and that +/- change by 10. Set the actual defaults manually if a previous drag moved the bank UI offscreen. Confirm opacity 0..100 step 1, speed -5..10 step .1 and other ordinary sliders remain unchanged. Verify resize grip is clear and contained, hover and locked state work and gestures behave at different UI scales. No changes to validation, storage, networking or focus handling. The 10,000 increment cutoff is a UI policy, not a new validation limit. v0.3.3 pending compilation/runtime tests.

## v0.3.4 acceptance gate

We confirmed all 45 general v0.3 and 15 targeted v0.3.3 checks. Verify clean build, first/reset centered at different UI scales, persisted custom positions, default OemTilde binding on a fresh profile or per-mod binding reset, existing custom binding retained, no chat/text focus conflict. Host & Play: host sees eligible server configs, guest does not; host edits MovementSpeedLimiter server mode/value, server syncs all clients, guest personal controls still work. Server sliders preview during drag and send once on release. Test rapid repeated edits to the same config; await active value or guard expiry, verify no optimistic writes; test native rejection message using a config whose AcceptClientChanges rejects a request. The five-second guard is best effort, not a correlated acknowledgement; no automatic retry. Dedicated remote admins remain hidden unless natively flagged as host; no new authentication or networking. Server approval is always authoritative. Sources: tModLoader 1.4.4 ModConfig.SaveChanges, ConfigManager.HandleInGameChangeConfigPacket and ExampleMod AcceptClientChanges showcase.

## v0.4.0 acceptance gate

We confirmed all 22 v0.3.4 checks, closing the v0.3.x milestone. Test search by mod display/internal names, config names, setting names and tooltips in both languages; multiple words, case, CJK IME, no results, clear, input focus and Enter/Esc with [Better Chat](https://steamcommunity.com/sharedfiles/filedetails/?id=2818520696). Search is live and transient; matching rows in the selected config only; switching page releases focus. Test favorite star separately from checkbox/slider/enum; cross-mod groups, add/remove, restart, missing/disabled mod and host/guest visibility, reset layout preserving favorites. Check numeric input and normal chat after search. Test OptionStrings declared choices, unknown current choice, Color #RRGGBB/#RRGGBBAA, alpha retention, ColorNoAlpha, malformed hex and native config persistence. HSL-specific colors and arbitrary strings intentionally omitted. Test search/list rendering at minimum window size and UI scale; large mod lists should not rebuild while idle. Host request behavior and slider limits unchanged. No new dependencies. Source-only verification pending local tML build/runtime.

## v0.4.1 acceptance gate

v0.4.0 passed all 44 checks. Verify small icons, standard icon fallback, no-icon layout, full captions/tooltips, client/server grouping and list clicks. Verify outlined favorite star (both states), no clipping or duplicate toggle. Numeric and color input should prefill complete current values, retain validation/step behavior, display the end of long drafts, and not save unchanged values. Search retains the current query. Free-form string fields (e.g. chat title and translation language code) should display and allow editing, empty strings, whitespace and CJK, with Enter applying, Escape/outside click canceling; no chat opening. Test restricted OptionStrings, ReloadRequired/custom UI/read-only filters, host permissions, persistence, and [Better Chat](https://steamcommunity.com/sharedfiles/filedetails/?id=2818520696). New free-text values are single line and capped at 4096 UTF-16 code units; existing longer values are not truncated. Text editing remains native end-of-string editing, not a full caret/selection editor. No additional dependencies. Compile/runtime pending.

## Localization source format (v0.5.0 onward)

Match the tModLoader-generated HJSON: tab indentation, unquoted ordinary single-line strings, existing ordering/blank lines, and final newline. Quote only when required by HJSON syntax, preserve multiline syntax and placeholders. Do not apply JSON.stringify to ordinary localization text. Check both language files for equivalent keys. Do not ignore Localization/ or commit generated merge markers. After a local build, inspect git diff -- Localization/; if the serializer made legitimate changes, commit canonical formatting deliberately. Pull before building. We should verify that Build + Reload does not rewrite these files; static checks cannot guarantee the serializer round trip on all tML builds.

## v0.5.0 acceptance gate

v0.4.1 passed all 31 checks. See review_v0.5.0.md for targeted and release regression checks. No new configuration types, networking protocol or dependencies.

## v0.5.1 release-readiness gate

We confirmed all 36 v0.5.0 checks, including canonical HJSON first-build behavior. Review [release_readiness_v0.5.1.md](release_readiness_v0.5.1.md). No new features, dependencies, or HJSON keys. Pull, build once, verify git status and run targeted regression before moving to artwork and release packaging. Use `python docs/check_release.py` for the static repository checks; it does not compile C# or inspect the .tmod.

## v0.6.0 release candidate

Our reported v0.5.1 passed all 32 final checks. Freeze C# and canonical HJSON. See [RC gate](release_v0.6.0.md). Public docs and metadata are prepared; actual artwork, screenshots and build/distribution verification are separate gates. No Steam publication or Git tag performed.

## v0.7.0 final release candidate

See [final RC gate](release_v0.7.0.md). Integrate official artwork and six real screenshots, finalize README and static checker, and change only the WindowLayout default/reset opacity from 85 to 75 relative to v0.5.1. Existing layout preferences are retained; search clear text scale remains 0.85f. No new functionality or dependencies. We subsequently reported 19/19 final validation checks passed, including the actual candidate build, regression and package verification.

## v1.0.0 initial stable release

Promote accepted v0.7.0 to v1.0.0 by updating version metadata and public release documents only. C# source, HJSON, artwork, Workshop description, build exclusions and static checker are unchanged. Build the actual v1.0.0 package from the clean matching commit, verify it, tag the source and publish to GitHub and Steam. Record actual distribution links after publication.
