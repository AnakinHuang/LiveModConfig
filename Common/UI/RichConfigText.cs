using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Xna.Framework;
using ReLogic.Graphics;
using Terraria.GameContent;
using Terraria.UI.Chat;

namespace LiveModConfig.Common.UI;

// Use native UIText/UITextPanel rendering, not a new renderer or a custom
// tag handler. Labels only opt in to native color tags and ordinary Unicode.
internal static class RichConfigText
{
    private static readonly Regex ColorTag = new(
        @"\[c/(?<color>[0-9a-fA-F]{8}|[0-9a-fA-F]{6}):(?<text>[^\[\]\r\n]+)\]", RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    internal static string Normalize(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return string.Empty;

        // Native format matching also recognizes arbitrary registered handlers.
        // Never pass those handlers through for compact row captions.
        string normalized = ChatManager.Regexes.Format.Replace(value.Replace('\r', ' ').Replace('\n', ' '), match =>
        {
            Match color = ColorTag.Match(match.Value);
            if (!color.Success || color.Index != 0 || color.Length != match.Length)
                return " ";

            // Native ColorTagHandler reads the low RGB bytes of a hex value.
            string rgb = color.Groups["color"].Value;
            return "[c/" + rgb[^6..] + ":" + color.Groups["text"].Value + "]";
        });
        return normalized.Trim();
    }

    internal static string Fit(string value, float pixels, float scale)
    {
        if (string.IsNullOrEmpty(value) || pixels <= 0f || scale <= 0f)
            return string.Empty;

        value = Normalize(value);
        if (value.Length == 0)
            return string.Empty;

        var font = FontAssets.MouseText.Value;
        const string suffix = "...";
        try
        {
            if (Measure(font, value, scale) <= pixels)
                return value;
            if (Measure(font, suffix, scale) > pixels)
                return string.Empty;

            // Split only complete, supported tags. Binary-search visible text
            // elements and rebuild balanced color tags for the chosen prefix.
            var parts = new List<Part>();
            int start = 0;
            foreach (Match native in ChatManager.Regexes.Format.Matches(value))
            {
                Match tag = ColorTag.Match(native.Value);
                if (!tag.Success || tag.Length != native.Length)
                    continue;
                Add(parts, value.Substring(start, native.Index - start), null);
                Add(parts, tag.Groups["text"].Value, tag.Groups["color"].Value);
                start = native.Index + native.Length;
            }
            Add(parts, value[start..], null);

            int count = 0;
            foreach (var part in parts)
                count += part.Offsets.Length;
            int lo = 0, hi = count;
            while (lo < hi)
            {
                int mid = lo + (hi - lo + 1) / 2;
                if (Measure(font, Prefix(parts, mid) + suffix, scale) <= pixels)
                    lo = mid;
                else
                    hi = mid - 1;
            }
            return Prefix(parts, lo) + suffix;
        }
        catch (Exception)
        {
            // An unexpected font/tag failure cannot expose internal config
            // identifiers or leave an unbalanced rich tag on screen.
            return LiveConfigUIState.Fit(ConfigLocalization.PlainDisplay(value), pixels, scale);
        }
    }

    private static float Measure(DynamicSpriteFont font, string value, float scale) =>
        ChatManager.GetStringSize(font, value, new Vector2(scale)).X;

    private sealed record Part(string Text, string Color, int[] Offsets);

    private static void Add(List<Part> parts, string text, string color)
    {
        if (text.Length > 0)
            parts.Add(new Part(text, color, StringInfo.ParseCombiningCharacters(text)));
    }

    private static string Prefix(List<Part> parts, int count)
    {
        var result = new StringBuilder();
        foreach (var part in parts)
        {
            if (count <= 0)
                break;
            int take = Math.Min(count, part.Offsets.Length);
            int end = take == part.Offsets.Length ? part.Text.Length : part.Offsets[take];
            if (part.Color != null)
                result.Append("[c/").Append(part.Color).Append(':');
            result.Append(part.Text, 0, end);
            if (part.Color != null)
                result.Append(']');
            count -= take;
        }
        return result.ToString();
    }
}
