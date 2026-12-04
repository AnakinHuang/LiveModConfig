using System;
using System.Globalization;
using System.Linq;
using System.Reflection;
using Microsoft.Xna.Framework;
using Terraria.ModLoader.Config;
using LiveModConfig.Common.Discovery;

namespace LiveModConfig.Common.Editing;

internal static class AdditionalValueTypes
{
    internal const int MaxTextLength = 4096;

    internal static bool HasStringOptions(ConfigEntry entry) =>
        Attribute.IsDefined(entry.Member, typeof(OptionStringsAttribute), true);

    internal static bool IsFreeText(ConfigEntry entry) =>
        entry.ValueType == typeof(string) && !HasStringOptions(entry);

    // A single-line editor: preserve all ordinary whitespace and Unicode,
    // but reject control characters and excessively long new values.
    internal static bool IsValidText(string text) =>
        text != null && text.Length <= MaxTextLength && !text.Any(char.IsControl);

    internal static string[] Options(ConfigEntry entry)
    {
        string[] values = entry.Member.GetCustomAttribute<OptionStringsAttribute>(true)?.OptionLabels;
        return values == null ? Array.Empty<string>() :
            values.Where(s => s != null).Distinct(StringComparer.Ordinal).ToArray();
    }

    internal static bool NoAlpha(ConfigEntry entry) =>
        Attribute.IsDefined(entry.Member, typeof(ColorNoAlphaAttribute), true);

    internal static string FormatColor(Color color, bool noAlpha) =>
        noAlpha ? $"#{color.R:X2}{color.G:X2}{color.B:X2}" :
            $"#{color.R:X2}{color.G:X2}{color.B:X2}{color.A:X2}";

    internal static bool TryParseColor(string text, Color current, bool noAlpha, out Color result)
    {
        result = current;
        string hex = text.Trim();
        if (hex.StartsWith("#"))
            hex = hex.Substring(1);
        if (hex.Length != 6 && (noAlpha || hex.Length != 8))
            return false;
        if (!uint.TryParse(hex, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out uint bits))
            return false;
        if (hex.Length == 6)
            result = new Color((byte)(bits >> 16), (byte)(bits >> 8), (byte)bits, current.A);
        else
            result = new Color((byte)(bits >> 24), (byte)(bits >> 16), (byte)(bits >> 8), (byte)bits);
        return true;
    }
}
