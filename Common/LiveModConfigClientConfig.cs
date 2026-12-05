using System.ComponentModel;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;
using LiveModConfig.Common.Editing;

namespace LiveModConfig.Common;

// Native client preferences; no extra packets or per-world configuration.
public sealed class LiveModConfigClientConfig : ModConfig
{
    public override ConfigScope Mode => ConfigScope.ClientSide;

    [DefaultValue(false)]
    public bool DebugMode;

    [DefaultValue(true)]
    public bool ShowLauncher;

    [DefaultValue(false)]
    public bool LauncherInventoryOnly;

    [DefaultValue(2)]
    [Range(0, 100)]
    [Increment(1)]
    public int LauncherX;

    [DefaultValue(70)]
    [Range(0, 100)]
    [Increment(1)]
    public int LauncherY;

    [DefaultValue(true)]
    public bool EscapeClosesWindow;

    [DefaultValue(true)]
    public bool SafeMode;

    internal static LiveModConfigClientConfig Settings => ModContent.GetInstance<LiveModConfigClientConfig>();
    internal static bool Relaxed => !Settings.SafeMode && ConfigAccess.CanChangeSafetyFilter();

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
