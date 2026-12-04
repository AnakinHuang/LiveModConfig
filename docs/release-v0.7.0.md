# v0.7.0 final release candidate gate

> Historical development record. For current v2.0.1 status, see [final review](review-v2.0.1.md). Historical checklists describe their respective candidates.

Accepted baseline: v0.5.1 commit c0757dff83a8692ac62a6973faa12d0afed6b79d (32/32 checks reported by maintainer). v0.7.0 completes source-side release preparation. The only intended C# change from this baseline is WindowLayout.cs default/reset background opacity, 85 to 75; both HJSON files and all other C# files remain unchanged. Existing layout preferences are retained. No new features or dependencies.

## Repository preparation

- [x] Version 0.7.0, Client side, MIT, no additional dependencies.
- [x] Restore original search clear button text scale; retain both 75% defaults.
- [x] Integrate three official icons and six actual screenshots; update README and screenshot index.
- [x] Synchronize bilingual release notes, changelog and static resource checker.
- [x] Run `python docs/check-release.py --final` in the updated checkout and confirm success.
- [x] Visually review rendered README, icons at all sizes and real screenshots.

## Targeted local regression

- [x] Clean Build + Reload without errors/warnings; no HJSON changes.
- [x] Fresh layout starts at 75%; Reset restores 75% without deleting favorites.
- [x] Existing saved opacity is retained; +/- steps of 5, bounds 20-100%, restart persistence.
- [x] Clear-search button original scale and functionality; search/favorites, slider and numeric/free text input smoke test.
- [x] Host & Play host and ordinary guest permissions; other clients without this utility can join.
- [x] In-game mod icons/description correct; inspect actual .tmod contents and verify exclusions.
- [x] Install candidate .tmod in separate client/profile; no new client.log exceptions.
- [x] Clean git status and record final candidate results.

Maintainer acceptance: all 19/19 final validation checks passed against v0.7.0 (commit 7a75d84c22ecb12fd8a4169c90b525a88a4a8f04), as reported on 2026-12-04. The report confirms README rendering, static checks, clean Build + Reload, unchanged HJSON, icons/description, fresh/reset/saved opacity, steps/bounds, clear button, restart persistence, search/favorites/sliders, numeric/text inputs, host/guest permissions, joining without the utility, actual package inspection, independent client installation, no new client.log exceptions and clean git status. These are maintainer-reported results, not remotely executed runtime tests. The v1.0.0 binary must still be built and verified separately.

## v1.0.0 publication

After the final RC gate passes, update build.txt version, README badge/status, CHANGELOG.md, changelog.txt and RELEASE_NOTES.md. Build and verify the actual v1.0.0 package from matching clean source. Tag v1.0.0, attach LiveModConfig.tmod to GitHub Releases, then publish through tModLoader with the official Workshop cover and bilingual description. Confirm Client, appropriate QoL/utility tags, English and Simplified Chinese, no additional dependencies. Verify subscription using the Workshop copy, add the actual Workshop link to README and cross-link the three independent mods in Anakin's QoL Collection. Do not invent a Workshop ID or claim a binary exists before it is built.
