# v0.7.0 final release candidate gate

Accepted baseline: v0.5.1 commit c0757dff83a8692ac62a6973faa12d0afed6b79d (32/32 checks reported by maintainer). v0.7.0 completes source-side release preparation. The only intended C# change from this baseline is WindowLayout.cs default/reset background opacity, 85 to 75; both HJSON files and all other C# files remain unchanged. Existing layout preferences are retained. No new features or dependencies.

## Repository preparation

- [x] Version 0.7.0, Client side, MIT, no additional dependencies.
- [x] Restore original search clear button text scale; retain both 75% defaults.
- [x] Integrate three official icons and six actual screenshots; update README and screenshot index.
- [x] Synchronize bilingual release notes, changelog and static resource checker.
- [ ] Run `python docs/check-release.py --final` in the updated checkout and confirm success.
- [ ] Visually review rendered README, icons at all sizes and real screenshots.

## Targeted local regression

- [ ] Clean Build + Reload without errors/warnings; no HJSON changes.
- [ ] Fresh layout starts at 75%; Reset restores 75% without deleting favorites.
- [ ] Existing saved opacity is retained; +/- steps of 5, bounds 20–100%, restart persistence.
- [ ] Clear-search button original scale and functionality; search/favorites, slider and numeric/free text input smoke test.
- [ ] Host & Play host and ordinary guest permissions; other clients without this utility can join.
- [ ] In-game mod icons/description correct; inspect actual .tmod contents and verify exclusions.
- [ ] Install candidate .tmod in separate client/profile; no new client.log exceptions.
- [ ] Clean git status and record final candidate results.

Earlier acceptance is not evidence of these tests against the latest build. Static checks do not compile C#, parse arbitrary HJSON, inspect .tmod or validate runtime behavior.

## v1.0.0 publication

After the final RC gate passes, update build.txt version, README badge/status, CHANGELOG.md, changelog.txt and RELEASE_NOTES.md. Build and verify the actual v1.0.0 package from matching clean source. Tag v1.0.0, attach LiveModConfig.tmod to GitHub Releases, then publish through tModLoader with the official Workshop cover and bilingual description. Confirm Client, appropriate QoL/utility tags, English and Simplified Chinese, no additional dependencies. Verify subscription using the Workshop copy, add the actual Workshop link to README and cross-link the three independent mods in Anakin's QoL Collection. Do not invent a Workshop ID or claim a binary exists before it is built.
