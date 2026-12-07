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

    // Keep only complete color tags; paint all ordinary text in the paired
    // palette, without passing other chat handlers or rewriting saved text.
    internal static string PaletteCaption(string value, Color palette)
    {
        string safe = (value ?? "").Replace('\r', ' ').Replace('\n', ' ');
        string hex = $"{palette.R:X2}{palette.G:X2}{palette.B:X2}";
        string Paint(string text) => text.Length == 0 ? "" :
            "[c/" + hex + ":" + text.Replace('[', '［').Replace(']', '］') + "]";
        var result = new StringBuilder();
        int start = 0;
        foreach (Match tag in ColorTag.Matches(safe))
        {
            result.Append(Paint(safe.Substring(start, tag.Index - start)));
            result.Append(tag.Value);
            start = tag.Index + tag.Length;
        }
        result.Append(Paint(safe[start..]));
        return result.ToString();
    }

    // Split a Latin/CJK bilingual title only between complete native color
    // tags. Unrecognized third-party titles retain their original caption.
    internal static string[] SplitBilingualTitle(string value)
    {
        value = Normalize(value);
        foreach (Match boundary in Regex.Matches(value, @"(?<=\]) +(?=\[c/[0-9a-fA-F]{6}:[\u3400-\u9FFF])"))
        {
            string first = value[..boundary.Index];
            string second = value[(boundary.Index + boundary.Length)..];
            string plainFirst = ConfigLocalization.PlainDisplay(first);
            if (Regex.IsMatch(plainFirst, "[A-Za-z]") && !Regex.IsMatch(plainFirst, @"[\u3400-\u9FFF]"))
                return new[] { first, second };
        }
        return new[] { value };
    }

    internal static string[] FitTitleLines(string[] lines, float pixels, float scale)
    {
        if (lines.Length == 1)
            return new[] { Fit(lines[0], pixels, scale) };

        // The sidebar is narrow; allow one extra line per language. Measure
        // native rich text and rebuild complete tags, never split raw markup.
        var result = new List<string>();
        try
        {
            var font = FontAssets.MouseText.Value;
            foreach (string line in lines)
            {
                if (Measure(font, line, scale) <= pixels || pixels <= 0f)
                {
                    result.Add(Fit(line, pixels, scale));
                    continue;
                }

                List<Part> parts = ParseParts(line);
                int count = 0;
                foreach (Part part in parts)
                    count += part.Offsets.Length;
                int lo = 0, hi = count;
                while (lo < hi)
                {
                    int mid = lo + (hi - lo + 1) / 2;
                    if (Measure(font, Slice(parts, 0, mid), scale) <= pixels)
                        lo = mid;
                    else
                        hi = mid - 1;
                }

                if (lo == 0 || lo == count)
                {
                    result.Add(Fit(line, pixels, scale));
                    continue;
                }

                // Prefer a word boundary in English; CJK may break between
                // complete Unicode text elements. Keep all non-space text.
                int split = lo;
                for (int i = lo; i > 1; i--)
                {
                    if (string.IsNullOrWhiteSpace(ConfigLocalization.PlainDisplay(Slice(parts, i - 1, 1))))
                    {
                        split = i;
                        break;
                    }
                }
                result.Add(Slice(parts, 0, split).TrimEnd());
                while (split < count && string.IsNullOrWhiteSpace(ConfigLocalization.PlainDisplay(Slice(parts, split, 1))))
                    split++;
                if (split < count)
                    result.Add(Fit(Slice(parts, split, count - split), pixels, scale));
            }
            return result.ToArray();
        }
        catch (Exception)
        {
            result.Clear();
            foreach (string line in lines)
                result.Add(Fit(line, pixels, scale));
            return result.ToArray();
        }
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
            var parts = ParseParts(value);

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

    private static List<Part> ParseParts(string value)
    {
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
        return parts;
    }

    private static string Prefix(List<Part> parts, int count) => Slice(parts, 0, count);

    private static string Slice(List<Part> parts, int skip, int count)
    {
        var result = new StringBuilder();
        foreach (var part in parts)
        {
            if (count <= 0)
                break;
            if (skip >= part.Offsets.Length)
            {
                skip -= part.Offsets.Length;
                continue;
            }
            int take = Math.Min(count, part.Offsets.Length - skip);
            int begin = part.Offsets[skip];
            int stop = skip + take;
            int end = stop == part.Offsets.Length ? part.Text.Length : part.Offsets[stop];
            if (part.Color != null)
                result.Append("[c/").Append(part.Color).Append(':');
            result.Append(part.Text, begin, end - begin);
            skip = 0;
            if (part.Color != null)
                result.Append(']');
            count -= take;
        }
        return result.ToString();
    }
}
