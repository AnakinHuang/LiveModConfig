using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent;
using Terraria.ModLoader.UI;
using Terraria.UI;

namespace LiveModConfig.Common.UI;

// Separate hit target; a favorite action must never toggle the config itself.
internal sealed class FavoriteMark : UIElement
{
    private readonly Func<bool> selected;
    private readonly bool mod;
    private static readonly string[] Pixels =
    {
        "000010000", "000111000", "000111000", "111111111",
        "011111110", "001111100", "001111100", "011000110", "010000010"
    };

    internal FavoriteMark(Func<bool> selected, Action toggle, bool mod = false)
    {
        this.selected = selected;
        this.mod = mod;
        Width.Set(22, 0);
        Height.Set(22, 0);
        OnLeftClick += (_, _) => toggle();
    }

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        Rectangle r = GetDimensions().ToRectangle();
        var pixel = TextureAssets.MagicPixel.Value;
        bool active = selected();
        Color color = active ? new Color(255, 210, 91) :
            IsMouseHovering ? new Color(225, 228, 239) : new Color(113, 132, 163);
        // Draw the complete silhouette outline first, then its fill.
        // A 4x4 rectangle around every 2x2 pixel creates a continuous
        // one-pixel border and stays inside the existing 22x22 hitbox.
        Color outline = new Color(12, 18, 29);
        for (int y = 0; y < Pixels.Length; y++)
            for (int x = 0; x < Pixels[y].Length; x++)
                if (Pixels[y][x] == '1')
                    spriteBatch.Draw(pixel, new Rectangle(r.X + 1 + x * 2, r.Y + 1 + y * 2, 4, 4), outline);
        for (int y = 0; y < Pixels.Length; y++)
            for (int x = 0; x < Pixels[y].Length; x++)
                if (Pixels[y][x] == '1')
                    spriteBatch.Draw(pixel, new Rectangle(r.X + 2 + x * 2, r.Y + 2 + y * 2, 2, 2), color);
        if (IsMouseHovering)
            UICommon.TooltipMouseText(LiveConfigUIState.L(mod
                ? (active ? "UnpinMod" : "PinMod") : (active ? "Unfavorite" : "Favorite")));
    }
}
