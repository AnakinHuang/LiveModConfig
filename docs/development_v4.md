# LMC v4 — Phase V development plan and baseline review

Date: 2026-12-08. Target series v4.1.1 Stable on tML 1.4.4 Stable, branch dev/v3.0.1. LMC baseline 3fa263fb68aa15814030c46bdb35d1a290e8468a; accepted runtime 8b08666ceac587db6cdd172749cb41dc240145aa (read-only presentation). MSL accepted runtime f2653db9167d5b32bd76cba77678c8c03d147517 / freeze docs 3441752c66a7d0d2516cd119f6a71e9809aa02ef; SBM accepted runtime 74d8c0cac3076868aabe3a9863ca95a67a3bf6c3 / docs a54d25182678bcfd6eb87c039bab8c8626e7ce1e; OTC db81605ee28c4438b5fe8eea92b096da294a57bc. Canonical DS 2786912641fc0887966b39386f5f1f19cb04d8a9. All four remote refs and DS verified. Local IV-E source-only sync evidence not yet supplied; perform it or verify descendant-only approved source changes in next combined preflight. No target build/release claim.

## V-A — baseline and design review

Tree lists 33 authored C# files (197008 bytes). This is a targeted architecture review, not the final full-file semantic audit. Reviewed actual Mod.Call, ConfigDiscovery/Filter, ConfigAccess, ConfigEditor critical save/pending paths, scalar and read-only registries, UI system, launcher, keybind, debug, selected panel polling and checker/DS. Preserve previous accepted implementations.

| Domain | Current behavior and boundary |
| --- | --- |
| Discovery | Isolated reflection of native ConfigManager.Configs; actual active configs only, never instantiate arbitrary configs; native member order, local access, custom NeedsReload gate, per-member fail closed. LMC own config and tML excluded. |
| Editing | Native populated clones + SaveChanges, revalidate access/descriptor, no direct active writes, no custom networking; native server acceptance authoritative. Pending full-config requests have best-effort five-second observation guard, not correlated acknowledgements. Restore eligible defaults only; preserve reload/unsupported data. |
| Safety | SafeMode default true; effective relaxed only single-player/local host. Generic controls never instantiate external custom editor. Registration is compatibility declaration, not sandbox. Preserve red risk styling and native author's warning. |
| Extensions | ScalarEditor v1, TextPalette, TooltipCatalog and ReadOnlyPanel v1 exact existing commands. Loaded-owner checks, bounded copied panel rows, 128 panels / 16 per owner / 128 rows, one-second failure cooldown. Selected eligible panel at most once per 100 ms. No fake registration or cross-mod callbacks added. |
| Launcher / input | Existing native BluePhaseblade 36px launcher, inventory-only default, optional always-visible and relative position, native trash anchor, right-drag save, left-click opens editor. Hidden while editor open. Existing ScanConfigs key OemTilde preserved. EscapeClosesWindow default false, focused numeric draft cancellation and native text owner rules retained. |
| UI | Existing search, favorites, native scalar controls, risk marks, window resize/drag/lock/opacity; accepted shared read-only 34px Section and 64px padded rows. Native Mouse Text draw anchor; close on missing anchor. No change to editor styling or key behavior merely for statistics. |
| Build | Client-side, no hard/weak references, current build metadata 3.0.0. Do not bump or publish until final series gate. |

## V-A-r1 — maintainer scope refinement (2026-12-08)

Maintainer confirms LMC is the smallest v4 upgrade; retain mature v3 editing and registration architecture. Rechecked four remote heads and identical DS/checker pins; 132 C# blobs unchanged since accepted runtimes. MSL Core Frozen, docs-only consolidation complete remotely. Local IV-E source-only evidence remains pending; combine with next validation. This revision supersedes the initial proposal for a standalone Statistics window: no additional independent statistics HUD, window layout, persistence, keybind, or self-registration.

### Empty configuration list entry

