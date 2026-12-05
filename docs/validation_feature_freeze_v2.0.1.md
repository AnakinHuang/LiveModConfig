# v2.0.1 series integration - feature freeze

2026-12-04. Accepted baseline: `3692f3dcf294e210468050856dc9c7e24cee2e5a`.

Live Mod Config v1.1.0 9562eac passed the 12 Live Mod Config and 3 shared checks of the 27/27 combined regression, including six [Movement Speed Limiter](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589) settings, decimal precision, exact zero, slider refresh, persistence and clean logs. The subsequent 3692f3d passed 19/19 Safe filter checks: default on, expanded discovery when off, immediate rediscovery and search/favorites, single-player and host permissions, enforced safe guest policy, native authorization, persistence/reset, hidden favorites, unsupported/reload exclusions, bilingual minimum-size UI, logs, HJSON and clean Git. Broader independent third-party registration tests and final package verification remain separate. No new feature changes.

These are our reported results, not independent runtime/profiler tests. This integration branch preserves the accepted gameplay/UI implementation and version metadata for now. Final target is v2.0.1 across [Movement Speed Limiter](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589), Live Mod Config and [Projectile & Effect Opacity Controller](https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669), at our request. Do not merge or publish until the cross-repository review, updated assets, documentation and final package checks are accepted. Any defect fix must be isolated and retested. Published main, tags and Steam IDs remain unchanged.

## Final requested feature exception: restore defaults

2026-12-04: [Projectile & Effect Opacity Controller](https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669) passed 33/33, including Live Mod Config integration (our report). We requested a final Live Mod Config reset action before comprehensive review. The v1.1.0 acceptance remains the baseline; the new batch reset and localized button require their own gate. [Movement Speed Limiter](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589) and [Projectile & Effect Opacity Controller](https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669) runtime code remain frozen. See [reset validation](validation_restore_defaults.md).

## Final restore-defaults acceptance

We confirmed the restore-defaults feature (24/24) on 15e381d and requested that the inactive button be hidden on Favorites. Only the UI visibility/title width adjustment follows this acceptance; no further feature expansion. Final cross-repository audit and release validation remain pending.

## Final feature freeze

Our reported 4/4 final UI validation on `e68c9ca77de094da70182129080f3806a3070c03`: clean build, hide/reattach restore button on page switch, cancel confirmation. No further features. The preceding 24/24 reset acceptance, 19/19 filter acceptance and 27/27 joint regression are retained as historical evidence; [Projectile & Effect Opacity Controller](https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669) 33/33 and [Movement Speed Limiter](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589) final 27/27 also include integration checks. Version promotion, text resource alignment and final package validation follow. See [final review](review_v2.0.1.md).

## Final button alignment refinement

We requested centered labels on all Live Mod Config text buttons after 8/35 release-resource validation. Reuse the native tML UIAutoScaleTextTextPanel for text buttons and icon-adjacent captions. No new feature or save/permission logic change. Revalidate layout and interactions before release. Two we screenshots are added to the README and checker; duplicate image correction is pending.

## RC status

Final release validation 34/35 and centered-button validation 10/10 reported on 6bc7254fa820a420968f45e546dcf23c1700b947. The one unchecked [Movement Speed Limiter](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589) integration item is carried to the joint regression. All eight screenshot blobs are now distinct. Keep the candidate frozen until the coordinated release; no publication yet.

## Final RC closure

We confirmed the previously unchecked [Movement Speed Limiter](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589) integration item passed. Final release validation 35/35 and button alignment 10/10. All individual gates are accepted; joint regression remains pending. See [joint release validation](validation_joint_release.md).

## Final acceptance

We passed the joint regression (31/31) and tooltip/publication checks (14/14). Final text-only polish follows; runtime and localization are frozen. Rebuild the final package before publication. See [joint release validation](validation_joint_release.md).
