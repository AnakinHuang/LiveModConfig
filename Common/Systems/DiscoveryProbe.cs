using System.Collections.Generic;
using Terraria;
using Terraria.GameInput;
using Terraria.Localization;
using Terraria.ModLoader;
using LiveModConfig.Common.Discovery;

namespace LiveModConfig.Common.Systems;

// Temporary diagnostic entry point: F8 scans configs on demand, never edits them.
internal sealed class DiscoveryProbe : ModSystem
{
    internal static ModKeybind ScanKey { get; private set; }

    public override void Load()
    {
        if (!Main.dedServ)
            ScanKey = KeybindLoader.RegisterKeybind(Mod, "ScanConfigs", "F8");
    }

    public override void Unload() => ScanKey = null;
}

internal sealed class DiscoveryProbePlayer : ModPlayer
{
    public override void ProcessTriggers(TriggersSet triggersSet)
    {
        if (Main.gameMenu || Main.drawingPlayerChat || PlayerInput.WritingText ||
            DiscoveryProbe.ScanKey?.JustPressed != true)
            return;

        const string prefix = "Mods.LiveModConfig.Diagnostics.";
        if (!ConfigDiscovery.TryCollect(Mod, out List<ConfigDescriptor> configs))
        {
            Main.NewText(Language.GetTextValue(prefix + "Unavailable"));
            return;
        }

        var mods = new HashSet<string>();
        int count = 0;
        foreach (ConfigDescriptor descriptor in configs)
        {
            mods.Add(descriptor.Config.Mod.Name);
            count += descriptor.Entries.Count;
            Mod.Logger.Info($"{descriptor.Config.FullName}: {descriptor.Entries.Count} eligible entries");
            foreach (ConfigEntry entry in descriptor.Entries)
                Mod.Logger.Info($"  {entry.Member.Name} ({entry.ValueType.Name})");
        }
        Main.NewText(Language.GetTextValue(prefix + "ScanComplete", mods.Count, configs.Count, count));
    }
}
