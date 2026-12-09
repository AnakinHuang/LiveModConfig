using AnakinsQoL.Internal;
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
    private static readonly List<Panel> panels = new();
    private static readonly Dictionary<Panel, long> retryAfter = new();
    private static readonly Dictionary<Panel, string> v2Calls = new();

    internal sealed record Panel(Mod Owner, string Id, string TitleKey, string[] ConfigNames, string DataCall)
    {
        internal string Title => Language.Exists(TitleKey) ? Language.GetTextValue(TitleKey) : Id;
    }

    private static bool IsLoaded(Mod owner) =>
        owner != null && ModLoader.TryGetMod(owner.Name, out Mod loaded) && ReferenceEquals(owner, loaded);

    internal static bool Register(Mod owner, string id, string titleKey, string[] configs, string dataCall)
    {
        if (!IsLoaded(owner) || !ReadOnlyPayloadPolicy.ValidToken(id, 128) || !ReadOnlyPayloadPolicy.ValidToken(titleKey, 256) ||
            !ReadOnlyPayloadPolicy.ValidToken(dataCall, 128) || configs == null || configs.Length is < 1 or > 32 ||
            configs.Any(name => !ReadOnlyPayloadPolicy.ValidToken(name, 128)))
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

    internal static bool RegisterV2(Mod owner, string id, string titleKey, string[] configs, string dataCall, string dataCallV2)
    {
        if (!ReadOnlyPayloadPolicy.ValidToken(dataCallV2, 128) || dataCall == dataCallV2) return false;
        if (!Register(owner, id, titleKey, configs, dataCall)) return false;
        Panel panel = panels.First(p => ReferenceEquals(p.Owner, owner) && p.Id == id);
        if (v2Calls.TryGetValue(panel, out string existing)) return existing == dataCallV2;
        // Preserve selected panel identity and immutable dictionary-key fields.
        // The version extension is stored separately, not in record equality.
        v2Calls[panel] = dataCallV2;
        retryAfter.Remove(panel);
        return true;
    }

    internal static bool HasPanel(ModConfig config) =>
        panels.Any(p => ReferenceEquals(p.Owner, config.Mod) &&
            p.ConfigNames.Contains(config.Name, StringComparer.Ordinal));

    internal static IEnumerable<Panel> ForConfig(ModConfig config) =>
        panels.Where(p => ReferenceEquals(p.Owner, config.Mod) &&
            p.ConfigNames.Contains(config.Name, StringComparer.Ordinal))
            .OrderBy(p => p.Id, StringComparer.Ordinal);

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
            bool valid = v2Calls.TryGetValue(panel, out string v2Call)
                ? StatisticsRows.TryCopy(panel.Owner.Call(v2Call), 128, out result)
                : ReadOnlyPayloadPolicy.TryCopy(panel.Owner.Call(panel.DataCall), out result);
            if (!valid)
                throw new InvalidOperationException("Invalid row payload or schema.");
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
                DebugLog.Event("PanelTitle", panel.Owner.Name + "/" + panel.Id, "PanelFailed");
            }
            return false;
        }
    }

    internal static void Clear()
    {
        panels.Clear();
        retryAfter.Clear();
        v2Calls.Clear();
    }
}
