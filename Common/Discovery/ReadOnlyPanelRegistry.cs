using System;
using System.Collections.Generic;
using System.Linq;
using LiveModConfig.Common.Systems;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace LiveModConfig.Common.Discovery;

// Versioned data-only extension surface. Owner identity is a compatibility
// check, not a sandbox for already loaded third-party mod code.
internal static class ReadOnlyPanelRegistry
{
    internal const int ApiVersion = 1;
    internal static int Count => panels.Count;
    private const int MaxPanels = 128;
    private const int MaxPanelsPerMod = 16;
    private const int MaxRows = 128;
    private static readonly List<Panel> panels = new();
    private static readonly Dictionary<Panel, long> retryAfter = new();

    internal sealed record Panel(Mod Owner, string Id, string TitleKey, string[] ConfigNames, string DataCall)
    {
        internal string Title => Language.Exists(TitleKey) ? Language.GetTextValue(TitleKey) : Id;
    }

    private static bool ValidToken(string text, int max) =>
        !string.IsNullOrWhiteSpace(text) && text.Length <= max &&
        text.All(c => char.IsLetterOrDigit(c) || c is '_' or '.' or '-');

    private static bool IsLoaded(Mod owner) =>
        owner != null && ModLoader.TryGetMod(owner.Name, out Mod loaded) && ReferenceEquals(owner, loaded);

    internal static bool Register(Mod owner, string id, string titleKey, string[] configs, string dataCall)
    {
        if (!IsLoaded(owner) || !ValidToken(id, 128) || !ValidToken(titleKey, 256) ||
            !ValidToken(dataCall, 128) || configs == null || configs.Length is < 1 or > 32 ||
            configs.Any(name => !ValidToken(name, 128)))
            return false;

        Panel previous = panels.FirstOrDefault(p => ReferenceEquals(p.Owner, owner) && p.Id == id);
        if (previous != null)
            return previous.TitleKey == titleKey && previous.DataCall == dataCall &&
                previous.ConfigNames.SequenceEqual(configs, StringComparer.Ordinal);

        if (panels.Count >= MaxPanels || panels.Count(p => ReferenceEquals(p.Owner, owner)) >= MaxPanelsPerMod)
            return false;
        panels.Add(new Panel(owner, id, titleKey, (string[])configs.Clone(), dataCall));
        return true;
    }

    internal static bool HasPanel(ModConfig config) =>
        panels.Any(p => ReferenceEquals(p.Owner, config.Mod) &&
            p.ConfigNames.Contains(config.Name, StringComparer.Ordinal));

    internal static IEnumerable<Panel> ForConfig(ModConfig config) =>
        panels.Where(p => ReferenceEquals(p.Owner, config.Mod) &&
            p.ConfigNames.Contains(config.Name, StringComparer.Ordinal))
            .OrderBy(p => p.Id, StringComparer.Ordinal);

    private static bool ValidText(string value, int max, bool multiline = false) =>
        value != null && value.Length <= max &&
        value.All(c => !char.IsControl(c) || (multiline && (c is '\r' or '\n' or '\t')));

    internal static bool TryRead(Mod logger, Panel panel, out string[][] result)
    {
        result = Array.Empty<string[]>();
        try
        {
            if (!IsLoaded(panel.Owner) || !panels.Contains(panel))
                return false;
            long now = Environment.TickCount64;
            if (retryAfter.TryGetValue(panel, out long retry) && now < retry)
                return false;
            if (panel.Owner.Call(panel.DataCall) is not string[][] rows || rows.Length > MaxRows)
                throw new InvalidOperationException("Invalid row payload.");

            var ids = new HashSet<string>(StringComparer.Ordinal);
            var copy = new string[rows.Length][];
            for (int i = 0; i < rows.Length; i++)
            {
                string[] row = rows[i];
                if (row == null || row.Length != 5 || !ValidToken(row[0], 128) ||
                    !ids.Add(row[0]) || !ValidText(row[1], 128) ||
                    !ValidText(row[2], 256) || !ValidText(row[3], 256) || !ValidText(row[4], 1024, multiline: true))
                    throw new InvalidOperationException("Invalid row schema.");
                copy[i] = (string[])row.Clone();
            }
            result = copy;
            retryAfter.Remove(panel);
            return true;
        }
        catch (Exception ex)
        {
            bool firstFailure = !retryAfter.ContainsKey(panel);
            retryAfter[panel] = Environment.TickCount64 + 1000;
            if (firstFailure)
            {
                logger.Logger.Warn($"Live Mod Config read-only panel unavailable: {panel.Owner.Name}/{panel.Id}: {ex.GetType().Name}");
                DebugLog.Event("PanelTitle", panel.Owner.Name + "/" + panel.Id, DebugLog.L("PanelFailed"));
            }
            return false;
        }
    }

    internal static void Clear()
    {
        panels.Clear();
        retryAfter.Clear();
    }
}
