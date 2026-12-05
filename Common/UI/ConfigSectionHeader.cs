using System;
using System.Text.RegularExpressions;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.UI;
using Terraria.UI.Chat;

namespace LiveModConfig.Common.UI;

// One compact native item icon plus width-fitted text. Decode a leading
// item or centered-item tag as static vanilla item metadata; do not invoke
// the third-party handler or reproduce its stack/offset/hover behavior.
internal sealed class ConfigSectionHeader : UIElement
{
    private static readonly Regex ItemTag = new(@"^\[(?:i|item|centeritem)(?:/[^:\]\r\n]*)?:(?<item>[^\[\]\r\n]+)\]\s*", RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    private const float HeaderScale = 0.95f;
    private const float HeaderTopInset = 4f;
    private readonly string caption;
    private readonly string fullCaption;
    private readonly int icon;
    private float lastWidth = -1f;
    private string fitted = "";

    internal ConfigSectionHeader(string title)
    {
        Width.Set(0, 1);
        Height.Set(29 + HeaderTopInset, 0);
        var match = ItemTag.Match(title);
        if (match.Success && TryVanillaItem(match.Groups["item"].Value, out int id))
        {
            icon = id;
            try { Main.instance.LoadItem(icon); }
            catch (Exception) { icon = 0; }
            title = title[match.Length..];
        }
        caption = RichConfigText.Normalize(title);
        fullCaption = caption;
    }

    private static bool TryVanillaItem(string value, out int id)
    {
        if (!int.TryParse(value, out id) && !ItemID.Search.TryGetId(value, out id))
            return false;
        return id > 0 && id < ItemID.Count;
    }

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        var area = GetDimensions();
        float width = Math.Max(0, area.Width - 8);
        bool showIcon = icon > 0 && width >= 44 && TextureAssets.Item != null &&
            icon < TextureAssets.Item.Length && TextureAssets.Item[icon]?.State == AssetState.Loaded;
        float textWidth = Math.Max(0, width - (showIcon ? 26 : 0));
        if (textWidth != lastWidth)
        {
            fitted = RichConfigText.Fit(caption, textWidth, HeaderScale);
            lastWidth = textWidth;
        }
        float x = area.X + 4;
        if (showIcon)
        {
            Texture2D texture = TextureAssets.Item[icon].Value;
            float scale = Math.Min(20f / texture.Width, 20f / texture.Height);
            spriteBatch.Draw(texture, new Vector2(x + 10, area.Y + HeaderTopInset + 12), null,
                Color.White, 0f, new Vector2(texture.Width / 2f, texture.Height / 2f), scale, SpriteEffects.None, 0f);
            x += 26;
        }
        if (fitted.Length > 0)
            ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.MouseText.Value, fitted,
                new Vector2(x, area.Y + HeaderTopInset + 3), Color.White, 0f, Vector2.Zero, new Vector2(HeaderScale), textWidth, 2f);
        if (IsMouseHovering && fullCaption.Length > 0)
            TooltipText.Show(fullCaption);
    }
}
