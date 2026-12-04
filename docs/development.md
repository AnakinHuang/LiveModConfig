# Development roadmap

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

The maintainer reported all ten v0.1.0 acceptance checks passed. Verify this new revision independently:

1. Build + Reload, no errors/warnings. Enter a world and toggle F8 repeatedly; no pause or stale UI after world exit/reload.
2. Choose ProjectileEffectOpacity; toggle Enabled and test all eight sliders. Verify values, appearance, native config screen and persistence after restart.
3. Singleplayer MovementSpeedLimiter: test server/local mode, -5 to 10 range, 0.1 step. Multiplayer: client configuration only, verify existing synchronization in local mode.
4. Test third-party bool, non-flags enum and ranged number controls; confirm omitted reload-required/unsupported options and empty mods. Verify Chinese/English labels.
5. Drag sliders, release outside the track; verify final saved value and no repeated saves for unchanged values. Test close during drag (already saved values retained).
6. Scroll over lists without changing hotbar; click controls without firing a weapon. Test map, fancy UI, chat and world exit. Verify normal gameplay outside panel.
7. Observe client.log for getter/setter failures; verify failed saves do not repeatedly retry. Check UI at common resolutions and UI scales.

Next: typed numeric input, draggable/resizable window, background opacity and persisted layout; then search/favorites and broader compatibility testing. Multiplayer server editing remains deferred.

## v0.2.1 regression gate

- Maintainer confirmed 26/27 v0.2.0 checks; localization/ordering feedback remains.
- Pull before building. tModLoader can rewrite source HJSON automatically; inspect git status/diff before pulling again. Do not commit generated conflict markers or duplicate localization keys.
- Test both languages, including MovementSpeedControlMode Server/Local labels and tooltips, long CJK/English labels, scope indicators and numeric values.
- Confirm mod internal names are sorted A–Z, configurations of the same mod are adjacent and client comes before server. Confirm first displayed entry is selected and order does not change on reopening.
- Repeat core slider, toggle, save and multiplayer checks. No changes intended to persistence or networking. Native localization resolver is internal and falls back if unavailable.
