using Terraria;
using Terraria.ModLoader;
using LiveModConfig.Common.Diagnostics;
using LiveModConfig.Common.Systems;

namespace LiveModConfig.Common.Status;

// Local presentation-only Buff. Inherit native drawing for SBM admission.
public sealed class LiveConfigStatusBuff : ModBuff
{
    // Local presentation capability, not a public Mod.Call API version.
    internal const int SeriesTooltipContract = 1;

    public override void SetStaticDefaults()
    {
        Main.buffNoSave[Type] = true;
        Main.buffNoTimeDisplay[Type] = true;
        Main.debuff[Type] = false;
        Main.vanityPet[Type] = false;
        Main.lightPet[Type] = false;
    }

    public override void ModifyBuffText(ref string buffName, ref string tip, ref int rare)
    {
        if (!LmcStatistics.TryLocalPlayer(out Player player) || player.dead) return;
        tip = LmcStatistics.StatusSummary() + (string.IsNullOrEmpty(tip) ? "" : "\n" + tip);
    }

    public override bool RightClick(int buffIndex)
    {
        if (LmcStatistics.TryLocalPlayer(out Player player) && !player.dead &&
            LiveModConfigClientConfig.Settings.ShowStatusBuff &&
            buffIndex >= 0 && buffIndex < player.buffType.Length && buffIndex < player.buffTime.Length &&
            player.buffType[buffIndex] == Type && player.buffTime[buffIndex] > 0)
            ModContent.GetInstance<LiveConfigUISystem>().RequestStatusToggle();
        return false;
    }
}
