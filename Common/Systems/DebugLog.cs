using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace LiveModConfig.Common.Systems;

// Chat diagnostics are optional, local, bounded and never disclose config values.
// Native tML still reports actual server acceptance/rejection in its own chat.
internal static class DebugLog
{
    private static readonly Color Accent = new(131, 185, 245);
    private static readonly Dictionary<string, long> recent = new(StringComparer.Ordinal);
    internal static bool Enabled => !Main.dedServ && !Main.gameMenu &&
        LiveModConfigClientConfig.Settings.DebugMode;

    internal static string L(string key, params object[] args) =>
        Language.GetTextValue("Mods.LiveModConfig.Diagnostics." + key, args);

    internal static void Clear() => recent.Clear();

    // Only metadata identities and localized reasons, never config values.
    private static string LogText(string text)
    {
        if (string.IsNullOrEmpty(text)) return "";
        int length = Math.Min(text.Length, 512);
        var chars = text.AsSpan(0, length).ToArray();
        for (int i = 0; i < chars.Length; i++)
            if (char.IsControl(chars[i])) chars[i] = ' ';
        return new string(chars);
    }

    internal static void Notify(string title)
    {
        if (Main.dedServ || Main.gameMenu)
            return;
        Main.NewText("[LMC]", Accent);
        Main.NewText(title, Accent);
    }

    internal static void Report(string title, IEnumerable<string> lines)
    {
        if (!Enabled)
            return;
        Notify(title);
        foreach (string line in lines)
            Main.NewText(line, Accent);
    }

    internal static void Event(string key, string target, string detail)
    {
        if (!Enabled)
            return;
        long now = Environment.TickCount64;
        string id = key + "/" + target + "/" + detail;
        if (recent.TryGetValue(id, out long time) && now - time < 3000)
            return;
        if (recent.Count >= 256)
            recent.Clear();
        recent[id] = now;
        ModContent.GetInstance<LiveModConfigMod>().Logger.Info(
            $"[LMC][DEBUG] event={LogText(key)} target={LogText(target)} detail={LogText(detail)}");
        Report(L(key), new[] { target + ": " + detail });
    }

    internal static void Edit(string target, string status)
    {
        if (!Enabled || status is "Saved" or "DefaultsRestored")
            return;
        Event(status == "RequestSent" ? "RequestTitle" : "EditTitle",
            target, Language.GetTextValue("Mods.LiveModConfig.UI." + status));
    }

    internal sealed class Scan
    {
        private const int ChatLimit = 12;
        private const int FileLimit = 256;
        private readonly Mod owner;
        private readonly Dictionary<string, int> counts = new(StringComparer.Ordinal);
        private readonly List<string> examples = new();
        private int total;

        internal Scan(Mod owner) => this.owner = owner;

        internal void Skip(string target, string reason)
        {
            counts.TryGetValue(reason, out int count);
            counts[reason] = count + 1;
            total++;
            string detail = target + ": " + L(reason);
            if (examples.Count < ChatLimit)
                examples.Add(detail);
            if (total <= FileLimit)
                owner.Logger.Info("[LMC][DEBUG][SCAN] target=" + LogText(target) + " reason=" + LogText(reason));
        }

        internal void Finish(int configs, int entries)
        {
            var lines = new List<string> { L("ScanSummary", configs, entries, total) };
            foreach (var item in counts)
                lines.Add(L(item.Key) + ": " + item.Value);
            lines.AddRange(examples);
            if (total > examples.Count)
                lines.Add(L("MoreSkipped", total - examples.Count));
            owner.Logger.Info($"[LMC][DEBUG][SCAN] configs={configs} entries={entries} skipped={total} detailed={Math.Min(total, FileLimit)}");
            Report(L("ScanTitle"), lines);
        }
    }
}
