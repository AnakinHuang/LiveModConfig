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
