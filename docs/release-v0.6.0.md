# v0.6.0 release candidate gate

> Historical development record. For current v2.0.1 status, see [final review](review-v2.0.1.md). Historical checklists describe their respective candidates.

> Historical RC checklist. Superseded by the [v0.7.0 final release candidate gate](release-v0.7.0.md); its targeted default-value change is documented there.

Accepted baseline: v0.5.1 commit c0757dff83a8692ac62a6973faa12d0afed6b79d, maintainer reported 32/32 final checks. Freeze every C# and HJSON file; changes to version, public docs and artwork are allowed. No new features or dependencies.

## Brand assets

- Blue / gold pixel-art style, consistent with [Movement Speed Limiter](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589) (teal) and [Projectile & Effect Opacity Controller](https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669) (red).
- `icon.png`: 80×80 PNG; `icon_small.png`: 30×30 PNG, legible symbol without small lettering; `icon_workshop.png`: 512×512 PNG.
- Use original artwork; inspect actual images at all three dimensions. Do not add broken README images before assets exist.
- Capture real screenshots using [capture checklist](screenshots/README.md).

## RC checklist

- [x] v0.5.1 accepted by maintainer.
- [x] Public bilingual README, short in-game description, bilingual Steam BBCode, changelog and release notes drafted.
- [x] Version 0.6.0, side Client, MIT, no required/weak mod dependencies.
- [ ] Approve and add three icons; verify PNG dimensions.
- [ ] Capture English/Chinese editor, favorites and search screenshots; add actual README references.
- [ ] Clean local Build + Reload; git status clean including HJSON.
- [ ] Run `python docs/check-release.py`; after all assets exist run `python docs/check-release.py --final`.
- [ ] Check game mod list icons, in-game description, quick smoke test (search/favorites, slider, text, host/guest).
- [ ] Inspect generated .tmod contents; verify DLL, localization, icon and license, no local dev artifacts.
- [ ] Install compiled package in separate client/profile and verify client-only behavior.

## v1.0.0 publication

After RC gate passes, update version, README badge and final release notes/changelog. Build again from the exact clean commit. Tag v1.0.0 and publish the actual compiled .tmod on GitHub Releases. Publish Steam Workshop item through tModLoader. Select client-side and appropriate utility/QoL tags and English/Simplified Chinese language options; not Translation or Library. Confirm exact options in publishing UI, do not guess tags that are unavailable. Copy the real Workshop link into README after publication, verify subscription and add to Anakin's QoL Collection. Do not create placeholder Workshop IDs or claim a package exists before it is built.

Source-side check is not a compiled package inspection. See [final review](release-readiness-v0.5.1.md) for native API and multiplayer limitations.
