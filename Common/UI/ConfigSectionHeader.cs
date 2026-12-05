using System;
using System.Text.RegularExpressions;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.UI;

namespace LiveModConfig.Common.UI;

// One compact native item icon plus width-fitted text. Only a leading
// vanilla numeric item tag is interpreted; no third-party tag callbacks.
internal sealed class ConfigSectionHeader : UIElement
{
    private static readonly Regex ItemTag = new(@"^\[i:(\d+)\]\s*", RegexOptions.Compiled | RegexOptions.IgnoreCase);
    private readonly string caption;
    private readonly string fullCaption;
    private readonly int icon;
    private float lastWidth = -1f;
    private string fitted = "";

    internal ConfigSectionHeader(string title)
    {
        Width.Set(0, 1);
        Height.Set(27, 0);
        var match = ItemTag.Match(title);
        if (match.Success && int.TryParse(match.Groups[1].Value, out int id) && id > 0 && id < ItemID.Count)
        {
            icon = id;
            try { Main.instance.LoadItem(icon); }
            catch (Exception) { icon = 0; }
            title = title[match.Length..];
        }
        caption = RichConfigText.Normalize(title);
        fullCaption = ConfigLocalization.PlainDisplay(title);
    }

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        var area = GetDimensions();
        float width = Math.Max(0, area.Width - 8);
        bool showIcon = icon > 0 && width >= 44 && TextureAssets.Item[icon]?.State == AssetState.Loaded;
        float textWidth = Math.Max(0, width - (showIcon ? 26 : 0));
        if (textWidth != lastWidth)
        {
            fitted = RichConfigText.Fit(caption, textWidth, 0.85f);
            lastWidth = textWidth;
        }
        float x = area.X + 4;
        if (showIcon)
        {
            Texture2D texture = TextureAssets.Item[icon].Value;
            float scale = Math.Min(20f / texture.Width, 20f / texture.Height);
            spriteBatch.Draw(texture, new Vector2(x + 10, area.Y + 12), null,
                Color.White, 0f, new Vector2(texture.Width / 2f, texture.Height / 2f), scale, SpriteEffects.None, 0f);
            x += 26;
        }
        if (fitted.Length > 0)
            Utils.DrawBorderString(spriteBatch, fitted, new Vector2(x, area.Y + 3), new Color(225, 201, 145), 0.85f);
        if (IsMouseHovering && fullCaption.Length > 0)
            TooltipText.Show(fullCaption);
    }
}
