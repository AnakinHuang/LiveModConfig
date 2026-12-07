using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.UI;

namespace LiveModConfig.Common.UI;

// Same read-only section band as MSL/SBM. The editable header remains separate.
internal sealed class ReadOnlySection : UIElement
{
    private readonly string caption;
    private readonly UIText heading;
    private float lastWidth = -1;

    internal ReadOnlySection(string text)
    {
        caption = SafeCaption(text);
        Width.Set(0, 1);
        Height.Set(34, 0);
        heading = new UIText("", 1f) { TextColor = new Color(227, 201, 137), IgnoresMouseInteraction = true };
        heading.Left.Set(8, 0);
        heading.Top.Set(4, 0);
        heading.Width.Set(-16, 1);
        heading.Height.Set(28, 0);
        Append(heading);
    }

    internal static string SafeCaption(string text) =>
        ConfigLocalization.PlainDisplay(text).Replace('[', '［').Replace(']', '］');

    internal static string Fit(string text, float width) =>
        RichConfigText.Fit(SafeCaption(text), width, 1f);

    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        float width = GetInnerDimensions().Width - 16;
        if (width != lastWidth)
        {
            lastWidth = width;
            heading.SetText(Fit(caption, width));
        }
    }

    protected override void DrawSelf(SpriteBatch batch)
    {
        var bounds = GetDimensions().ToRectangle();
        if (bounds.Width < 8 || bounds.Height < 4) return;
        var pixel = TextureAssets.MagicPixel.Value;
        batch.Draw(pixel, bounds, new Color(23, 34, 56) * .85f);
        batch.Draw(pixel, new Rectangle(bounds.X, bounds.Y, 2, bounds.Height), new Color(227, 201, 137));
        batch.Draw(pixel, new Rectangle(bounds.X, bounds.Bottom - 1, bounds.Width, 1), new Color(227, 201, 137) * .8f);
        if (IsMouseHovering && caption.Length > 0)
            TooltipText.Show(caption);
    }
}
