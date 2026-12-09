using AnakinsQoL.Internal;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using LiveModConfig.Common.Discovery;
using LiveModConfig.Common.Editing;
using LiveModConfig.Common.Systems;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace LiveModConfig.Common.Diagnostics;

// Aggregate facts only. No extra config discovery, provider calls, log reader,
// config values or references retained in the snapshot.
internal static class LmcStatistics
{
    private readonly record struct Context(int NetMode, bool Host, bool Relaxed, bool OwnSettings, int SeriesPermissions);
    private readonly record struct Summary(Context Context, int Encountered, int Owners,
        int EditablePages, int PanelOnlyPages, int Editable, int Unverified, int Errors,
        int Boolean, int Enum, int Int32, int Single, int Double, int Color, int String);
    private static Summary? last;
    private static int? loadedMods;

    internal static string L(string key) => Language.GetTextValue("Mods.LiveModConfig.Statistics." + key);
    private static string Count(int? value) => value?.ToString(CultureInfo.CurrentCulture) ?? L("Unavailable");
    private static string Toggle(bool value) => L(value ? "On" : "Off");
    private static Context Current(bool relaxed) =>
        new(Main.netMode, ConfigAccess.CanChangeSafetyFilter(), relaxed, LiveModConfigClientConfig.Settings.ShowOwnSettings,
            ConfigAccess.SeriesPermissionMask());

    internal static void Initialize()
    {
        if (!Main.dedServ)
            loadedMods = ModLoader.Mods.Count(mod => mod.Name != "ModLoader");
    }

    internal static bool TryLocalPlayer(out Player player)
    {
        player = null;
        if (Main.dedServ || Main.gameMenu || Main.netMode == NetmodeID.Server ||
            Main.myPlayer < 0 || Main.myPlayer >= Main.maxPlayers) return false;
        player = Main.LocalPlayer;
        return player != null && player.active && player.whoAmI == Main.myPlayer;
    }

    internal static void InvalidateDiscovery() => last = null;
    internal static void ClearAll() { last = null; loadedMods = null; }

    internal static void RecordDiscovery(IReadOnlyList<ConfigDescriptor> pages,
        int encountered, int errors, bool relaxed)
    {
        var owners = new HashSet<string>(StringComparer.Ordinal);
        int editablePages = 0, panelOnlyPages = 0, editable = 0, unverified = 0;
        int b = 0, e = 0, i = 0, f = 0, d = 0, c = 0, s = 0;
        foreach (var page in pages)
        {
            owners.Add(page.Config.Mod.Name);
            if (page.Entries.Count == 0) panelOnlyPages++;
            else editablePages++;
            foreach (var entry in page.Entries)
            {
                editable++;
                if (entry.UnverifiedCustomEditor) unverified++;
                Type type = entry.ValueType;
                if (type == typeof(bool)) b++;
                else if (type.IsEnum) e++;
                else if (type == typeof(int)) i++;
                else if (type == typeof(float)) f++;
                else if (type == typeof(double)) d++;
                else if (type == typeof(Color)) c++;
                else if (type == typeof(string)) s++;
            }
        }
        last = new(Current(relaxed), encountered, owners.Count, editablePages,
            panelOnlyPages, editable, unverified, errors, b, e, i, f, d, c, s);
    }

    private static Summary? CurrentDiscovery => last is Summary data &&
        data.Context == Current(LiveModConfigClientConfig.Relaxed) ? data : null;

    private static string AccessMode => L(Main.netMode == NetmodeID.SinglePlayer
        ? "SinglePlayer" : ConfigAccess.CanChangeSafetyFilter() ? "Host" : "Guest");

    private static string[] Row(string section, string key, string value, StatisticsValueState state = StatisticsValueState.Normal) =>
        StatisticsRows.Row(section + "." + key, L("Sections." + section), L("Labels." + key),
            value, L("Tooltips." + key), state);

    internal static string[][] GetRows() => StatisticsRows.V1(GetRowsV2());

