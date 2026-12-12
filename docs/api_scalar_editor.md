# Scalar editor compatibility API v1

Use this optional API if LMC can safely edit a setting through the config property alone. The editor registration was introduced during v1.1.0 development and shipped in v2.0.1. Your mod can run without LMC, with no hard or weak reference.

只有直接写入配置属性就能正确完成验证和更新的控件，才适合注册。联动是可选的，玩家无需把 LMC 当作前置模组。

```csharp
if (ModLoader.TryGetMod("LiveModConfig", out Mod liveConfig) &&
    liveConfig.Call("GetScalarEditorApiVersion") is int version && version == 1)
{
    bool registered = liveConfig.Call("RegisterScalarEditor", Mod,
        typeof(MyScalarEditor), typeof(float)) is true;
}
```

`GetScalarEditorApiVersion` returns integer 1. `RegisterScalarEditor` returns bool (true includes duplicate registrations). Unknown commands or wrong argument shapes return null. The exact editor must be a concrete ConfigElement subclass from the supplied loaded mod's Code assembly. The exact value type must be bool, int, float, double, string, Color, or a non-flags enum. Register separately for each value type. Registrations are in-memory for this mod load and cleared on unload. Make registrations during PostSetupContent, not during rendering or gameplay. Close/reopen the overlay if necessary to rebuild discovery.

Opt in only if all members in your mod using that editor and value type are safely editable as independent scalar values, with validation and side effects in the config/OnChanged/native approval rather than editor-only code. Live Mod Config does not construct or run the custom editor. It resolves member attribute before type attribute, matches exact owner/editor/value, and uses its own existing controls and native SaveChanges. Registration does not bypass explicit numeric ranges, supported type checks, reload predicates, read-only/JsonIgnore, host/guest restrictions or target mod server approval. It is a compatibility declaration, not authentication or proof of safety; in-process mods are trusted code.

Safe mode hides unregistered custom editors. Only single players and Host & Play hosts can disable it. Guests always use Safe mode. Legacy [Movement Speed Limiter](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589) v1.x has no registration. MSL has registered compatible controls since v2.0.x. The original config page remains available.

Linked setters can participate if the config or `OnChanged` performs the work. LMC edits a pending copy and reads back the accepted values. On reset, it processes the target fields in their original order and checks the resulting values together. For server settings, only explicitly submitted changes are observed. The server decides which to accept. OTC registers its RGB editor separately. SBM isolates scalar, palette and tooltip registration failures.

## v4.2.0 linked series controls / 系列设置联动

V1 still applies. Before editing an MSL or OTC multiplier, turn on scaling. Before editing an EVS limit, turn off unlimited mode. The EVS batch action changes the four visibility controls on its own configuration. These exceptions do not expose arbitrary `JsonIgnore` members or unregistered third-party editors.

接口仍为 V1。MSL 和 OTC 要先开启整体倍率才能改倍率值。EVS 要先关闭不限数量才能改上限。批量外观操作只影响 EVS 自己的四类显示开关。其他标有 `JsonIgnore` 的成员和未注册的第三方控件不会因此开放。
