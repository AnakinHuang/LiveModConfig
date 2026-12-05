using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent;
using Terraria.ModLoader.UI;

namespace LiveModConfig.Common.UI;

// Font-independent, centered +/- marks. Same pixel drawing principle as ResizeGrip.
internal sealed class StepButton : UIAutoScaleTextTextPanel<string>
{
    private readonly bool plus;
    internal StepButton(bool plus) : base("", 1f) => this.plus = plus;

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        BackgroundColor = IsMouseHovering ? new Color(65, 97, 143) : new Color(48, 67, 103);
        base.DrawSelf(spriteBatch);
        Rectangle r = GetDimensions().ToRectangle();
        int length = Math.Min(12, Math.Min(r.Width, r.Height) - 6);
        if (length < 4)
            return;
        const int thickness = 3;
        var pixel = TextureAssets.MagicPixel.Value;
        Color color = IsMouseHovering ? new Color(255, 222, 151) : Color.White;
        spriteBatch.Draw(pixel, new Rectangle(r.Center.X - length / 2, r.Center.Y - thickness / 2, length, thickness), color);
        if (plus)
            spriteBatch.Draw(pixel, new Rectangle(r.Center.X - thickness / 2, r.Center.Y - length / 2, thickness, length), color);
    }
}
