using System;
using System.ComponentModel;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;
using LiveModConfig.Common.Editing;

namespace LiveModConfig.Common;

// Native client preferences; no extra packets or per-world configuration.
public sealed class LiveModConfigClientConfig : ModConfig
{
    public override ConfigScope Mode => ConfigScope.ClientSide;

    [Header("General")]
    [DefaultValue(false)]
    public bool DebugMode;

    [Header("Launcher")]
    [DefaultValue(true)]
    public bool ShowLauncher;

    [DefaultValue(true)]
    public bool LauncherInventoryOnly;

    [DefaultValue(true)]
    public bool AnchorLauncherToInventory;

    [DefaultValue(2)]
    [Range(0, 100)]
    [Increment(1)]
    public int LauncherX;

    [DefaultValue(70)]
    [Range(0, 100)]
    [Increment(1)]
    public int LauncherY;

    [Header("Input")]
    [DefaultValue(false)]
    public bool EscapeClosesWindow;

    [Header("Safety")]
    [DefaultValue(true)]
    [BackgroundColor(116, 46, 53)]
    public bool SafeMode;

    internal static LiveModConfigClientConfig Settings => ModContent.GetInstance<LiveModConfigClientConfig>();
    internal static bool Relaxed => !Settings.SafeMode && ConfigAccess.CanChangeSafetyFilter();

    internal static void SaveLauncherPosition(int horizontal, int vertical)
    {
        try
        {
            var active = Settings;
            var pending = ConfigManager.GeneratePopulatedClone(active) as LiveModConfigClientConfig;
            if (pending == null || ReferenceEquals(pending, active))
                return;

            pending.AnchorLauncherToInventory = false;
            pending.LauncherX = Math.Clamp(horizontal, 0, 100);
            pending.LauncherY = Math.Clamp(vertical, 0, 100);
            active.SaveChanges(pending, silent: true, broadcast: false);
        }
        catch (Exception ex)
        {
            ModContent.GetInstance<LiveModConfigMod>().Logger.Warn($"Launcher position save failed: {ex.GetType().Name}");
        }
    }

    // Use the same native save path as the overlay. The native ModConfig
    // and the toolbar always read the same active value.
    internal static bool ToggleSafety()
    {
        if (!ConfigAccess.CanChangeSafetyFilter())
            return false;

        var active = Settings;
        var pending = ConfigManager.GeneratePopulatedClone(active) as LiveModConfigClientConfig;
        if (pending == null || ReferenceEquals(pending, active))
            return false;

        pending.SafeMode = !active.SafeMode;
        return active.SaveChanges(pending, silent: true, broadcast: false) == ConfigSaveResult.Success;
    }
}
