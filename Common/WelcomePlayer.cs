using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using LiveModConfig.Common.Systems;
using LiveModConfig.Common.Status;

namespace LiveModConfig.Common;

internal sealed class WelcomePlayer : ModPlayer
{
    private static string L(string key, params object[] args) =>
        Language.GetTextValue("Mods.LiveModConfig.Welcome." + key, args);

    private const int WelcomeDelayTicks = 30;
    private int pendingTicks;
    private static WelcomePlayer pendingOwner;

    internal static void ClearPending()
    {
        if (pendingOwner != null) pendingOwner.pendingTicks = 0;
        pendingOwner = null;
    }

    public override void OnEnterWorld()
    {
        if (Main.dedServ || Main.netMode == NetmodeID.Server || Player.whoAmI != Main.myPlayer) return;
        ClearPending();
        if (!LiveModConfigClientConfig.Settings.ShowWelcomeMessage) return;
        pendingOwner = this;
        pendingTicks = WelcomeDelayTicks;
    }

    public override void PlayerDisconnect()
    {
        if (ReferenceEquals(pendingOwner, this)) ClearPending();
    }

    public override void PostUpdate()
    {
        if (pendingTicks <= 0 || !ReferenceEquals(pendingOwner, this)) return;
        var settings = LiveModConfigClientConfig.Settings;
        if (Main.dedServ || Main.gameMenu || Main.netMode == NetmodeID.Server ||
            Player.whoAmI != Main.myPlayer || !Player.active || !ReferenceEquals(Player, Main.LocalPlayer) ||
            !settings.ShowWelcomeMessage)
        {
            ClearPending();
            return;
        }
        if (--pendingTicks != 0) return;
        ClearPending();
        var hints = new List<string>();
        if (settings.ShowLauncher)
            hints.Add(L(settings.LauncherInventoryOnly ? "InventoryLauncher" : "Launcher"));
        int slot = Player.FindBuffIndex(ModContent.BuffType<LiveConfigStatusBuff>());
        if (settings.ShowStatusBuff && !Player.dead && slot >= 0 &&
            slot < Player.buffTime.Length && Player.buffTime[slot] > 0)
            hints.Add(L("Status"));
        if (settings.ShowLauncher) hints.Add(L("Drag"));
        if (DiscoveryProbe.ScanKey is ModKeybind binding)
        {
            string[] keys = binding.GetAssignedKeys().Concat(binding.GetAssignedKeys(InputMode.XBoxGamepad))
                .Where(value => !string.IsNullOrWhiteSpace(value)).Distinct().ToArray();
            if (keys.Length > 0) hints.Add(L("Toggle", string.Join(" / ", keys)));
        }
        hints.Add(L("Settings"));
        Main.NewText($"{L("Title")} [c/AAAAAA:- v{Mod.Version}]\n[c/E3C989:{L("Greeting")}]\n{string.Join("\n", hints)}",
            new Color(131, 185, 245));
    }
}

internal sealed class WelcomeLifecycle : ModSystem
{
    public override void OnWorldUnload() => WelcomePlayer.ClearPending();
    public override void Unload() => WelcomePlayer.ClearPending();
}
