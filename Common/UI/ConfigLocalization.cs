using System;
using System.Reflection;
using System.Linq;
using Terraria.Localization;
using Terraria.ModLoader.Config;
using Terraria.ModLoader.Config.UI;

namespace LiveModConfig.Common.UI;

// The native resolver handles LabelKey, TooltipKey, formatting arguments,
// inherited declarations and enum labels. Keep the internal API boundary here.
internal static class ConfigLocalization
{
    private static readonly MethodInfo Label = Find("GetLocalizedLabel");
    private static readonly MethodInfo Tooltip = Find("GetLocalizedTooltip");

    private static MethodInfo Find(string name) => typeof(ConfigManager).GetMethod(name,
        BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public,
        null, new[] { typeof(PropertyFieldWrapper) }, null);

    internal static string Text(ModConfig config, MemberInfo member, bool tooltip = false)
    {
        try
        {
            PropertyFieldWrapper wrapper = member switch
            {
                FieldInfo field => new PropertyFieldWrapper(field),
                PropertyInfo property => new PropertyFieldWrapper(property),
                _ => null
            };
            var method = tooltip ? Tooltip : Label;
            if (wrapper != null && method != null &&
                method.Invoke(null, new object[] { wrapper }) is string text)
                return text;
        }
        catch (Exception)
        {
            // Safe fallback if the native resolver changes or a translation is malformed.
        }

        var attributeType = tooltip ? typeof(TooltipKeyAttribute) : typeof(LabelKeyAttribute);
        var attribute = member.GetCustomAttributesData().FirstOrDefault(a => a.AttributeType == attributeType);
        string key = attribute?.ConstructorArguments.Count > 0
            ? attribute.ConstructorArguments[0].Value as string : null;
        key = !string.IsNullOrEmpty(key) ? key.TrimStart('$') :
            $"Mods.{config.Mod.Name}.Configs.{member.DeclaringType?.Name}.{member.Name}.{(tooltip ? "Tooltip" : "Label")}";
        if (Language.Exists(key))
        {
            string value = Language.GetTextValue(key);
            if (!string.IsNullOrWhiteSpace(value))
                return value;
        }
        return tooltip ? string.Empty : member.Name;
    }

    internal static string EnumText(ModConfig config, Type type, object value, bool tooltip = false)
    {
        if (value == null)
            return string.Empty;
        string name = Enum.GetName(type, value);
        if (name == null)
            return tooltip ? string.Empty : Language.GetTextValue("tModLoader.ModConfigUnknownEnum");
        FieldInfo field = type.GetField(name);
        return field == null ? (tooltip ? string.Empty : name) : Text(config, field, tooltip);
    }
}
