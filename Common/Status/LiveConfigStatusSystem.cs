using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using LiveModConfig.Common.Diagnostics;

namespace LiveModConfig.Common.Status;

// The native slot and native RightClick remain authoritative. SBM only
// registers a presentation/interaction mode; LMC publishes no status rows.
internal sealed class LiveConfigStatusSystem : ModSystem
{
    private Mod sbm;
    private int buffType;
    private bool registered, attempted, wasEnabled, evidenceSeen;
    private ulong lastAdd, lastEvidence;

    public override void PostSetupContent()
    {
        if (Main.dedServ) return;
        buffType = ModContent.BuffType<LiveConfigStatusBuff>();
        if (!ModLoader.TryGetMod("SummonBuffManager", out sbm)) return;
        try
        {
            if (sbm.Call("GetStatusBuffNativeActionApiVersion") is not int version || version != 1)
                return;
            registered = sbm.Call("RegisterStatusBuffNativeActionV1", Mod, buffType, true, 0) is true;
            if (registered)
                Mod.Logger.Info("[LMC][STATUS] SBM native action V1 registered pin=True index=0");
            else Mod.Logger.Warn("[LMC][STATUS] SBM rejected native action registration; native fallback retained");
        }
        catch (Exception ex)
        {
            Mod.Logger.Warn("[LMC][STATUS] SBM registration unavailable: " + ex.GetType().Name);
        }
    }

    public override void PostUpdateEverything()
    {
        if (Main.dedServ || Main.netMode == NetmodeID.Server || Main.gameMenu ||
            Main.myPlayer < 0 || Main.myPlayer >= Main.maxPlayers || buffType <= 0) return;
        Player p = Main.LocalPlayer;
        if (p == null || !p.active || p.whoAmI != Main.myPlayer) return;
        int length = Player.MaxBuffs;
        if (length <= 0 || p.buffType.Length != length || p.buffTime.Length != length) return;
        int own = -1, free = 0;
        for (int i = 0; i < length; i++)
        {
            int type = p.buffType[i];
            if (type == 0) free++;
            else if (type == buffType && own < 0) own = i;
        }
        var settings = LiveModConfigClientConfig.Settings;
        bool enabled = settings.ShowStatusBuff;
        ulong now = Main.GameUpdateCount;
        if (enabled != wasEnabled) { attempted = false; wasEnabled = enabled; }
        var action = LmcPolicy.DecideStatus(enabled, !p.dead, own, free,
            own >= 0 ? p.buffTime[own] : 0, LmcPolicy.Due(attempted, lastAdd, now, LmcPolicy.RetryTicks));
        switch (action)
        {
            case StatusAction.Remove:
                p.DelBuff(own);
                own = -1;
                attempted = true;
                lastAdd = now;
                break;
            case StatusAction.Add:
                p.AddBuff(buffType, LmcPolicy.Duration, quiet: true);
                attempted = true;
                lastAdd = now;
                own = p.FindBuffIndex(buffType);
                break;
            case StatusAction.Refresh:
                p.AddBuff(buffType, LmcPolicy.Duration, quiet: true);
                break;
        }
        if (!settings.DebugMode) { evidenceSeen = false; return; }
        if (!LmcPolicy.Due(evidenceSeen, lastEvidence, now, 120UL)) return;
        evidenceSeen = true;
        lastEvidence = now;
        int remaining = own >= 0 && own < length && p.buffType[own] == buffType ? p.buffTime[own] : 0;
        Mod.Logger.Info($"[LMC][STATUS][OBS] tick={now} enabled={enabled} alive={!p.dead} capacity={length} usedBefore={length - free} freeBefore={free} action={action} present={remaining > 0} slot={own} timeAfter={remaining} drawObservation=not-instrumented");
    }

    private void ResetWorld()
    {
        attempted = wasEnabled = evidenceSeen = false;
        lastAdd = lastEvidence = 0;
    }

    public override void OnWorldLoad() => ResetWorld();
    public override void OnWorldUnload() => ResetWorld();

    public override void Unload()
    {
        if (registered && sbm != null)
        {
            try { sbm.Call("UnregisterStatusBuffV1", Mod, buffType); }
            catch (Exception ex) { Mod.Logger.Warn("[LMC][STATUS] SBM unregister unavailable: " + ex.GetType().Name); }
        }
        registered = false;
        sbm = null;
        buffType = 0;
        ResetWorld();
    }
}
