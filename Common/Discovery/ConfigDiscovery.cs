using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Linq;
using Newtonsoft.Json;
using Microsoft.Xna.Framework;
using LiveModConfig.Common.Editing;
using LiveModConfig.Common.Diagnostics;
using LiveModConfig.Common.Systems;
using LiveModConfig.Common.UI;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace LiveModConfig.Common.Discovery;

internal static class ConfigDiscovery
{
    // The 1.4.4 registry is internal. Isolate this dependency here; fail closed
    // if a future tModLoader build changes its layout. Never instantiate configs.
    internal static bool TryCollect(Mod owner, out List<ConfigDescriptor> result,
        bool allowUnverifiedCustomEditors = false)
    {
        result = new List<ConfigDescriptor>();
        LmcStatistics.InvalidateDiscovery();
        int encountered = 0, metadataErrors = 0;
        DebugLog.Scan scan = DebugLog.Enabled ? new DebugLog.Scan(owner) : null;
        try
        {
            FieldInfo registryField = typeof(ConfigManager).GetField(
                "Configs", BindingFlags.Static | BindingFlags.NonPublic);
            if (registryField?.GetValue(null) is not IDictionary<Mod, List<ModConfig>> registry)
            {
                owner.Logger.Warn("Live Mod Config: active config registry unavailable.");
                return false;
            }

            foreach (Mod mod in ModLoader.Mods)
            {
                if (!LmcPolicy.IncludeOwner(mod == owner, LiveModConfigClientConfig.Settings.ShowOwnSettings) || mod.Name == "ModLoader" ||
                    !registry.TryGetValue(mod, out List<ModConfig> configs))
                    continue;

                foreach (ModConfig config in configs)
                {
                    encountered++;
                    try
                    {
                        // Native server authority decides; explicitly opted-in series configs may expose guest editing.
                        if (!ConfigAccess.CanEdit(config))
                        {
                            scan?.Skip(config.FullName, "Permission");
                            continue;
                        }

                        // A custom reload predicate cannot be inferred from attributes.
                        MethodInfo reload = config.GetType().GetMethod(nameof(ModConfig.NeedsReload),
                            new[] { typeof(ModConfig) });
                        if (reload?.DeclaringType != typeof(ModConfig))
                        {
                            scan?.Skip(config.FullName, "CustomReload");
                            if (ReadOnlyPanelRegistry.HasPanel(config))
                                result.Add(new ConfigDescriptor(config, Array.Empty<ConfigEntry>()));
                            continue;
                        }

                        var entries = new List<ConfigEntry>();
                        string section = null;
                        foreach (var wrapper in ConfigManager.GetFieldsAndProperties(config))
                        {
                            MemberInfo member = wrapper.MemberInfo;
                            try
                            {
                                if (member is not FieldInfo && member is not PropertyInfo)
                                    continue;
                                if (member.DeclaringType == typeof(ModConfig))
                                    continue;
                                // Carry native headers across filtered members, without
                                // exposing those members or their editors.
                                if (!Attribute.IsDefined(member, typeof(JsonIgnoreAttribute), true) ||
                                    Attribute.IsDefined(member, typeof(ShowDespiteJsonIgnoreAttribute), true))
                                    section = ConfigPresentation.Header(config, member) ?? section;
                                if (ConfigFilter.TryDescribe(config, member, out ConfigEntry entry, out string reason, allowUnverifiedCustomEditors))
                                    entries.Add(entry with { Section = section });
                                else
                                    scan?.Skip(config.FullName + "/" + member.Name, reason);
                            }
                            catch (Exception ex)
                            {
                                // Invalid third-party metadata should not hide its siblings.
                                metadataErrors++;
                                scan?.Skip(config.FullName + "/" + member.Name, "MetadataError");
                                owner.Logger.Warn($"Live Mod Config skipped member {mod.Name}/{config.Name}/{member.Name}: {ex.GetType().Name}");
                            }
                        }

                        if (entries.Count != 0 || ReadOnlyPanelRegistry.HasPanel(config))
                            result.Add(new ConfigDescriptor(config, entries));
                    }
                    catch (Exception ex)
                    {
                        metadataErrors++;
                        scan?.Skip(config.FullName, "MetadataError");
                        owner.Logger.Warn($"Skipping config {mod.Name}/{config.Name}: {ex.GetType().Name}");
                    }
                }
            }
            // Suppress only redundant panel-only pages. The same registered
            // panel object is shared across its eligible attachments.
            var reachable = result.Where(c => c.Entries.Count > 0)
                .SelectMany(c => ReadOnlyPanelRegistry.ForConfig(c.Config)).ToHashSet();
            result.RemoveAll(c => !LmcPolicy.KeepPage(c.Entries.Count > 0,
                ReadOnlyPanelRegistry.ForConfig(c.Config), reachable));
            LmcStatistics.RecordDiscovery(result, encountered, metadataErrors, allowUnverifiedCustomEditors);
            scan?.Finish(result.Count, result.Sum(c => c.Entries.Count));
            return true;
        }
        catch (Exception ex)
        {
            result.Clear();
            LmcStatistics.InvalidateDiscovery();
            owner.Logger.Warn($"Live Mod Config discovery failed: {ex.GetType().Name}");
            return false;
        }
    }
}

