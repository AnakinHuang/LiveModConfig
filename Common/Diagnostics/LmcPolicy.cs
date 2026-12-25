using System.Collections.Generic;
using System.Linq;

namespace LiveModConfig.Common.Diagnostics;

internal enum StatusAction { None, Add, Refresh, Remove }

internal static class LmcPolicy
{
    internal const int Duration = 180, RefreshThreshold = 60;
    internal const ulong RetryTicks = 30;

    internal static bool IncludeOwner(bool own, bool showOwn) => !own || showOwn;

    // Legacy pure fixture overload; actual sidebar uses stable Mod identity.
    internal static int OwnerOrder(bool own) => own ? 0 : 1;
    internal static int OwnerOrder(string owner) => owner switch
    {
        "LiveModConfig" => 0,
        "SummonBuffManager" => 1,
        "MovementSpeedLimiter" => 2,
        "ProjectileEffectOpacity" => 3,
        "EquipmentVanitySwitch" => 4,
        "ProjectZenith" => 5,
        _ => 6
    };

    // Search synonyms influence presentation only, never access to a page.
    internal static string Aliases(string owner) => owner switch
    {
        "LiveModConfig" => "LMC",
        "MovementSpeedLimiter" => "MSL",
        "ProjectileEffectOpacity" => "OTC",
        "SummonBuffManager" => "SBM",
        "ProjectZenith" => "PZ 天顶计划",
        "EquipmentVanitySwitch" => "EVS",
        "ThoriumMod" => "Thorium 瑟银",
        "Fargowiltas" => "Fargo 法狗 突变",
        "FargowiltasSouls" => "Fargo 法狗 魂灵",
        "FargowiltasCrossmod" => "Fargo 法狗 灾厄 DLC",
        "FargoSeeds" => "Fargo 法狗 种子",
        "CalamityMod" => "Calamity 灾厄",
        "BossFocus" => "HPE 隐藏弹幕",
        "ConciseModList" => "简洁模组列表",
        "ModFolder" => "模组文件夹",
        "StarsAbove" => "The Stars Above",
        "ImproveGame" => "QoT 更好的体验",
        _ => ""
    };

    internal static List<T> PinnedFirst<T>(IEnumerable<T> ordered, System.Func<T, string> owner,
        HashSet<string> favorites) => favorites.Count == 0 ? ordered.ToList() :
        ordered.OrderByDescending(page => favorites.Contains(owner(page))).ToList();

    internal static int SeriesPermissionBit(string owner, string name) => (owner, name) switch
    {
        ("SummonBuffManager", "MinionAuthorityConfig") => 1,
        ("MovementSpeedLimiter", "MovementSpeedServerConfig") => 2,
        ("EquipmentVanitySwitch", "EVSServerConfig") => 4,
        ("SummonBuffManager", "BuffCapacityConfig") => 8,
        _ => 0
    };

    internal static bool CanInteract(bool drawable, bool focused, bool nativeText,
        bool foreignTextOwner, bool writingText, bool ownsInput) =>
        drawable && focused && !nativeText && !foreignTextOwner && (!writingText || ownsInput);

    internal static bool CanEditOwnMember(bool showOwn, bool safetyMember, bool canChangeSafety,
        bool visibilityMember = false) =>
        showOwn && !visibilityMember && (!safetyMember || canChangeSafety);

    internal static bool SameDiscoveryContext(bool oldRelaxed, bool oldHost, bool oldOwn,
        bool relaxed, bool host, bool own) => oldRelaxed == relaxed && oldHost == host && oldOwn == own;

    internal static bool KeepPage<T>(bool hasEditable, IEnumerable<T> panels, HashSet<T> reachable)
    {
        if (hasEditable) return true;
        foreach (T panel in panels)
            if (!reachable.Contains(panel)) return true;
        return false;
    }

    internal static bool Due(bool attempted, ulong last, ulong now, ulong interval) =>
        !attempted || now < last || now - last >= interval;

    internal static StatusAction DecideStatus(bool enabled, bool alive, int own, int free, int time, bool due)
    {
        if (own >= 0)
        {
            if (!enabled || !alive) return StatusAction.Remove;
            return time <= RefreshThreshold ? StatusAction.Refresh : StatusAction.None;
        }
        return enabled && alive && free > 0 && due ? StatusAction.Add : StatusAction.None;
    }

    internal static string HudState(bool available, bool enabled, bool requested, bool context,
        bool committed, ulong lastTick, ulong now)
    {
        if (!available) return "Unavailable";
        if (!enabled) return "Disabled";
        if (!requested) return "Hidden";
        return context && committed && now >= lastTick && now - lastTick <= 2UL
            ? "Visible" : "Suspended";
    }
}
