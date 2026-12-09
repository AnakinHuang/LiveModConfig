using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using LiveModConfig.Common.Systems;

namespace LiveModConfig.Common;

internal sealed class WelcomePlayer : ModPlayer
{
    private static string L(string key, params object[] args) =>
        Language.GetTextValue("Mods.LiveModConfig.Welcome." + key, args);

    public override void OnEnterWorld()
    {
        if (Main.dedServ || Main.netMode == NetmodeID.Server || Player.whoAmI != Main.myPlayer)
            return;
        var settings = LiveModConfigClientConfig.Settings;
        if (!settings.ShowWelcomeMessage)
            return;
        var hints = new List<string>();
        if (settings.ShowLauncher)
            hints.Add(L(settings.LauncherInventoryOnly ? "InventoryLauncher" : "Launcher"));
        if (settings.ShowStatusBuff)
            hints.Add(L("Status"));
        if (settings.ShowLauncher)
            hints.Add(L("Drag"));
        if (DiscoveryProbe.ScanKey is ModKeybind binding)
        {
            string[] keys = binding.GetAssignedKeys().Concat(binding.GetAssignedKeys(InputMode.XBoxGamepad))
                .Where(value => !string.IsNullOrWhiteSpace(value)).Distinct().ToArray();
            if (keys.Length > 0)
                hints.Add(L("Toggle", string.Join(" / ", keys)));
        }
        hints.Add(L("Settings"));
        Main.NewText($"{L("Title")} v{Mod.Version} · [c/E3C989:{L("Greeting")}]{string.Join(L("Separator"), hints)}{L("End")}", Color.White);
    }
}
