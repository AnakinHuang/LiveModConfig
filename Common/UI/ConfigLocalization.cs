using System;
using System.Linq;
using System.Reflection;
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

    internal static string Text(ModConfig config, MemberInfo member, bool tooltip = false, bool rich = false)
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
                return tooltip ? text : CleanLabel(text, member.Name, rich);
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
                return tooltip ? value : CleanLabel(value, member.Name, rich);
        }
        return tooltip ? string.Empty : Humanize(member.Name);
    }

    // Plain labels remain the default for search and non-rich callers.
    // Rows and displayed mod/config titles opt into bounded color markup.
    private static readonly Regex ColorTag = new(@"\[c(?:/[0-9a-fA-F]{6,8})?:([^\]\r\n]*)\]", RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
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

    private static string CleanLabel(string value, string fallback, bool rich)
    {
        string key = value?.TrimStart('$');
        if (!string.IsNullOrEmpty(key) && key != value && Language.Exists(key))
            value = Language.GetTextValue(key);
        string label = PlainDisplay(value);
        if (label.Length == 0 || (label == fallback && (!rich || value == fallback)) || label.StartsWith("$") ||
            label.StartsWith("Mods.", StringComparison.Ordinal) ||
            label.StartsWith("tModLoader.", StringComparison.Ordinal))
            return Humanize(fallback);
        if (!rich)
            return label;
        string formatted = RichConfigText.Normalize(value);
        return string.IsNullOrWhiteSpace(formatted) ? label : formatted;
    }

    // Shared by the navigation button and the full editable-row tooltip.
    // The sidebar fits its own copy; tooltips retain the complete caption.
    internal static string ConfigCaption(ModConfig config, out string[] nameLines, out string scope)
    {
        nameLines = RichConfigText.SplitBilingualTitle(config.Mod.DisplayName);
        scope = LiveConfigUIState.L(config.Mode == ConfigScope.ClientSide ? "ClientScope" : "ServerScope")
            + " / " + RichConfigText.Normalize(config.DisplayName.Value);
        return string.Join("\n", nameLines) + "\n" + scope;
    }

    internal static string OwnerFooter(ModConfig config) =>
        !LiveModConfigClientConfig.Settings.ShowSourceMod || config.Mod.Name == "LiveModConfig" ? "" :
        "[c/E3C989:" + LiveConfigUIState.L("SourceMod") + "] " +
        string.Join("\n", RichConfigText.SplitBilingualTitle(config.Mod.DisplayName));

    internal static string EnumText(ModConfig config, Type type, object value, bool tooltip = false, bool rich = false)
    {
        if (value == null)
            return string.Empty;
        string name = Enum.GetName(type, value);
        if (name == null)
            return tooltip ? string.Empty : Language.GetTextValue("tModLoader.ModConfigUnknownEnum");
        FieldInfo field = type.GetField(name);
        return field == null ? (tooltip ? string.Empty : name) : Text(config, field, tooltip, rich);
    }
}
