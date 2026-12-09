# Read-only Panel API v1

Optional extension for already loaded client mods, independent of the existing scalar API.

During PostSetupContent:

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

MSL v3.0.0 already registers MovementStatistics using this contract. No dependency or additional packets. Full cross-mod in-game tests remain required.

## IV-D-r1 presentation candidate

Use the same 34 UI-pixel gold-accent read-only section band as SBM/MSL, separate from editable configuration headers. Native-size fitted label and value, two full text bands inside the existing padded row panel, complete hover text with source-owner footer. The row data, permission checks, polling, navigation and registration contract are unchanged. This presentation was accepted during MSL IV-D-r1-r2 and incorporated into the shared DS. Phase V additionally suppresses a zero-editable-entry page only when every attached panel is reachable from another eligible editable page; standalone or partly unique panels remain. The navigation change is a candidate pending Phase V runtime acceptance. No registration schema or permission change.

## F.2 unified presentation candidate

Full rows use 64 UI pixels, 5px insets and two 27px native-size bands; sections 34px, 4px vertical/8px horizontal insets, 4px within-group gap and 8px between groups. Group by first section occurrence, preserve relative row order within groups and original V1 payload. Values use actual provider identity, including EVS; complete literal tooltip, optional external owner footer. No V1 schema or permission change. Typed status and V2 negotiation remain joint review items. New isolated policy fixtures: 56 checks (not executed at source authoring); actual target rendering/scale/consumer regression pending.

F.4 keeps empty V1 payload as unavailable and preserves legacy nonempty status rows literally. Row validation/copy is the same V1 contract in ReadOnlyPayloadPolicy. Selected panels are discarded if the current attachment is no longer eligible, and language changes rebuild localized presentation. No typed-state inference or version change. Joint V2 review remains required.

## Joint II additive V2 panel contract
`GetReadOnlyPanelApiVersionV2` returns 2. `RegisterReadOnlyPanelV2`, Mod owner, string panelId, string titleKey, string[] configNames, string dataCallV1, string dataCallV2 returns bool. An identical V1 registration may be upgraded once; conflict rejects without overwrite. Only the advertised V2 data method is polled for a V2 registration; malformed/throwing/empty data does not fall back. All V1 registrations and validators remain unchanged. See [Statistics V2](api_statistics_v2.md). Actual target verification pending.