    internal static string[][] GetRowsV2()
    {
        if (!TryLocalPlayer(out _)) return Array.Empty<string[]>();
        var scan = CurrentDiscovery;
        var settings = LiveModConfigClientConfig.Settings;
        var ui = ModContent.GetInstance<LiveConfigUISystem>();
        string launcher = ui.PublicState("Launcher"), window = ui.PublicState("ConfigWindow");
        return new[] {
            Row("Environment", "LoadedMods", Count(loadedMods), StatisticsRows.Available(loadedMods.HasValue)),
            Row("Environment", "AccessMode", AccessMode),
            Row("Environment", "SafeMode", Toggle(!LiveModConfigClientConfig.Relaxed), LiveModConfigClientConfig.Relaxed ? StatisticsValueState.Suppressed : StatisticsValueState.Normal),
            Row("Environment", "DebugMode", Toggle(settings.DebugMode)),
            Row("Discovery", "Encountered", Count(scan?.Encountered), StatisticsRows.Available(scan.HasValue)),
            Row("Discovery", "Owners", Count(scan?.Owners), StatisticsRows.Available(scan.HasValue)),
            Row("Discovery", "EditablePages", Count(scan?.EditablePages), StatisticsRows.Available(scan.HasValue)),
            Row("Discovery", "PanelOnlyPages", Count(scan?.PanelOnlyPages), StatisticsRows.Available(scan.HasValue)),
            Row("Discovery", "EditableSettings", Count(scan?.Editable), StatisticsRows.Available(scan.HasValue)),
            Row("Discovery", "Unverified", Count(scan?.Unverified), StatisticsRows.Available(scan.HasValue)),
            Row("Discovery", "MetadataErrors", Count(scan?.Errors), StatisticsRows.Available(scan.HasValue)),
            Row("Types", "Boolean", Count(scan?.Boolean), StatisticsRows.Available(scan.HasValue)),
            Row("Types", "Enum", Count(scan?.Enum), StatisticsRows.Available(scan.HasValue)),
            Row("Types", "Int32", Count(scan?.Int32), StatisticsRows.Available(scan.HasValue)),
            Row("Types", "Single", Count(scan?.Single), StatisticsRows.Available(scan.HasValue)),
            Row("Types", "Double", Count(scan?.Double), StatisticsRows.Available(scan.HasValue)),
            Row("Types", "Color", Count(scan?.Color), StatisticsRows.Available(scan.HasValue)),
            Row("Types", "String", Count(scan?.String), StatisticsRows.Available(scan.HasValue)),
            Row("Registrations", "ScalarEditor", Count(ScalarEditorRegistry.ScalarCount)),
            Row("Registrations", "TextPalette", Count(ScalarEditorRegistry.PaletteCount)),
            Row("Registrations", "TooltipCatalog", Count(ScalarEditorRegistry.CatalogCount)),
            Row("Registrations", "ReadOnlyPanel", Count(ReadOnlyPanelRegistry.Count)),
            Row("Hud", "Launcher", L("States." + launcher), StatisticsRows.Hud(launcher)),
            Row("Hud", "ConfigWindow", L("States." + window), StatisticsRows.Hud(window))
        };
    }

    internal static string StatusSummary()
    {
        string Line(string key, string value, string color = "83B9F5") =>
            "[c/E3C989:" + L("Labels." + key) + ":] [c/" + color + ":" + value + "]";
        bool relaxed = LiveModConfigClientConfig.Relaxed;
        var discovery = CurrentDiscovery;
        return Line("LoadedMods", Count(loadedMods), loadedMods.HasValue ? "83B9F5" : "AAAAAA") + "\n" +
            Line("AccessMode", AccessMode) + "\n" +
            Line("SafeMode", Toggle(!relaxed), relaxed ? "F0A66E" : "83B9F5") + "\n" +
            Line("EditableSettings", Count(discovery?.Editable), discovery.HasValue ? "83B9F5" : "AAAAAA");
    }
}
