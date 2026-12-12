# LMC public Statistics and HUD V1

Use the game thread to read LMC's 24 stats or query the launcher and editor. Incorrect calls return null. A valid query can return an empty list when data is unavailable. See [read-only panels](api_read_only_panel_v1.md) and [custom editors](api_scalar_editor.md) for registration.

在游戏主线程查询 LMC 的 24 项统计、快捷按钮和配置窗口。调用格式错误时返回 null。查询有效但数据不可用时可以返回空列表。只读面板和自定义编辑控件分别注册。

| Call | Result |
| --- | --- |
| GetStatisticsApiVersion | int 1 |
| GetStatisticsRowsV1 | fresh string[][], 24 five-column rows when local active player exists; empty otherwise |
| GetHudApiVersion | int 1 |
| GetHudSurfaceIdsV1 | fresh string[]: Launcher, ConfigWindow |
| GetHudStateV1, string surfaceId | Unavailable, Disabled, Hidden, Suspended, Visible; unknown ID null |

Names are case-sensitive. Match the argument count in the table. Each row contains a stable Section.Key ID, localized section, label, formatted value and tooltip. The five groups are Environment (4), Discovery (7), Types (7), Registrations (4), Hud (2). See LmcStatistics.GetRows and Statistics localization. LoadedMods is the actual local content-load count excluding ModLoader, not installed/subscribed or server-only mods. Discovery counts cover the last successful normal discovery in the current world/permission/safety/own-settings context; LMC's own eligible config is included only when ShowOwnSettings is enabled; invalidated on discovery failure or world boundary. N/A before discovery or when context differs. Setting type counts partition the eligible editable descriptors; no config values or extra reflection scans. MetadataErrors counts only caught config/member metadata exceptions in that pass, independently of Debug Mode. No global log parsing or global mod error count. Registry counts are actual records, not attachments.

HUD states are independent of preference and instance existence: unavailable local context first; launcher disabled preference; ordinary not-requested/closed hidden; requested but blocked or no recent successful draw suspended; visible requires committed draw within two ticks and current eligible context. Death is not by itself an unavailable editing context. The Status Buff is alive-only and is not a public HUD surface; no fake per-cell observation.

Native Status Buff uses the exact root small icon asset and the accepted 180/60/30 lifetime. Native right-click queues a bounded request; normal UpdateUI revalidates context and actual active Buff before toggling the existing editor. Optional SBM Native Action registration (pin true, index 0) keeps the same action without panel or row publication. Legacy SBM lacking this capability may group the unregistered Buff normally; never silently register Panel Mode. No external UI callbacks or API mutation commands. See SBM status_buff_api.md for the additive capability. Statistics V2 is documented in [Statistics V2](api_statistics_v2.md).

Turn on `ShowOwnSettings` in the original config menu to pin LMC at the top. This option starts off and stays outside the live editor and its reset action. Counts include only settings that the editor can change.

## Guest access and sidebar order / 联机权限与排序

The eligible series sidebar order is LMC, SBM, MSL, OTC (internal ProjectileEffectOpacity), EVS, then other owners by name. ShowOwnSettings remains native-only/default off. The shared 34/64px layout and three semantic heading colors are defined in the canonical DS. Current V1 commands and return types are unchanged. Guest capabilities are cached for UI per tick, rechecked on native submission. Only changed, supported scalar values on the pending config copy are observed. A local match cannot confirm that the server accepted the request. Check the server reply. The editor sends no custom packet and does not apply a server change ahead of approval.

## Statistics V2 / 统计接口 V2
See [Statistics V2](api_statistics_v2.md). All existing V1 calls and 24 IDs remain unchanged. Optional V2 read-only registration adds typed values, not authority or config editing. The V2 contract shipped in the v4.1.1 series.
