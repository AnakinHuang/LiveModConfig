using Terraria;
using Terraria.ID;
using Terraria.ModLoader.Config;

namespace LiveModConfig.Common.Editing;

// UI visibility policy only. The server retains all authorization decisions.
internal static class ConfigAccess
{
    internal static bool IsRemoteServerConfig(ModConfig config) =>
        config.Mode == ConfigScope.ServerSide && Main.netMode == NetmodeID.MultiplayerClient;

    internal static bool CanEdit(ModConfig config)
    {
        if (Main.gameMenu || Main.dedServ)
            return false;
        if (config.Mode == ConfigScope.ClientSide || Main.netMode == NetmodeID.SinglePlayer)
            return true;
        return Main.netMode == NetmodeID.MultiplayerClient &&
            Main.myPlayer >= 0 && Main.myPlayer < Main.maxPlayers &&
            Main.myPlayer < Main.countsAsHostForGameplay.Length &&
            Main.countsAsHostForGameplay[Main.myPlayer];
    }
}
