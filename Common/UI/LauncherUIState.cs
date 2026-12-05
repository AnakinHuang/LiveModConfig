using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.UI;

namespace LiveModConfig.Common.UI;

// Native item icon in a small native UI panel. Configurable relative position
// makes no assumption that another mod leaves a particular HUD area free.
internal sealed class LauncherUIState : UIState
{
    private readonly Action toggle;
    private readonly Func<Vector2> pointer;
    private UIPanel button;
    private float lastX = -1, lastY = -1;

    internal LauncherUIState(Action toggle, Func<Vector2> pointer)
    {
        this.toggle = toggle;
        this.pointer = pointer;
    }

    public override void OnInitialize()
    {
        button = new UIPanel
        {
            BorderColor = new Color(190, 155, 75),
            BackgroundColor = new Color(23, 34, 56, 220)
        };
        button.SetPadding(2);
        button.Width.Set(36, 0);
        button.Height.Set(36, 0);
        Main.instance.LoadItem(ItemID.Wrench);
        var icon = new UIImage(TextureAssets.Item[ItemID.Wrench])
        {
            ScaleToFit = true,
            IgnoresMouseInteraction = true
        };
        icon.Width.Set(0, 1);
        icon.Height.Set(0, 1);
        button.Append(icon);
        button.OnLeftClick += (_, _) => toggle();
        Append(button);
    }

    public override void Update(GameTime gameTime)
    {
        var view = GetDimensions();
        float width = view.Width > 0 ? view.Width : Main.screenWidth / Main.UIScale;
        float height = view.Height > 0 ? view.Height : Main.screenHeight / Main.UIScale;
        var settings = LiveModConfigClientConfig.Settings;
        float x = Math.Max(0, width - 36) * (Math.Clamp(settings.LauncherX, 0, 100) / 100f);
        float y = Math.Max(0, height - 36) * (Math.Clamp(settings.LauncherY, 0, 100) / 100f);
        if (x != lastX || y != lastY)
        {
            lastX = x;
            lastY = y;
            button.Left.Set(x, 0);
            button.Top.Set(y, 0);
            button.Recalculate();
        }

        bool hover = button.ContainsPoint(pointer());
        if (hover)
        {
            Main.LocalPlayer.mouseInterface = true;
            PlayerInput.LockVanillaMouseScroll("LiveModConfig/Launcher");
        }
        button.BackgroundColor = hover ? new Color(65, 97, 143) : new Color(23, 34, 56, 220);
        base.Update(gameTime);
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        base.Draw(spriteBatch);
        if (button?.IsMouseHovering == true)
            TooltipText.Show(LiveConfigUIState.L("LauncherHint"));
    }
}
