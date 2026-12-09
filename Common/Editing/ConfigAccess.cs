using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;
using LiveModConfig.Common.Diagnostics;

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
        if (config is LiveModConfigClientConfig && !LmcPolicy.IncludeOwner(true, LiveModConfigClientConfig.Settings.ShowOwnSettings))
            return false;
        if (config.Mode == ConfigScope.ClientSide || Main.netMode == NetmodeID.SinglePlayer)
            return true;
        return CanChangeSafetyFilter() || SeriesGuestAllowed(config);
    }

    // Explicitly reviewed series capability only. No field-name reflection,
    // arbitrary third-party callbacks or alteration of native server validation.
    private static bool IsSeriesConfig(string owner, string name) =>
        LmcPolicy.SeriesPermissionBit(owner, name) != 0;

    private static bool ReadGuestPermission(Mod mod, string configName)
    {
        if (mod == null || !IsSeriesConfig(mod.Name, configName))
            return false;
        try
        {
            return mod.Call("GetServerConfigGuestEditV1", configName) is true;
        }
        catch
        {
            return false;
        }
    }

    private static bool SeriesGuestAllowed(ModConfig config)
    {
        if (!IsRemoteServerConfig(config)) return false;
        int bit = LmcPolicy.SeriesPermissionBit(config.Mod.Name, config.Name);
        return bit != 0 && (SeriesPermissionMask() & bit) != 0;
    }

    internal static bool CanEditMember(ModConfig config, string memberName) =>
        !IsRemoteServerConfig(config) || CanChangeSafetyFilter() ||
        (SeriesGuestAllowed(config) && memberName != "RestrictServerConfigChanges");

    // Only known owners, no registry discovery; cached within the current game
    // tick for UI and last-discovery context checks. Actual edits query anew.
    private static ulong permissionTick = ulong.MaxValue;
    private static int permissionMask;

    internal static int SeriesPermissionMask()
    {
        if (Main.gameMenu || Main.dedServ || Main.netMode != NetmodeID.MultiplayerClient ||
            CanChangeSafetyFilter())
        {
            permissionTick = ulong.MaxValue;
            permissionMask = 0;
            return 0;
        }
        ulong now = Main.GameUpdateCount;
        if (permissionTick == now)
            return permissionMask;
        permissionTick = now;
        permissionMask = 0;
        if (ModLoader.TryGetMod("SummonBuffManager", out Mod sbm))
        {
            if (ReadGuestPermission(sbm, "MinionAuthorityConfig")) permissionMask |= 1;
            if (ReadGuestPermission(sbm, "BuffCapacityConfig")) permissionMask |= 8;
        }
        if (ModLoader.TryGetMod("MovementSpeedLimiter", out Mod msl) &&
            ReadGuestPermission(msl, "MovementSpeedServerConfig"))
            permissionMask |= 2;
        if (ModLoader.TryGetMod("EquipmentVanitySwitch", out Mod evs) &&
            ReadGuestPermission(evs, "EVSServerConfig"))
            permissionMask |= 4;
        return permissionMask;
    }

    internal static void ClearSeriesPermissionCache()
    {
        permissionTick = ulong.MaxValue;
        permissionMask = 0;
    }

    // Same local host policy as the existing server editor. The preference
    // is client-side only; this does not grant server configuration authority.
    internal static bool CanChangeSafetyFilter() =>
        !Main.gameMenu && !Main.dedServ &&
        (Main.netMode == NetmodeID.SinglePlayer ||
         (Main.netMode == NetmodeID.MultiplayerClient &&
          Main.myPlayer >= 0 && Main.myPlayer < Main.maxPlayers &&
          Main.myPlayer < Main.countsAsHostForGameplay.Length &&
          Main.countsAsHostForGameplay[Main.myPlayer]));
}
