using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Linq;
using Newtonsoft.Json;
using Microsoft.Xna.Framework;
using LiveModConfig.Common.Editing;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace LiveModConfig.Common.Discovery;

internal static class ConfigDiscovery
{
    // The 1.4.4 registry is internal. Isolate this dependency here; fail closed
    // if a future tModLoader build changes its layout. Never instantiate configs.
    internal static bool TryCollect(Mod owner, out List<ConfigDescriptor> result)
    {
        result = new List<ConfigDescriptor>();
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
                if (mod == owner || mod.Name == "ModLoader" ||
                    !registry.TryGetValue(mod, out List<ModConfig> configs))
                    continue;

                foreach (ModConfig config in configs)
                {
                    try
                    {
                        // Only the local Host & Play host gets the server editor in multiplayer.
                        if (!ConfigAccess.CanEdit(config))
                            continue;

                        // A custom reload predicate cannot be inferred from attributes.
                        MethodInfo reload = config.GetType().GetMethod(nameof(ModConfig.NeedsReload),
                            new[] { typeof(ModConfig) });
                        if (reload?.DeclaringType != typeof(ModConfig))
                            continue;

                        var entries = new List<ConfigEntry>();
                        foreach (MemberInfo member in config.GetType().GetMembers(BindingFlags.Public | BindingFlags.Instance))
                        {
                            try
                            {
                                if (ConfigFilter.TryDescribe(config, member, out ConfigEntry entry))
                                    entries.Add(entry);
                            }
                            catch (Exception ex)
                            {
                                // Invalid third-party metadata should not hide its siblings.
                                owner.Logger.Warn($"Live Mod Config skipped member {mod.Name}/{config.Name}/{member.Name}: {ex.GetType().Name}");
                            }
                        }

                        if (entries.Count != 0)
                            result.Add(new ConfigDescriptor(config, entries));
                    }
                    catch (Exception ex)
                    {
                        owner.Logger.Warn($"Skipping config {mod.Name}/{config.Name}: {ex.GetType().Name}");
                    }
                }
            }
            return true;
        }
        catch (Exception ex)
        {
            result.Clear();
            owner.Logger.Warn($"Live Mod Config discovery failed: {ex.GetType().Name}");
            return false;
        }
    }
}

internal static class ConfigFilter
{
    internal static bool TryDescribe(ModConfig config, MemberInfo member, out ConfigEntry entry)
    {
        entry = null;
        if (member.DeclaringType == typeof(ModConfig) ||
            Attribute.IsDefined(member, typeof(JsonIgnoreAttribute), true) ||
            Attribute.IsDefined(member, typeof(ReloadRequiredAttribute), true))
            return false;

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

        // Do not substitute arbitrary custom UI semantics. Only the known
        // Movement Speed Limiter scalar slider is a supported integration.
        bool customUI = Attribute.IsDefined(member, typeof(CustomModConfigItemAttribute), true) ||
                        type.IsDefined(typeof(CustomModConfigItemAttribute), true);
        if (customUI && !IsKnownMovementAdjustment(config, member, type))
            return false;

        if (type != typeof(bool) && !type.IsEnum && type != typeof(int) &&
            type != typeof(float) && type != typeof(double) &&
            type != typeof(Color) && type != typeof(string))
            return false;

        if (type.IsEnum && type.IsDefined(typeof(FlagsAttribute), false))
            return false;

        var candidate = new ConfigEntry(member, type);
        // Free-form strings are supported, but a malformed explicit choice
        // list must not silently become an unrestricted text field.
        if (type == typeof(string) && AdditionalValueTypes.HasStringOptions(candidate) &&
            AdditionalValueTypes.Options(candidate).Length == 0)
            return false;
        // Hue-only and other HSL-specific editors have different semantics.
        if (type == typeof(Color) && Attribute.IsDefined(member, typeof(ColorHSLSliderAttribute), true))
            return false;
        if (type == typeof(int) || type == typeof(float) || type == typeof(double))
        {
            if (!NumericSpec.TryCreate(candidate, out _))
                return false;
        }

        entry = candidate;
        return true;
    }

    private static bool IsKnownMovementAdjustment(ModConfig config, MemberInfo member, Type type)
    {
        Type configType = config.GetType();
        if (config.Mod.Name != "MovementSpeedLimiter" ||
            (configType.FullName != "MovementSpeedLimiter.Common.MovementSpeedClientConfig" &&
             configType.FullName != "MovementSpeedLimiter.Common.MovementSpeedServerConfig") ||
            type != typeof(float) || member is not FieldInfo ||
            member.DeclaringType != configType)
            return false;

        Type editorType = member.GetCustomAttribute<CustomModConfigItemAttribute>(true)?.Type;
        if (editorType?.FullName != "MovementSpeedLimiter.Common.UI.MovementSpeedAdjustmentElement" ||
            editorType.Assembly != configType.Assembly)
            return false;

        return member.Name is "SpeedAdjustment" or "AccelerationAdjustment" or
            "JumpHeightAdjustment" or "JumpSpeedAdjustment" or
            "FlightHeightAdjustment" or "FlightSpeedAdjustment";
    }
}
