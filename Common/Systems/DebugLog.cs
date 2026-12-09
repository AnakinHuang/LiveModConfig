using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace LiveModConfig.Common.Systems;

// Automatic diagnostics are log-only, local, bounded and never disclose config values.
// Native tML still reports actual server acceptance/rejection in its own chat.
internal static class DebugLog
{
    private static readonly Color Accent = new(131, 185, 245);
    private static readonly Dictionary<string, long> recent = new(StringComparer.Ordinal);
    internal static bool Enabled => !Main.dedServ && !Main.gameMenu &&
        LiveModConfigClientConfig.Settings.DebugMode;

    internal static string L(string key, params object[] args) =>
        Language.GetTextValue("Mods.LiveModConfig.Diagnostics." + key, args);

    private static bool? previousEnabled;
    internal static void Clear() { recent.Clear(); previousEnabled = null; }

    internal static void ObserveToggle()
    {
        if (Main.dedServ || Main.gameMenu) return;
        bool enabled = Enabled;
        if (previousEnabled == enabled) return;
        if (previousEnabled.HasValue || enabled)
            ModContent.GetInstance<LiveModConfigMod>().Logger.Info("[LMC][DIAGNOSTICS][STATE] enabled=" + (enabled ? "true" : "false"));
        previousEnabled = enabled;
        recent.Clear();
    }

    // Only stable metadata identities and reason codes, never config values.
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
             $"[LMC][DIAGNOSTICS][EVENT] event={LogText(key)} target={LogText(target)} detail={LogText(detail)}");
    }

    internal static void Edit(string target, string status)
    {
        if (!Enabled || status is "Saved" or "DefaultsRestored")
            return;
        Event(status == "RequestSent" ? "RequestTitle" : "EditTitle",
            target, status);
    }

    internal sealed class Scan
    {
        private const int FileLimit = 256;
        private readonly Mod owner;
        private readonly Dictionary<string, int> counts = new(StringComparer.Ordinal);
        private int total;

        internal Scan(Mod owner) => this.owner = owner;

        internal void Skip(string target, string reason)
        {
            counts.TryGetValue(reason, out int count);
            counts[reason] = count + 1;
            total++;
            if (total <= FileLimit)
                owner.Logger.Info("[LMC][DIAGNOSTICS][SCAN] target=" + LogText(target) + " reason=" + LogText(reason));
        }

        internal void Finish(int configs, int entries)
        {
            owner.Logger.Info($"[LMC][DIAGNOSTICS][SCAN] configs={configs} entries={entries} skipped={total} detailed={Math.Min(total, FileLimit)}");
            foreach (var item in counts)
                owner.Logger.Info("[LMC][DIAGNOSTICS][SCAN_REASON] reason=" + LogText(item.Key) + " count=" + item.Value.ToString(System.Globalization.CultureInfo.InvariantCulture));
        }
    }
}
