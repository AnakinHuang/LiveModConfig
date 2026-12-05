using System;
using System.Reflection;
using System.Linq;
using System.Text.RegularExpressions;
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
                return tooltip ? text : CleanLabel(text, member.Name);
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
                return tooltip ? value : CleanLabel(value, member.Name);
        }
        return tooltip ? string.Empty : Humanize(member.Name);
    }

    // Fit plain labels, not partially cut Terraria chat markup. Preserve the
    // original rich tooltip. Missing keys fall back to a readable member name.
    private static readonly Regex ColorTag = new(@"\[c(?:/[0-9a-fA-F]{6,8})?:([^\]\r\n]*)\]", RegexOptions.Compiled);
    private static readonly Regex OtherTag = new(@"\[[A-Za-z][A-Za-z0-9]*(?:/[^:\]\r\n]*)?:[^\]\r\n]*\]", RegexOptions.Compiled);
    private static readonly Regex WordBoundary = new(@"(?<=[a-z0-9])(?=[A-Z])|(?<=[A-Z])(?=[A-Z][a-z])", RegexOptions.Compiled);

    private static string Humanize(string name) =>
        WordBoundary.Replace(name.Replace('_', ' '), " ");

    internal static string PlainDisplay(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return "";
        value = ColorTag.Replace(value, "$1");
        return OtherTag.Replace(value, "").Replace('\r', ' ').Replace('\n', ' ').Trim();
    }

    private static string CleanLabel(string value, string fallback)
    {
        string key = value?.TrimStart('(ModConfig config, Type type, object value, bool tooltip = false)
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
);
        if (!string.IsNullOrEmpty(key) && key != value && Language.Exists(key))
            value = Language.GetTextValue(key);
        string label = PlainDisplay(value);
        if (label.Length == 0 || label == fallback || label.StartsWith("$") ||
            label.StartsWith("Mods.", StringComparison.Ordinal) ||
            label.StartsWith("tModLoader.", StringComparison.Ordinal))
            return Humanize(fallback);
        return label;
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
