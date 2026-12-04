using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.ModLoader.UI;

namespace LiveModConfig.Common.UI;

// Bounded, font-independent bottom-right resize grip.
internal sealed class ResizeGrip : UIPanel
{
    private readonly Func<bool> locked;
    private readonly Func<bool> resizing;

    internal ResizeGrip(Func<bool> locked, Func<bool> resizing)
    {
        this.locked = locked;
        this.resizing = resizing;
        SetPadding(0);
    }

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        bool disabled = locked();
        bool highlight = !disabled && (IsMouseHovering || resizing());
        BackgroundColor = highlight ? new Color(63, 87, 121) : new Color(27, 40, 64, 230);
        BorderColor = highlight ? new Color(235, 202, 126) : new Color(103, 124, 155);
        base.DrawSelf(spriteBatch);

        Rectangle r = GetDimensions().ToRectangle();
        if (r.Width < 22 || r.Height < 22)
            return;
        var pixel = TextureAssets.MagicPixel.Value;
        Color color = disabled ? new Color(112, 124, 146) :
            highlight ? new Color(255, 222, 151) : new Color(210, 222, 239);

        // Three parallel diagonal pixel stripes, all inside the grip.
        for (int line = 0; line < 3; line++)
        {
            int length = 11 - line * 3;
            for (int i = 0; i < length; i++)
                spriteBatch.Draw(pixel, new Rectangle(
                    r.Right - 5 - length + i, r.Bottom - 5 - i, 2, 2), color);
        }

        if (IsMouseHovering)
            UICommon.TooltipMouseText(LiveConfigUIState.L(disabled ? "ResizeLocked" : "ResizeHint"));
    }
}
