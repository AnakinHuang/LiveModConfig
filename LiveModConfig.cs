using LiveModConfig.Common.UI;
using System;
using LiveModConfig.Common.Discovery;
using LiveModConfig.Common.Diagnostics;
using LiveModConfig.Common.Systems;
using Terraria.ModLoader;

namespace LiveModConfig;

public sealed class LiveModConfigMod : Mod
{
    public override void PostSetupContent()
    {
        if (!ScalarEditorRegistry.Register(this, typeof(IntegerPrecisionElement), typeof(int)))
            Logger.Warn("[LMC] Own integer precision scalar registration rejected");
        LmcStatistics.Initialize();
    }

    public override void Unload()
    {
        ScalarEditorRegistry.Clear();
        ReadOnlyPanelRegistry.Clear();
        LmcStatistics.ClearAll();
    }

    // Versioned, optional interoperability API. Call during PostSetupContent.
    public override object Call(params object[] args)
    {
        if (args is { Length: 1 } && args[0] is "GetStatisticsApiVersionV2" or "GetReadOnlyPanelApiVersionV2")
            return 2;
        if (args is { Length: 1 } && args[0] is "GetStatisticsRowsV2")
            return LmcStatistics.GetRowsV2();
        if (args is { Length: 7 } && args[0] is "RegisterReadOnlyPanelV2" &&
            args[1] is Mod v2Owner && args[2] is string v2Id &&
            args[3] is string v2Title && args[4] is string[] v2Configs &&
            args[5] is string v1Call && args[6] is string v2Call)
            return ReadOnlyPanelRegistry.RegisterV2(v2Owner, v2Id, v2Title, v2Configs, v1Call, v2Call);
        if (args is { Length: 1 } && args[0] is "GetStatisticsApiVersion" or "GetHudApiVersion")
            return 1;
        if (args is { Length: 1 } && args[0] is "GetStatisticsRowsV1")
            return LmcStatistics.GetRows();
        if (args is { Length: 1 } && args[0] is "GetHudSurfaceIdsV1")
            return new[] { "Launcher", "ConfigWindow" };
        if (args is { Length: 2 } && args[0] is "GetHudStateV1" && args[1] is string surface)
            return surface is "Launcher" or "ConfigWindow"
                ? ModContent.GetInstance<LiveConfigUISystem>().PublicState(surface) : null;

        if (args is { Length: 1 } && args[0] is "GetScalarEditorApiVersion")
            return ScalarEditorRegistry.ApiVersion;

        if (args is { Length: 4 } && args[0] is "RegisterScalarEditor" &&
            args[1] is Mod owner && args[2] is Type editor && args[3] is Type value)
            return ScalarEditorRegistry.Register(owner, editor, value);

        if (args is { Length: 5 } && args[0] is "RegisterTextPalette" &&
            args[1] is Mod paletteOwner && args[2] is Type configType &&
            args[3] is string textMember && args[4] is string colorMember)
            return ScalarEditorRegistry.RegisterTextPalette(paletteOwner, configType, textMember, colorMember);

        if (args is { Length: 5 } && args[0] is "RegisterTooltipCatalog" &&
            args[1] is Mod catalogOwner && args[2] is Type catalogConfig &&
            args[3] is string catalogMember && args[4] is string[] catalogItems)
            return ScalarEditorRegistry.RegisterTooltipCatalog(catalogOwner, catalogConfig, catalogMember, catalogItems);

        if (args is { Length: 1 } && args[0] is "GetReadOnlyPanelApiVersion")
            return ReadOnlyPanelRegistry.ApiVersion;

        if (args is { Length: 6 } && args[0] is "RegisterReadOnlyPanel" &&
            args[1] is Mod panelOwner && args[2] is string panelId &&
            args[3] is string titleKey && args[4] is string[] configNames && args[5] is string dataCall)
            return ReadOnlyPanelRegistry.Register(panelOwner, panelId, titleKey, configNames, dataCall);

        return null;
    }
}
