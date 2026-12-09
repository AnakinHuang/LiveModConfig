using LiveModConfig.Common.UI;
using System;
using System.ComponentModel;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;
using LiveModConfig.Common.Editing;

namespace LiveModConfig.Common;

// Native client preferences; no extra packets or per-world configuration.
[BackgroundColor(35, 59, 89, 216)]
public sealed class LiveModConfigClientConfig : ModConfig
{
    public override ConfigScope Mode => ConfigScope.ClientSide;

    [Header("General")]
    [DefaultValue(true)]
    [BackgroundColor(54, 84, 119, 224)]
    public bool ShowWelcomeMessage = true;

    [DefaultValue(false)]
    [BackgroundColor(116, 46, 53)]
    public bool ShowOwnSettings;

    [Header("Launcher")]
    [DefaultValue(true)]
    [BackgroundColor(54, 84, 119, 224)]
    public bool ShowLauncher;

    [DefaultValue(true)]
    [BackgroundColor(54, 84, 119, 224)]
    public bool LauncherInventoryOnly;

    [DefaultValue(true)]
    [BackgroundColor(54, 84, 119, 224)]
    public bool AnchorLauncherToInventory;

    [DefaultValue(-1)]
    [Range(-1, 100)]
    [Increment(1)]
    [BackgroundColor(54, 84, 119, 224)]
    [SliderColor(131, 185, 245)]
    [CustomModConfigItem(typeof(IntegerPrecisionElement))]
    public int LauncherX;

    [DefaultValue(-1)]
    [Range(-1, 100)]
    [Increment(1)]
    [BackgroundColor(54, 84, 119, 224)]
    [SliderColor(131, 185, 245)]
    [CustomModConfigItem(typeof(IntegerPrecisionElement))]
    public int LauncherY;

    [DefaultValue(false)]
    [BackgroundColor(54, 84, 119, 224)]
    public bool UseLegacyLauncherIcon;

    [Header("Input")]
    [DefaultValue(false)]
    [BackgroundColor(54, 84, 119, 224)]
    public bool EscapeClosesWindow;

    [Header("StatusDisplay")]
    [DefaultValue(true)]
    [BackgroundColor(54, 84, 119, 224)]
    public bool ShowStatusBuff;

    [DefaultValue(true)]
    [BackgroundColor(54, 84, 119, 224)]
    public bool ShowSourceMod = true;

    [DefaultValue(true)]
    [BackgroundColor(116, 46, 53)]
    public bool SafeMode;

    [Header("Diagnostics")]
    [DefaultValue(false)]
    [BackgroundColor(54, 84, 119, 224)]
    public bool DebugMode;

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
