# LMC v3.0.0 development review

Baseline: v2.0.1 plus collection formatting commit 3ed3ca2. Target release: v3.0.0 Stable after validation. No local tML SDK/game build or runtime tests in the connector environment.

## Design and audit

- Discovery: retain active registry only, per-config/member exception isolation, no editor instantiation, supported scalar types and explicit numeric range validation. Report skipped members/configs with reasons when Debug Mode is enabled. A bounded chat summary and first 256 examples in client.log avoid large-modpack spam. No values logged.
- Access: single-player/host policy remains; guests cannot relax effective Safe mode or edit server config. Rediscover on host-role or safe-mode change; always recheck at save. Native server authorization remains authoritative.
- Safety: unregistered but otherwise eligible scalar editors appear in red when relaxed; warning explains generic editor bypasses custom UI logic. Complex objects/collections, unsupported metadata and reload requirements still excluded. No arbitrary third-party editor instantiation. Safety preference now lives in native client ModConfig; legacy layout preference is intentionally not migrated, so old installations start safe once.
- Edit: keep clone, native SaveChanges, default restore and validation. Native server replies are authoritative; five-second guard is best-effort, not correlated acknowledgement. Poll pending requests at low frequency even when overlay is closed. Log request and observed/timeout, not false rejection. Native tML broadcasts accepted shared config changes as before; diagnostic chat is local only.
- Input: preserve focused editor ownership, Enter/IME and physical mouse handling. Escape always cancels a focused draft; with EscapeClosesWindow disabled, otherwise passes through to native controls. Keep native keybind ID.
- Launcher: native wrench asset, 36 UI pixels, relative 0..100 position, optional inventory-only display. Hidden while overlay is open, during text entry, map or fancy UI; no guarantee of global HUD collision-free placement. No extra texture allocation. Native layer loss disables interaction.
- Display: centered pixel-drawn +/- symbols, plain-text conversion before shortening labels and choices, original tooltips remain. Unresolved labels fall back to humanized member names. Extreme viewport clipping remains possible.
- Panels: versioned data-only registry, validated owner and bounded rows, visible-only poll at <=10 Hz, stable row widgets, isolated provider exceptions, no config changes, no reset/favorites for read-only rows. Existing scalar registry unchanged. No MSL-specific implementation in LMC.
- Lifecycle: local layout and native config preferences separate, clear UI/pending/debug/registrations at correct lifetime boundaries. Dedicated server excluded by side = Client.
- Performance: no new background threads, custom packets, per-frame global registry scans, or provider polling while closed. Debug disabled avoids discovery diagnostics allocations; existing row getter/format costs remain. No profiling claim.

## References inspected

- tModLoader 1.4.4: ModConfig.SaveChanges, ConfigManager native reply handling and localization, UIAutoScaleTextTextPanel, ExampleResourceBar.
- CalamityModPublic 1.4.4 Systems/UIManagementSystem.cs: named vanilla layer anchors and interface scale.
- Existing LMC ResizeGrip, NumericInput, ConfigAccess, ScalarEditorRegistry and MSL diagnostics/compatibility contract. No third-party runtime dependency.

## Validation gates (NOT RUN)

Build + Reload; both languages; debug off/on and ignored/rejected logs; native server rejection and pending timeout; launcher click, visibility, inventory-only, position and focus; Escape both modes with/without active input; safe preference sync and guest restriction; relaxed custom scalar warning and edit/reset; precise buttons, small window labels and rich tooltips; all existing controls/search/favorites/default restoration; native local/server authorization; MSL v3.0.0 panel data, live refresh, switch back, no MSL installed, unknown/malformed provider, unload/reload; OTC/Calamity/DragonLens regression.

## Final source review follow-up

- Corrected label fallback syntax and isolated plain-text display from stored config values.
- Added debug reporting for invalid text parsed before native save; no config values included.
- Prevented launcher click from reaching the new overlay in the same update; pending polling is skipped in main menu.
- Read-only pages reset their scroll position when the row structure changes; invalid control characters in panel data are rejected, except line breaks/tabs in tooltips.
- Runtime validation of these refinements remains required.
- Reuse the launcher UI state across visibility changes within the world; independent error notices share the standalone [LMC] header and gold accent even with Debug Mode disabled. Failed read-only providers retry at most once per second, with a single warning per uninterrupted failure.

## User-reported validation and final UI polish

At `b92aa20`, user reported 66/67 passed; persistent red risk text remained missing. Final refinements: 10% minimum opacity, 10-pixel two-pixel-stroke +/- marks with complete one-pixel black outline, native BluePhaseblade launcher, default bottom-right slot left of Boss Checklist's default (-270,-50) anchor, inventory-only default for new configs, optional relative placement and right-drag persistence. Existing explicit inventory visibility preference remains intact. Native Safe Mode row uses a static red background attribute and red localized label; relaxed rows show a persistent red warning and a complete red tooltip heading before truncation. Boss Checklist 1.4.4 BossLogUI.cs, Configs.cs and UIElements/BossLogUIElements.cs were inspected; no direct dependency or reflection into its UI. Placement assumes its default coordinates, not a moved book; reposition if needed. Incremental build and visual validation pending.

## Final inventory anchor and tooltip polish

