# v1.1.0 development validation gate

Baseline: published v1.0.0 with post-release README links (e8b7588bcd4856ab0c5976073d5f0cdf592082b6). Replaces the unpublished v1.0.1 field whitelist candidate; keep that branch as historical work. No changes to core editor, UI, network, localization or artwork.

- [ ] Build + Reload, no warnings, HJSON unchanged.
- [ ] Native ordinary settings remain discoverable; unregistered custom editor and mismatched owner/editor/value type remain hidden.
- [ ] Register a separate third-party test editor without any mod-specific integration in Live Mod Config; duplicate registration succeeds; invalid arguments return false/null; unload/reload does not retain old registrations.
- [ ] Movement Speed Limiter v2.0.0 shows all six local fields; single-player and host show six server fields plus mode; ordinary guest cannot see server config.
- [ ] Search, favorite, exact input, slider, step 0.1, native saving, OnChanged sync and persistence work; old v1.x custom slider is excluded without registration.
- [ ] Existing reload-required, read-only, unsupported types and host permission tests remain valid; no new dependency; LMC and MSL can run separately.
- [ ] Final public docs, release notes, changelog and package validation after functional acceptance. Do not publish before both mods are ready.

See [protocol](scalar-editor-api.md). Static review is not a compilation or runtime test.
