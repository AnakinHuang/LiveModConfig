using System;
using System.Reflection;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace LiveModConfig.Common.Discovery;

// Exact, reviewed AQoL settings only. Never interpret arbitrary third-party
// member names as dependencies, nor invoke their custom UI or callbacks.
internal static class SeriesConfigControls
{
    private static bool Owns(ModConfig config, string mod, string type) =>
        config?.Mod != null && config.Mod.Name == mod &&
        config.GetType().FullName == type && config.GetType().Assembly == config.Mod.Code &&
        ModLoader.TryGetMod(mod, out var loaded) && ReferenceEquals(loaded, config.Mod);

    // A page-scoped editor tab is independent of the preset equipped by
    // the player. Only the two reviewed MSL public enum properties qualify.
    internal static bool IsMovementEditor(ModConfig config, ConfigEntry entry) =>
        entry.Member is PropertyInfo property && property.Name == "EditingProfile" &&
        property.DeclaringType == config.GetType() && entry.ValueType.IsEnum &&
        entry.ValueType.FullName == "MovementSpeedLimiter.Common.MovementProfileId" &&
        (Owns(config, "MovementSpeedLimiter", "MovementSpeedLimiter.Common.MovementSpeedClientConfig") ||
         Owns(config, "MovementSpeedLimiter", "MovementSpeedLimiter.Common.MovementSpeedServerConfig")) &&
        entry.ValueType.Assembly == config.Mod.Code;

    internal static bool IsVisibilityBatch(ModConfig config, MemberInfo member)
    {
        if (!Owns(config, "EquipmentVanitySwitch", "EquipmentVanitySwitch.Common.EVSClientConfig") ||
            member is not PropertyInfo property || property.DeclaringType != config.GetType() ||
            property.Name != "VisibilityControls" || !property.PropertyType.IsEnum ||
            property.PropertyType.FullName != "EquipmentVanitySwitch.Common.VisibilityControlState" ||
            property.PropertyType.Assembly != config.Mod.Code ||
            !Attribute.IsDefined(property, typeof(ShowDespiteJsonIgnoreAttribute), true))
            return false;
        var editor = property.GetCustomAttribute<CustomModConfigItemAttribute>(true)?.Type;
        return editor?.FullName == "EquipmentVanitySwitch.Common.UI.VisibilityBatchElement" &&
            editor.Assembly == config.Mod.Code && ScalarEditorRegistry.IsRegistered(config.Mod, editor, property.PropertyType);
    }

    internal static bool IsBatchChoice(ModConfig config, MemberInfo member, object value) =>
        !IsVisibilityBatch(config, member) || value?.ToString() is "AllOn" or "AllOff";

    internal static object NextBatchChoice(Type type, object current) =>
        Enum.Parse(type, current?.ToString() == "AllOn" ? "AllOff" : "AllOn");

    internal static bool CanAdjust(ModConfig config, MemberInfo member)
    {
        if (member == null) return false;
        string name = member.Name;
        try
        {
            if (name == "GlobalMovementScale" &&
                (Owns(config, "MovementSpeedLimiter", "MovementSpeedLimiter.Common.MovementSpeedClientConfig") ||
                 Owns(config, "MovementSpeedLimiter", "MovementSpeedLimiter.Common.MovementSpeedServerConfig")))
                return ReadBool(config, "ScaleGlobalMovement") == true;
            if (name == "GlobalOpacityScale" && Owns(config, "ProjectileEffectOpacity", "ProjectileEffectOpacity.OpacityConfig"))
                return ReadBool(config, "ScaleGlobalOpacity") == true;
            if (Owns(config, "EquipmentVanitySwitch", "EquipmentVanitySwitch.Common.EVSServerConfig"))
            {
                if (name == "NativeAccessoryLimit") return ReadBool(config, "UnlimitedNativeAccessorySlots") == false;
                if (name == "ModAccessoryLimit") return ReadBool(config, "EnableModSlotEffects") == true &&
                    ReadBool(config, "UnlimitedModAccessorySlots") == false;
            }
            if (config is LiveModConfigClientConfig local && (name == "LauncherX" || name == "LauncherY"))
                return !local.AnchorLauncherToInventory;
            return true;
        }
        catch { return false; }
    }

    // Only invoked for the exact known configuration and Boolean names above.
    private static bool? ReadBool(ModConfig config, string name)
    {
        const BindingFlags flags = BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly;
        Type type = config.GetType();
        var field = type.GetField(name, flags);
        if (field?.FieldType == typeof(bool)) return (bool)field.GetValue(config);
        var property = type.GetProperty(name, flags);
        return property?.PropertyType == typeof(bool) && property.GetMethod?.IsPublic == true &&
            property.GetIndexParameters().Length == 0 ? (bool)property.GetValue(config) : null;
    }
}
