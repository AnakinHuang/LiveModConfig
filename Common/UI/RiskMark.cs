using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent;
using Terraria.UI;

namespace LiveModConfig.Common.UI;

// Passive warning badge; no asset allocation, animation or independent hitbox.
internal sealed class RiskMark : UIElement
{
    private static readonly Color Fill = new(185, 72, 72);
    private static readonly Color Outline = new(12, 18, 29);
    private static readonly Color Symbol = new(255, 235, 235);

    internal RiskMark()
    {
        Width.Set(14, 0);
        Height.Set(14, 0);
    }

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        Rectangle r = GetDimensions().ToRectangle();
        var pixel = TextureAssets.MagicPixel.Value;
        int x = r.X;
        int y = r.Y;

        // Chamfered square: native pixel-style notification badge with a
        // one-pixel dark outline, and a compact centered exclamation mark.
        spriteBatch.Draw(pixel, new Rectangle(x + 2, y, 10, 14), Outline);
        spriteBatch.Draw(pixel, new Rectangle(x, y + 2, 14, 10), Outline);
        spriteBatch.Draw(pixel, new Rectangle(x + 3, y + 1, 8, 12), Fill);
        spriteBatch.Draw(pixel, new Rectangle(x + 1, y + 3, 12, 8), Fill);
        spriteBatch.Draw(pixel, new Rectangle(x + 6, y + 3, 2, 5), Symbol);
        spriteBatch.Draw(pixel, new Rectangle(x + 6, y + 9, 2, 2), Symbol);
    }
}
