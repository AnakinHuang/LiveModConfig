using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent.UI.Elements;

namespace LiveModConfig.Common.UI;

// LMC owns the entire rendering surface. Providers supply strings only.
internal sealed class ReadOnlyPanelRow : UIPanel
{
    private readonly LiveConfigUIState state;
    private readonly UIText name;
    private readonly UIText value;
    private string label = "", formatted = "", tooltip = "";
    private float lastWidth = -1;

    internal ReadOnlyPanelRow(LiveConfigUIState state)
    {
        this.state = state;
        SetPadding(5);
        Width.Set(0, 1);
        Height.Set(48, 0);
        name = new UIText("", 0.78f) { IgnoresMouseInteraction = true };
        value = new UIText("", 0.78f)
        {
            IgnoresMouseInteraction = true,
            TextColor = new Color(179, 231, 213)
        };
        value.Top.Set(20, 0);
        Append(name);
        Append(value);
    }

    internal void SetRow(string[] row)
    {
        if (label == row[2] && formatted == row[3] && tooltip == row[4])
            return;
        label = row[2];
        formatted = row[3];
        tooltip = row[4];
        RefreshText();
    }

    private void RefreshText()
    {
        float width = GetInnerDimensions().Width;
        lastWidth = width;
        name.SetText(LiveConfigUIState.Fit(ConfigLocalization.PlainDisplay(label), width, 0.78f));
        value.SetText(LiveConfigUIState.Fit(ConfigLocalization.PlainDisplay(formatted), width, 0.78f));
    }

    public override void Update(GameTime gameTime)
    {
        BackgroundColor = new Color(38, 53, 81) * state.BackgroundOpacity;
        base.Update(gameTime);
        if (GetInnerDimensions().Width != lastWidth)
            RefreshText();
    }

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        base.DrawSelf(spriteBatch);
        if (IsMouseHovering && state.FocusedInput == null)
            TooltipText.Show(label + ": " + formatted + (tooltip.Length > 0 ? "\n" + tooltip : ""));
    }
}
