# Restore defaults - final incremental validation

Baseline Live Mod Config 3692f3d (19/19 filter acceptance) and 9562eac (27/27 joint regression), [Projectile & Effect Opacity Controller](https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669) 33/33, reported by us. New action on dev/v2.0.1; not independently built/tested.

Native tML 1.4.4 ConfigManager.Reset uses JsonConvert.PopulateObject("{}", pendingConfig, serializerSettings); use the same public settings on a separate populated clone. Do not reset the active instance or submit the default template. Copy only eligible scalar members onto a second pending clone; default numeric values must be finite and within declared range but are preserved exactly rather than snapped to a possibly different grid. ColorNoAlpha preserves existing alpha. Invalid or unrepresentable eligible defaults abort the batch before SaveChanges. Third-party setters/serialization callbacks can still have side effects, as with ordinary native edits. No full config reset, no default guess, no automatic retry. Save once via native SaveChanges; remote pending guard tracks every changed value. Five-second confirmation is tied to selected page and effective filter; favorites cannot reset multiple configs. Search is visual only. Native permissions and reload checks remain authoritative.

References: [ConfigManager.cs](https://github.com/tModLoader/tModLoader/blob/1.4.4/patches/tModLoader/Terraria/ModLoader/Config/ConfigManager.cs), [ModConfig.cs](https://github.com/tModLoader/tModLoader/blob/1.4.4/patches/tModLoader/Terraria/ModLoader/Config/ModConfig.cs).

## Pending local checks

- [ ] Clean Build + Reload, bilingual button/tooltip, minimum window and UI scale.
- [ ] First click never changes values; confirm within 5 seconds; expiry, selection/search/favorites or filter change cancels; no accidental cross-config reset.
- [ ] [Movement Speed Limiter](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589) local six values restore to 0; server page six values and ControlMode restore to declared defaults independently; single-player and host.
- [ ] [Projectile & Effect Opacity Controller](https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669) eight values restore to 100 and Enabled to true; all three complex rule lists preserved.
- [ ] Other mods: bool, enum, numeric, string/options, color defaults; NoAlpha preserved, valid off-grid native defaults exact; invalid default aborts before saving.
- [ ] Search-hidden eligible fields reset, favorites page disabled, favorites retained; unsupported, reload-required, read-only and unregistered custom fields remain unchanged in safe mode.
- [ ] Guest can reset own eligible client settings only; safe mode remains forced; host remote reset submits one request; pending guard prevents stale second save, server rejection/reload honored without optimistic writes.
- [ ] Rows refresh immediately on local save or after server acceptance; persistence, no new log exceptions, HJSON formatting, clean Git. Actual package validation follows final integration.

## Our acceptance and final visual adjustment

We reported all 24 restore-defaults checks passed on 15e381d, including build, confirmation, default values, preservation of [Projectile & Effect Opacity Controller](https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669) rule lists, search/favorites, permissions, persistence, layout, logs and localization. The final requested cosmetic change detaches the restore button on Favorites, reattaches it on config pages, and restores title width there. No reset, save, permission or discovery behavior changed. Pending: verify the button is absent (including hit area/tooltip) in Favorites, returns on config pages, and an armed confirmation is cancelled when switching. This is our reported acceptance; the cosmetic patch has not been built locally.

## Final UI acceptance

We reported 4/4 on e68c9ca: clean Build + Reload, restore button absent on Favorites, present on config pages, and confirmation cancelled when changing pages. Together with the reported 24/24 restore acceptance, this closes feature development. Exceptional third-party setter and serializer behaviors remain limitations. Final v2.0.1 resource/package checks are separate.