internal static class ConfigFilter
{
    internal static bool TryDescribe(ModConfig config, MemberInfo member, out ConfigEntry entry,
        bool allowUnverifiedCustomEditors = false) =>
        TryDescribe(config, member, out entry, out _, allowUnverifiedCustomEditors);

    internal static bool TryDescribe(ModConfig config, MemberInfo member, out ConfigEntry entry,
        out string reason, bool allowUnverifiedCustomEditors = false)
    {
        entry = null;
        reason = "ReadOnlyMember";
        if (!ConfigAccess.CanEditMember(config, member.Name))
        {
            reason = "Permission";
            return false;
        }
        // Self-editing uses the same native pipeline; the safety preference
        // remains host/single-player only, even in reset and stale rows.
        if (config is LiveModConfigClientConfig &&
            !LmcPolicy.CanEditOwnMember(LiveModConfigClientConfig.Settings.ShowOwnSettings,
                member.Name == nameof(LiveModConfigClientConfig.SafeMode), ConfigAccess.CanChangeSafetyFilter(),
                member.Name == nameof(LiveModConfigClientConfig.ShowOwnSettings)))
        {
            reason = "Permission";
            return false;
        }
        if (member.DeclaringType == typeof(ModConfig))
            return false;
        if (Attribute.IsDefined(member, typeof(JsonIgnoreAttribute), true) &&
            !SeriesConfigControls.IsVisibilityBatch(config, member))
        {
            reason = "IgnoredMember";
            return false;
        }
        if (Attribute.IsDefined(member, typeof(ReloadRequiredAttribute), true))
        {
            reason = "ReloadMember";
            return false;
        }

        Type type;
        switch (member)
        {
            case FieldInfo f when !f.IsInitOnly && !f.IsLiteral:
                type = f.FieldType;
                break;
            case PropertyInfo p when p.GetMethod?.IsPublic == true &&
                                     p.SetMethod?.IsPublic == true &&
                                     p.GetIndexParameters().Length == 0 &&
                                     !p.SetMethod.ReturnParameter.GetRequiredCustomModifiers()
                                         .Contains(typeof(IsExternalInit)):
                type = p.PropertyType;
                break;
            default:
                return false;
        }

        if (Attribute.IsDefined(type, typeof(ReloadRequiredAttribute), true))
        {
            reason = "ReloadMember";
            return false;
        }

        reason = "UnsupportedType";
        if (type != typeof(bool) && !type.IsEnum && type != typeof(int) &&
            type != typeof(float) && type != typeof(double) &&
            type != typeof(Color) && type != typeof(string))
            return false;
        if (type.IsEnum && type.IsDefined(typeof(FlagsAttribute), false))
            return false;

        // Safe mode only relaxes this exact compatibility gate. We never
        // instantiate the author's UI or bypass native validation.
        var customUI = member.GetCustomAttribute<CustomModConfigItemAttribute>(true) ??
                       type.GetCustomAttribute<CustomModConfigItemAttribute>(true);
        bool unverified = customUI != null && !ScalarEditorRegistry.IsRegistered(config.Mod, customUI.Type, type);
        if (unverified && (!allowUnverifiedCustomEditors || !ConfigAccess.CanChangeSafetyFilter()))
        {
            reason = "CustomEditor";
            return false;
        }

        var candidate = new ConfigEntry(member, type, unverified);
        reason = "InvalidMetadata";
        if (type == typeof(string) && AdditionalValueTypes.HasStringOptions(candidate) &&
            AdditionalValueTypes.Options(candidate).Length == 0)
            return false;
        if (type == typeof(Color) && Attribute.IsDefined(member, typeof(ColorHSLSliderAttribute), true))
            return false;
        if ((type == typeof(int) || type == typeof(float) || type == typeof(double)) &&
            !NumericSpec.TryCreate(candidate, out _))
            return false;

        reason = "";
        entry = candidate;
        return true;
    }
}