User's localization-normalization commit `9699ef3` retained as the parent. tML normalized redundant quotes and blank lines; no missing keys were identified in the compared content. Keep native HJSON style and review the next local build for any remaining normalization. Restore compact unverified rows, retain red label/border/background and render the language-specific red risk heading last after child tooltips. Native Safe Mode coloring remains. HUD visibility is inventory-only (remove redundant preference); Escape-to-close defaults off for new/reset configs, existing explicit settings are retained. Default launcher position uses Terraria 1.4.4.1 DrawTrashItemSlot geometry (448,258; chest/shop branch) plus the tML 1.4.4 Main.cs.patch trashSlotOffset branch, using inventory UI coordinates and the native slot texture size. No private-method hook; other mods can still reposition unrelated HUD elements, so retain custom relative placement and right-drag. Existing custom position is preserved; restore anchor setting to use the new default. Runtime validation pending.

## Final launcher visibility and collection localization standard

Restore `LauncherInventoryOnly` as a native client boolean, default true. When false, the launcher may appear with the inventory closed, using the same anchor/custom-position calculation; retain existing focus, map, chat, overlay and ShowLauncher guards. User reports the chosen normal-inventory position is visually clear next to the buff bar in their modpack even outside the inventory. No claim of global collision avoidance. Prior saved explicit preferences are respected when present; no forced migration. This supersedes the inventory-only restriction in the preceding review. Adopt the tModLoader-generated HJSON formatting standard in the shared `.editorconfig` and `docs/development_standard.md`. User has deferred all final UI tests until these changes; no new build or runtime result is claimed.

## Final tooltip polish

User-reported final UI & Standards validation at `7c4be13`: 15/15 PASS. Add the standalone localized red bracketed risk heading to native Safe Mode, the overlay safety toggle and relaxed row tooltips. Fullwidth brackets preserve color-tag parsing without global tag handlers. Native preferences use meaningful multiline HJSON descriptions; custom tooltip wrapping uses native tag-aware measurement, Unicode text elements, bounded lines and a single-entry cache. Existing config values, access checks and HUD behavior are unchanged. Incremental local build, rendering and tML HJSON normalization checks pending.

## Final risk badge polish

User-reported tooltip validation at `1ef5b3a`: 11/12, with MSL localization serialization as the only outstanding check. The user's MSL commit `391e420` groups the keybinds and removes redundant statistic-string quotes; preserve its tML-generated files unchanged. LMC shows a passive 14×14 red pixel exclamation badge at the right of each visible config-list row containing eligible unverified custom editors while effective Safe Mode is off. Count once during list rebuild from the existing descriptor (including eligible entries hidden by search), reserve space beside the caption, and use the existing localized risk-heading tooltip with the count. Safe-only pages, registered editors and excluded settings do not trigger a badge. No additional discovery, reflection, permissions, save changes or mouse target. SafetyFilterButton is also used for restore defaults; keep the risk heading exclusive to the safety toggle and risky rows/list entries. Incremental build and visual validation pending.

## Final native rich captions and declared risk

The 1.4.4 UIText and UITextPanel patches use ChatManager.GetStringSize for tag-aware width; UIAutoScaleTextTextPanel and the Utils.DrawBorderString patch preserve native colors. Keep the original native controls. ConfigLocalization defaults to plain names for search; only row labels and localized enum choices opt in to standard six-digit color tags. Fit in visible Unicode text elements, reconstruct complete color spans, preserve the full supported caption in the tooltip, and omit unsupported inline icons/custom tags from compact rows. Risk presentation overrides decorative row colors and moves a declared first-line red heading into the existing tooltip renderer; does not change access/discovery, editor verification, or mod-list risk marks. No additional Hook or API dependency. Source inspection and static key checks only; narrow/wide, both languages, actual glyph coverage, enum values and third-party captions require game validation.

## Final visual theme and native sections

CalamityConfig.cs uses class/member BackgroundColor and SliderColor; tML UIModConfig and ConfigElement confirm the precedence. Quality of Terraria (ImproveGame) uses centered item tags in localized headers, with a separate custom handler; our own native headers use the standard item tag instead. LMC carries native headers across filtered members using ConfigManager.GetFieldsAndProperties, preserves safe discovery and config access, renders nonempty sections for normal/favorite views, and recognizes selected vanilla item metadata without invoking external custom handlers. Class color tints the content region, member/type color tints rows, slider color controls fill, and risk overrides stay dominant. Header caption fitting retains native color tags and hides icons in very narrow layouts. No extra runtime assets or new rendering hooks. User reported 60/60 prior baseline; new visual/runtime verification remains pending.

## Final visual refinement (pending in-game acceptance)

The v3.0.0 feature freeze remains unchanged. The shared palette, localized titles, LMC title rich-text/isolated shell behavior and documentation asset names follow the [development standard](development_standard.md). Original PNG blobs are preserved; final icon replacement and target-build visual validation remain separate. Static checks do not establish compilation or runtime acceptance.

## Final search-clear affordance (pending local acceptance)

Replace the search-clear X with the native Trash sprite and bilingual hover hint. Preserve the separate window-close X, original button bounds, focus release and SetQuery("") behavior. No changes to favorite/config values or gameplay. Verify both languages, UI scaling, clearing active/empty searches, and subsequent input. Build and release checkers require local execution.

## Final cross-window typography and HUD annotation (pending local acceptance)

Use ConfigSectionHeader for read-only provider groups, including MSL statistics, to preserve the same default white text, 0.95 scale, 29-pixel height and bounded rich-color policy as config Sections. Add a separate left-pointing Click / 点击 README hint to the existing launcher composition without altering PNG bytes. Validate actual in-game rendering and GitHub README alignment.