Verified source chain: SBM Common/LiveConfigCompatibility.cs registers the same BuffStatistics panel against BuffCapacityConfig, MinionPriorityConfig, MinionAuthorityConfig and BuffHudConfig. Both BuffCapacityConfig fields have ReloadRequired. LMC ConfigFilter correctly excludes these; ConfigDiscovery.TryCollect nevertheless retains descriptors with zero entries if ReadOnlyPanelRegistry.HasPanel(config), and LiveConfigUIState.RebuildSearch includes matching panel links. Thus a reload-only config can appear as a redundant panel-only page. This is the concrete source path, not a HUD draw hook; the exact page observed by the maintainer still needs in-game confirmation.

Implement a generic discovery/presentation rule on LMC side: after the normal permission and member filtering, suppress zero-editable-entry descriptors only when every registered panel on that descriptor has an equivalent reachable attachment (same owner and stable panel ID) on another eligible editable descriptor. Preserve genuinely independent panel-only pages and all unique panels, including custom-reload configurations. Keep determinism, search/favorites/reset behavior, native permission checks, no extra provider calls and no modification to registered data or SBM source. Document this navigation policy and test duplicate-only, unique-only, mixed, no eligible alternative, search and permission contexts. Do not weaken ReloadRequired or add a mod-name exception. If user-observed issue differs, record evidence and narrow correction accordingly.

## V-B — compact operational statistics, HUD observations and navigation cleanup

Proposed initial 24 stable five-column rows; final keys/labels and definitions to be locked before runtime implementation. All values are local aggregate facts. No config values, log contents, server-only mod claims or arbitrary third-party callbacks.

| Section | Rows | Source / lifetime |
| --- | --- | --- |
| Environment (4) | Loaded mods; session/permission mode; effective Safe Mode; Debug Mode | Actual local loaded ModLoader.Mods excluding loader pseudo-mod, including LMC; count after content setup; current local policy/preferences |
| Last discovery (7) | Config instances encountered; distinct visible mod owners; editable configuration pages; retained panel-only pages; eligible editable members; exposed unverified custom editors; metadata errors | Normal existing discovery pass only; encountered excludes LMC/loader, before config permission rejection; visibility/member counts after navigation filtering, not search/favorites; metadata error count counts caught config/member metadata exceptions during this pass, not global error totals |
| Setting types (7) | Boolean; Enum; Int32; Single; Double; Color; String | Partition eligible editable member descriptors once during existing scan; string dropdown counts as String, enum flags/unsupported fields excluded; sum equals eligible editable members |
| Registrations (4) | Scalar editor; text palette; tooltip catalog; read-only panel registrations | Existing collection counts; count records, not distinct mods |
| HUD (2) | Launcher; ConfigWindow | Actual committed draw/context state, not configured visibility alone |

No loaded-mod error count: the prior raw logs demonstrate that global warnings and errors can include loader, compiler, repeated reloads, and third-party events; log-file parsing or logger appenders would add disproportionate maintenance. Expose only last-discovery MetadataError count (independent of Debug Mode), with explicit scope. Native errors remain available in original client.log and existing diagnostic export. No fake 0 for unavailable; never read or scan logs for hover. No extra global error hook.

Capture small aggregate summary during existing discovery/refresh, no extra config enumeration or duplicate reflection. Missing/failed discovery or stale world/permission/safety context yields unavailable (or explicitly last completed scan with context); no arbitrary scans for Mod.Call/hover. Stable IDs and bilingual five-column schema, copied results, format on demand and reuse bounded cache if justified, no extra keybind. Statistics are provided through public read-only API and native compact tooltip; no independent window and no SBM panel publication for LMC.

Add canonical GetStatisticsApiVersion/GetStatisticsRowsV1 and GetHudApiVersion/GetHudSurfaceIdsV1/GetHudStateV1 with exact arity and unavailable behavior per DS; retain four original registration APIs at V1. Only Launcher and ConfigWindow surface IDs for now. Distinguish Unavailable (no valid local context), Disabled (launcher preference off), Hidden (ordinary closed/inventory-only condition), Suspended (draw/input/context prevented), Visible (actual successful recent draw in current valid context). Clear committed evidence before draw, on hide/close/world unload; avoid global state guesses or external UI mutation commands. Do not advertise individual Status Buff visibility in V1. Reuse native editor input and save paths.

### Launcher presentation

