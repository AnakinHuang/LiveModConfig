using System;

namespace LiveModConfig.Common.UI;

internal enum DeclaredPresentationKind { None, Risk, Performance, Maintained }

// Presentation only; no permission or editor discovery decision.
internal readonly record struct DeclaredPresentation(DeclaredPresentationKind Kind, string Heading)
{
    internal static DeclaredPresentation Extract(ref string text)
    {
        if (string.IsNullOrEmpty(text)) return default;
        int newline = text.IndexOf('\n');
        string first = (newline < 0 ? text : text[..newline]).TrimEnd('\r');
        foreach (var item in new[] {
            (DeclaredPresentationKind.Risk, "FF6E6E"),
            (DeclaredPresentationKind.Performance, "F0A66E"),
            (DeclaredPresentationKind.Maintained, "7DDC9B") })
        {
            string prefix = "[c/" + item.Item2 + ":［";
            const string suffix = "］]";
            if (!first.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) ||
                !first.EndsWith(suffix, StringComparison.Ordinal) ||
                first.Length <= prefix.Length + suffix.Length) continue;
            string caption = first.Substring(prefix.Length, first.Length - prefix.Length - suffix.Length);
            if (caption.Length > 80 || caption.IndexOf('[') >= 0 || caption.IndexOf(']') >= 0 ||
                string.IsNullOrWhiteSpace(caption)) return default;
            foreach (char ch in caption) if (char.IsControl(ch)) return default;
            text = newline < 0 ? string.Empty : text[(newline + 1)..];
            return new(item.Item1, first);
        }
        return default;
    }
}
