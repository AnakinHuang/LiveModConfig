using Microsoft.Xna.Framework.Input;
using Terraria;
using Terraria.GameInput;
using Terraria.ModLoader;

namespace LiveModConfig.Common.Systems;

internal sealed class DiscoveryProbe : ModSystem
{
    // Preserve the original binding identifier for existing installations.
    internal static ModKeybind ScanKey { get; private set; }

    public override void Load()
    {
        if (!Main.dedServ)
            ScanKey = KeybindLoader.RegisterKeybind(Mod, "ScanConfigs", Keys.OemTilde);
    }

    public override void Unload() => ScanKey = null;
}

internal sealed class DiscoveryProbePlayer : ModPlayer
{
    public override void ProcessTriggers(TriggersSet triggersSet)
    {
        if (Player.whoAmI != Main.myPlayer || !LiveConfigUISystem.CanToggle() ||
            DiscoveryProbe.ScanKey?.JustPressed != true)
            return;

        ModContent.GetInstance<LiveConfigUISystem>().Toggle();
    }
}
