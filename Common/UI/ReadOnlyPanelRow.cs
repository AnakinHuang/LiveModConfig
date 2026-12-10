using AnakinsQoL.Internal;
using LiveModConfig.Common.Discovery;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent.UI.Elements;
using Terraria.ModLoader.Config;

namespace LiveModConfig.Common.UI;

// LMC owns the entire rendering surface. Providers supply strings only.
internal sealed class ReadOnlyPanelRow : UIPanel
{
    private readonly LiveConfigUIState state;
    private readonly ModConfig source;
    private readonly UIText name;
    private readonly UIText value;
    private string label = "", formatted = "", tooltip = "";
    private float lastWidth = -1;
    private string semanticHex;

    internal ReadOnlyPanelRow(LiveConfigUIState state, ModConfig source)
    {
        this.state = state;
        this.source = source;
        SetPadding(5);
        Width.Set(0, 1);
        // Preserve LMC's existing padded row panel; give native-size text two full bands.
        Height.Set(64, 0);
        name = new UIText("", 1f) { IgnoresMouseInteraction = true };
        value = new UIText("", 1f)
        {
            IgnoresMouseInteraction = true,
            TextColor = SeriesValueColor.ForOwner(source.Mod.Name, new Color(179, 231, 213))
        };
        Append(ReadOnlyStatisticsLayout.Band(name, 0, 27));
        Append(ReadOnlyStatisticsLayout.Band(value, 27, 27));
    }

    internal void SetRow(string[] row)
    {
        Color accent = SeriesValueColor.ForOwner(source.Mod.Name, new Color(179, 231, 213));
        string hex = StatisticsRows.Hex(row, $"{accent.R:X2}{accent.G:X2}{accent.B:X2}");
        if (label == row[2] && formatted == row[3] && tooltip == row[4] && semanticHex == hex)
            return;
        semanticHex = hex;
        value.TextColor = new Color(System.Convert.ToInt32(hex[..2],16), System.Convert.ToInt32(hex[2..4],16), System.Convert.ToInt32(hex[4..],16));
        label = row[2];
        formatted = row[3];
        tooltip = row[4];
        RefreshText();
    }

    private void RefreshText()
    {
        float width = GetInnerDimensions().Width;
        lastWidth = width;
        name.SetText(ReadOnlySection.Fit(label, width));
        value.SetText(ReadOnlySection.Fit(formatted, width));
    }

    public override void Update(GameTime gameTime)
    {
        BackgroundColor = new Color(38, 53, 81) * state.BackgroundOpacity;
        base.Update(gameTime);
        if (GetInnerDimensions().Width != lastWidth)
            RefreshText();
    }

    private string ValueHex() => $"{value.TextColor.R:X2}{value.TextColor.G:X2}{value.TextColor.B:X2}";

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        base.DrawSelf(spriteBatch);
        if (IsMouseHovering && state.FocusedInput == null)
            TooltipText.Show("[c/E3C989:" + ReadOnlySection.SafeCaption(label) + "]" +
                ReadOnlyPayloadPolicy.ValueHoverLine(ReadOnlySection.SafeCaption(formatted), ValueHex()) +
                (tooltip.Length > 0 ? "\n" + tooltip.Replace('[', '［').Replace(']', '］') : ""),
                footer: ConfigLocalization.OwnerFooter(source));
    }
}