Default use the existing root 30x30 icon_small.png (Git Blob 31fff098c4fe40d4a3663baed8a20681e3307ea5); unchanged original pixels, native UI transform only, preserve existing 36px button and hit geometry, inventory anchor, position and input. Avoid stretching if possible, center native-sized icon. Add client-local default-false UseLegacyLauncherIcon preference (localized alternate appearance), restoring the exact BluePhaseblade and original panel rendering when selected; no extra asset or position reset, no effect on Status Buff. Change appearance without reload if safe. No new image generation, no global graphics state change.

## V-C — native Status Buff and SBM Native Action capability

Maintainer explicitly prefers the same LMC editor action whether native or SBM-managed. Accepted design: new additive, generic SBM capability GetStatusBuffNativeActionApiVersion (1) / RegisterStatusBuffNativeActionV1 (source, type, pin, index), not a semantic change to RegisterStatusBuffV1. SBM pin/index 0 remains independent of interaction. SBM delivers one native right-click via its existing committed input dispatcher and never removes registered status; no callback registration, UI handle or extra packet. LMC queues the request, revalidates the local context and Buff in its normal UpdateUI, then calls existing Toggle, returning false from native RightClick. No SBM window, no status row publication or polling by LMC. MSL Panel mode/index 2 unchanged, no MSL edits. If SBM capability missing/denied, native fallback remains; legacy SBM grouping may not guarantee pinned one-click access. See SBM status_buff_api.md. Scoped amendment to SBM runtime freeze, pending regression re-signoff.

Status lifetime follows accepted MSL (180/60/30, exact capacity, allow last slot, retain full, no direct array writes; no-save/no-time; inherited drawing; local toggle on by default). Exact root 30x30 asset copied to the native Buff, also reused in 36px Launcher. Existing blue phaseblade alternate appearance default off; no layout reset. Native tooltip has four compact localized facts, series name/ownership and right-click hint. SBM native-action hover uses generic truthful shortcut hint. No new independent HUD.

## V-D — combined validation

Implement V-B/C in scoped commits, then combine local source-only IV-E proof with LMC preflight, policy tests, checkers, Build + Reload and actual EN/ZH acceptance. Rebuild SBM and LMC for the scoped native-action amendment; MSL source/assembly need not rebuild, but exercise existing MSL consumer. Test generic panel-only dedup and retained unique panels, permission/search/favorites/reset, old Safe Mode, registered scalar/palette/catalog and MSL/SBM read-only panel consumption; aggregate row counts/types, unavailable before scan/failure, debug-independent scoped errors; native size/default and legacy launcher, unchanged drag/anchor/keyboard/input; truthful Launcher/ConfigWindow states, native status lifecycle/slot and icon, existing LMC editor right-click, SBM index 0 and native action dispatch without opening a generic panel, native fallback, QoT long/short and regular/equipment, no new drawing overrides/network/protocol. Strict eight HJSON raw evidence; current serializer canonical. Use explicit ModSources/log parameters. No test totals until cases are implemented/enumerated; don't repeat unaffected historical suites. Full-pressure/four-provider and dedicated server remain final joint gates.

## V-E — final global audit and core freeze

All LMC source coverage, high-risk semantic review, cleanup, performance (measured where available), compatibility/lifecycle, audit/freeze records. No speculative optimization or cosmetic churn. Four public APIs V2 implemented/published together during final joint cross-series review per DS section 6.4; preserve V1 exact-version negotiation. Carry the accepted additive native action capability forward into joint V2; preserve old V1 semantics. No release metadata/tag changes now.

V-A-r1 was a documentation-only maintainer scope refinement. V-B/C source candidate follows below; SBM interaction amendment requires scoped regression; MSL remains frozen. Shared DS unchanged.

## Phase V implementation candidate

V-B/C source implemented together with a scoped SBM Native Action amendment at 1ad3edec4176f9d7dd58ec66414ae7bcf1be7ebd. 24 aggregate rows and two truthful HUD surfaces; generic duplicate-only navigation, original icon copy, alternate launcher, local status and deferred editor action. Policy fixtures and checkers included; no target .NET, Build + Reload, runtime acceptance or Strict HJSON claim. Local IV-E source sync evidence still pending. Shared DS remains pinned until joint acceptance of this exception.
