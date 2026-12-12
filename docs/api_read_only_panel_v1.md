# Read-only Panel API v1

Use this client-side API to show your mod's data in LMC without exposing editable settings. LMC queries the selected panel only while it is visible, at most once every 100 ms. A reset on a configuration page leaves panel data alone. For an extra field describing availability and other states, see [Statistics V2](api_statistics_v2.md).

通过这个客户端接口，可以在 LMC 里展示模组数据。只读面板显示时才会查询，每 100 毫秒最多一次。恢复配置默认值不会修改面板里的数据。

Register the panel in `PostSetupContent`.

```csharp
if (ModLoader.TryGetMod("LiveModConfig", out Mod lmc) &&
    lmc.Call("GetReadOnlyPanelApiVersion") is int version && version == 1)
{
    lmc.Call("RegisterReadOnlyPanel", Mod, "ExamplePanel",
        "Mods.ExampleMod.Panel.Title",
        new[] { "ExampleClientConfig" },
        "GetExampleRowsV1");
}
```

The provider's Mod.Call receives only the data call name. Return string[][], exactly five fields per row: stable ID, localized group, localized label, formatted value, localized tooltip (or empty). Empty payload is unavailable. LMC owns all UI and polls only the selected visible panel at most once per 100 ms. Settings and panel pages are separate; no search/favorites/default reset edits act on panel data. Panels appear under eligible configuration pages; unauthorized server pages remain hidden.

Registration validates loaded owner identity, exact supported API version, bounded identifiers and config names; duplicate identical registrations are idempotent. A maximum of 128 panels globally and 16 per owner, 128 rows per result. Each ID unique; per-field limits 128/128/256/256/1024 characters. Control characters are rejected (line breaks/tabs permitted in tooltips only). Rows are copied; malformed responses or exceptions fail closed with an unavailable state, a one-second retry cooldown and a single warning per uninterrupted failure. This is not a sandbox or proof of provider behavior. No mod-specific names or custom UI code are required by LMC.

MSL v3.0.0 already registers MovementStatistics using this contract. No dependency or additional packets. The v4.1.1 series retains V1 and adds V2; compatibility with arbitrary providers is not guaranteed.

## Historical IV-D-r1 presentation

Use the same 34 UI-pixel gold-accent read-only section band as SBM/MSL, separate from editable configuration headers. Native-size fitted label and value, two full text bands inside the existing padded row panel, complete hover text with source-owner footer. The row data, permission checks, polling, navigation and registration contract are unchanged. This presentation was accepted during MSL IV-D-r1-r2 and incorporated into the shared DS. Phase V additionally suppresses a zero-editable-entry page only when every attached panel is reachable from another eligible editable page; standalone or partly unique panels remain. This describes the Phase V navigation refinement. No registration schema or permission change.

## Panel layout / 面板布局

Full rows use 64 UI pixels, 5px insets and two 27px native-size bands; sections 34px, 4px vertical/8px horizontal insets, 4px within-group gap and 8px between groups. Group by first section occurrence, preserve relative row order within groups and original V1 payload. Values use actual provider identity, including EVS; complete literal tooltip, optional external owner footer. No V1 schema or permission change. At F.2 source authoring, 56 isolated policy fixtures had been added but not executed; typed status and V2 negotiation followed in Joint II. See the historical evidence for actual validation.

F.4 keeps empty V1 payload as unavailable and preserves legacy nonempty status rows literally. Row validation/copy is the same V1 contract in ReadOnlyPayloadPolicy. Selected panels are discarded if the current attachment is no longer eligible, and language changes rebuild localized presentation. No typed-state inference or version change. Joint II subsequently added V2.

## V2 panel registration / V2 面板注册
`GetReadOnlyPanelApiVersionV2` returns 2. `RegisterReadOnlyPanelV2`, Mod owner, string panelId, string titleKey, string[] configNames, string dataCallV1, string dataCallV2 returns bool. An identical V1 registration may be upgraded once; conflict rejects without overwrite. Only the advertised V2 data method is polled for a V2 registration; malformed/throwing/empty data does not fall back. All V1 registrations and validators remain unchanged. See [Statistics V2](api_statistics_v2.md). See [current release notes](../RELEASE_NOTES.md) for package-specific acceptance; this is the shipped additive V2 contract.
