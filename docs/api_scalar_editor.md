# Scalar editor compatibility API v1

Optional developer interoperability introduced during Live Mod Config v1.1.0 development and shipped with v2.0.1. No references, weak references or dependency required. Call once from a ModSystem.PostSetupContent, after all mods have loaded:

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

Unregistered custom editors remain hidden in default Safe filter mode. Single-player users and hosts may opt out of this gate only, at their own discretion; the generic editor cannot reproduce arbitrary custom editor semantics. Guests always use safe filtering. Legacy [Movement Speed Limiter](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589) v1.x has no registration and is no longer special-cased; upgrade to the v2.0.x series for verified-by-declaration compatibility in safe mode. No change to its native config behavior.

F.4: opt-in scalar compatibility also includes provider-owned linked setters, provided their actual semantics reside in config/OnChanged rather than the custom UI. LMC invokes the edited property on a native pending clone, reads actual accepted values, and validates the whole eligible default target set after one native-order pass. Related changed scalar observations are captured only for explicit server submissions; the native server remains authoritative. No promise of observing unsupported complex objects or reproducing arbitrary custom UI. OTC registers its native map RGB editor separately from integer opacity; SBM's unrelated scalar/palette/catalog registrations have isolated failures.

## v4.2.0 linked series controls / 系列设置联动

The scalar registration protocol remains V1. LMC recognizes the registered EVS visibility batch on its exact owning configuration and guards reviewed AQoL numeric dependencies. Registration does not make arbitrary JsonIgnore members or unverified third-party editors eligible. / 标量注册协议保持 V1。LMC 仅识别已注册的 EVS 批量控件及明确的系列数值依赖，不普遍放行 JsonIgnore 成员或未经验证的第三方控件。
