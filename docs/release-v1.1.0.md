# v1.1.0 development validation gate

> Historical development record. For current v2.0.1 status, see [final review](review-v2.0.1.md). Historical checklists describe their respective candidates.

Baseline: published v1.0.0 with post-release README links (e8b7588bcd4856ab0c5976073d5f0cdf592082b6). Replaces the unpublished v1.0.1 field whitelist candidate; keep that branch as historical work. The compatibility protocol, decimal precision fix and optional Safe filter toggle change discovery, numeric editing, UI and localization; no network or artwork changes.

- [ ] Build + Reload, no warnings, HJSON unchanged.
- [ ] Native ordinary settings remain discoverable; unregistered custom editor and mismatched owner/editor/value type remain hidden.
- [ ] Register a separate third-party test editor without any mod-specific integration in Live Mod Config; duplicate registration succeeds; invalid arguments return false/null; unload/reload does not retain old registrations.
- [ ] [Movement Speed Limiter](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589) v2.0.0 shows all six local fields; single-player and host show six server fields plus mode; ordinary guest cannot see server config.
- [ ] Search, favorite, exact input, slider, step 0.1, native saving, OnChanged sync and persistence work; old v1.x custom slider is excluded without registration.
- [ ] Existing reload-required, read-only, unsupported types and host permission tests remain valid; no new dependency; Live Mod Config and [Movement Speed Limiter](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589) can run separately.
- [ ] Final public docs, release notes, changelog and package validation after functional acceptance. Do not publish before both mods are ready.

See [protocol](scalar-editor-api.md). Static review is not a compilation or runtime test.

## Numeric precision regression (our report, [Movement Speed Limiter](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589) integration)

- [ ] Enter 0 from negative and positive values for float ranges -5..10 and -0.9..5, step 0.1: stored float is exactly zero; text and slider reflect the accepted value.
- [ ] Enter -1, 0.1, -0.1, 1.3, endpoints; no residual scientific notation for ordinary tenths. Repeat plus/minus across zero and drag/release. Check server approval and persistence.
- [ ] Other numeric types/ranges: int, double, fractional offset grid, non-divisible endpoints, small legitimate values, wide range and invalid input. Never globally round all values to a fixed decimal precision.

Float metadata and float values are canonicalized through their shortest round-trip representation before double arithmetic; ordinary decimal grids snap using decimal arithmetic. Extreme ranges fall back to double. No fixed epsilon or [Movement Speed Limiter](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589) special case. Existing saved off-grid values are not rewritten until edited.

## Accepted regression baseline (2026-12-04, as we reported)

[Movement Speed Limiter](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589) dev/v2.0.0 174eaaf and Live Mod Config dev/v1.1.0 9562eac: 27/27 combined incremental regression checks passed. [Movement Speed Limiter](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589) 12/12 (clean build, both scopes' ranges and 0.1 steps, original speed, jump speed and meter, independent jump height, negative factors, endpoints, neutral settings, multiplayer, localized tooltips); Live Mod Config 12/12 (clean build, all six discovered fields, -1, exact zero from both sides, +/-0.1, slider refresh and zero crossing, drag precision, endpoints, other mod precision, persistence); common 3/3 (logs, localization formatting, clean working trees). This records our actual report, not independently executed tests. The broader protocol test cases above remain separate, including a distinct third-party registration test.

## Safe filter toggle - pending incremental gate

- [ ] Fresh or legacy layout defaults to safe mode; registered and ordinary fields remain visible, unregistered custom fields hidden.
- [ ] Single-player and Host & Play host can disable/re-enable from the fixed sidebar; rediscovery updates search, favorites and visible rows without reopening. Hidden favorites are retained and reappear when eligible.
- [ ] Relaxed mode allows eligible unregistered scalar editors, not unsupported types, invalid numeric metadata, reload-required or read-only members. Native save and approval remain active.
- [ ] Close/reopen, restart and layout reset retain the local preference, selected config and favorites. Guest with saved Off sees effective On, cannot toggle or use unregistered rows, and cannot edit server configs; next single-player/host session restores preference.
- [ ] Permission change while open triggers rediscovery; save path rechecks permission and filter. No packets or server dependency added.
- [ ] Bilingual tooltip warns of bypassed custom editor semantics; narrow/minimum window layout, text focus, no build warnings or log exceptions. Check actual .tmod and HJSON formatting before publication.

## Subsequent acceptance

We reported 19/19 Safe filter checks on 3692f3d, then accepted the later restore-defaults and final UI revisions. Independent third-party registration and exceptional mid-session role transition scenarios are separate final test cases; no claim that every item of the historical gate was exercised. See [final review](review-v2.0.1.md).
