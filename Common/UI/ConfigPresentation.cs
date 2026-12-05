using System;
using System.Linq;
using System.Reflection;
using LiveModConfig.Common.Discovery;
using Microsoft.Xna.Framework;
using Terraria.Localization;
using Terraria.ModLoader.Config;

namespace LiveModConfig.Common.UI;

// Presentation metadata only. Do not construct external custom UI or call
// property getters; invalid style metadata must not affect eligibility.
internal static class ConfigPresentation
{
    private static readonly MethodInfo LocalizedHeader = typeof(ConfigManager).GetMethod("GetLocalizedHeader",
        BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public,
        null, new[] { typeof(MemberInfo) }, null);
    internal static string Header(ModConfig config, MemberInfo member)
    {
        try
        {
            var data = member.GetCustomAttributesData().FirstOrDefault(a => a.AttributeType == typeof(HeaderAttribute));
            if (data == null || data.ConstructorArguments.Count != 1 ||
                data.ConstructorArguments[0].Value is not string name || string.IsNullOrWhiteSpace(name))
                return null;

            // The native resolver knows the declaring assembly's localization
            // owner (including inherited configs). Failure only affects style.
            try
            {
                if (LocalizedHeader?.Invoke(null, new object[] { member }) is HeaderAttribute header &&
                    !string.IsNullOrWhiteSpace(header.Header))
                    return header.Header;
            }
            catch (Exception) { }

            string key = name.StartsWith("$", StringComparison.Ordinal)
                ? name[1..] : $"Mods.{config.Mod.Name}.Configs.{member.DeclaringType?.Name}.Headers.{name}";
            if (Language.Exists(key))
                return Language.GetTextValue(key);
            return null;
        }
        catch (Exception)
        {
            return null;
        }
    }

    internal static Color? PageColor(ModConfig config)
    {
        try
        {
            return config.GetType().GetCustomAttribute<BackgroundColorAttribute>(true)?.Color;
        }
        catch (Exception)
        {
            return null;
        }
    }

    internal static Color? RowColor(ConfigEntry entry)
    {
        try
        {
            return (entry.Member.GetCustomAttribute<BackgroundColorAttribute>(true) ??
                entry.ValueType.GetCustomAttribute<BackgroundColorAttribute>(true))?.Color;
        }
        catch (Exception)
        {
            return null;
        }
    }

    internal static Color? SliderColor(ConfigEntry entry)
    {
        try
        {
            return (entry.Member.GetCustomAttribute<SliderColorAttribute>(true) ??
                entry.ValueType.GetCustomAttribute<SliderColorAttribute>(true))?.Color;
        }
        catch (Exception)
        {
            return null;
        }
    }
}
