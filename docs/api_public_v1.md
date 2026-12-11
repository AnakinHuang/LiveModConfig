# LMC public Statistics and HUD V1

Current released contract (v4.1.1 series, retained for v4.1.3). See [Core Freeze evidence](https://github.com/AnakinHuang/SummonBuffManager/blob/5c032bc99497c95d462da96e9368b3db2d48c607/docs/core_freeze_v4.1.0_20261210.md) and [current release notes](../RELEASE_NOTES.md) for version-specific validation and publication status. Historical development stages below describe the evolution of this contract, not new changes.

Use on the game thread. Unknown or malformed calls return null; unavailable valid lists return empty arrays. Existing scalar, text palette, tooltip catalog and read-only panel registration contracts remain unchanged.

| Call | Result |
| --- | --- |
| GetStatisticsApiVersion | int 1 |
| GetStatisticsRowsV1 | fresh string[][], 24 five-column rows when local active player exists; empty otherwise |
| GetHudApiVersion | int 1 |
| GetHudSurfaceIdsV1 | fresh string[]: Launcher, ConfigWindow |
| GetHudStateV1, string surfaceId | Unavailable, Disabled, Hidden, Suspended, Visible; unknown ID null |

Exact case and arity. Rows: stable Section.Key ID, localized section, label, formatted value, tooltip. Order: Environment (4), Discovery (7), Types (7), Registrations (4), Hud (2). See LmcStatistics.GetRows and Statistics localization. LoadedMods is the actual local content-load count excluding ModLoader, not installed/subscribed or server-only mods. Discovery counts cover the last successful normal discovery in the current world/permission/safety/own-settings context; LMC's own eligible config is included only when ShowOwnSettings is enabled; invalidated on discovery failure or world boundary. N/A before discovery or when context differs. Setting type counts partition the eligible editable descriptors; no config values or extra reflection scans. MetadataErrors counts only caught config/member metadata exceptions in that pass, independently of Debug Mode. No global log parsing or global mod error count. Registry counts are actual records, not attachments.

HUD states are independent of preference and instance existence: unavailable local context first; launcher disabled preference; ordinary not-requested/closed hidden; requested but blocked or no recent successful draw suspended; visible requires committed draw within two ticks and current eligible context. Death is not by itself an unavailable editing context. The Status Buff is alive-only and is not a public HUD surface; no fake per-cell observation.

Native Status Buff uses the exact root small icon asset and the accepted 180/60/30 lifetime. Native right-click queues a bounded request; normal UpdateUI revalidates context and actual active Buff before toggling the existing editor. Optional SBM Native Action registration (pin true, index 0) keeps the same action without panel or row publication. Legacy SBM lacking this capability may group the unregistered Buff normally; never silently register Panel Mode. No external UI callbacks or API mutation commands. See SBM status_buff_api.md for the additive capability. Statistics V2 is documented in [Statistics V2](api_statistics_v2.md).

Final own-page refinement: ShowOwnSettings remains a default-off native-only visibility preference and is excluded from the live editable descriptors and defaults restoration. Own page is first when enabled; aggregate counts reflect eligible members only. No schema change. 

## F.4 guest editing and presentation

The eligible series sidebar order is LMC, SBM, MSL, OTC (internal ProjectileEffectOpacity), EVS, then other owners by name. ShowOwnSettings remains native-only/default off. The shared 34/64px layout and three semantic heading colors are defined in the canonical DS. Current V1 commands and return types are unchanged. Guest capabilities are cached for UI per tick, rechecked on native submission. Server request observation is scoped to actual changed eligible scalar values in the native pending clone; incomplete or differing observation is unconfirmed, not a correlated acknowledgement. No optimistic local write or new packet.

## Joint II
See [Statistics V2](api_statistics_v2.md). All existing V1 calls and 24 IDs remain unchanged. Optional V2 read-only registration adds typed values, not authority or config editing. The V2 contract shipped in the v4.1.1 series.
