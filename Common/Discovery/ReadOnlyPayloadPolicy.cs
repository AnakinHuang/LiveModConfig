using System;
using System.Collections.Generic;
using System.Linq;

namespace LiveModConfig.Common.Discovery;

// Existing V1 contract, extracted for direct regression testing.
internal static class ReadOnlyPayloadPolicy
{
    private const int MaxRows = 128;
    internal static bool ValidToken(string text, int max) =>
        !string.IsNullOrWhiteSpace(text) && text.Length <= max &&
        text.All(c => char.IsLetterOrDigit(c) || c is '_' or '.' or '-');

    private static bool ValidText(string value, int max, bool multiline = false) =>
        value != null && value.Length <= max &&
        value.All(c => !char.IsControl(c) || (multiline && (c is '\r' or '\n' or '\t')));

    // Caller supplies a literal, already escaped caption and a locally
    // selected semantic color. Never emit an empty native color tag.
    internal static string ValueHoverLine(string safeValue, string hex) =>
        string.IsNullOrWhiteSpace(safeValue) ? "" : "\n[c/" + hex + ":" + safeValue + "]";

    internal static bool TryCopy(object payload, out string[][] result)
    {
        result = Array.Empty<string[]>();
        if (payload is not string[][] rows || rows.Length > MaxRows) return false;
        var ids = new HashSet<string>(StringComparer.Ordinal);
        var copy = new string[rows.Length][];
        for (int i = 0; i < rows.Length; i++)
        {
            string[] row = rows[i];
            if (row == null || row.Length != 5 || !ValidToken(row[0], 128) ||
                !ids.Add(row[0]) || !ValidText(row[1], 128) ||
                !ValidText(row[2], 256) || !ValidText(row[3], 256) ||
                !ValidText(row[4], 1024, multiline: true)) return false;
            copy[i] = (string[])row.Clone();
        }
        result = copy;
        return true;
    }
}
