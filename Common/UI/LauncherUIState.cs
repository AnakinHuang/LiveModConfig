using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using ReLogic.Content;
using Terraria.ModLoader;
using LiveModConfig.Common.Status;
using LiveModConfig.Common.Diagnostics;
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
    private UIImage icon;
    private bool? legacyAppearance;
    internal bool PointerOwned => dragging || button?.ContainsPoint(pointer()) == true;
    private const int ButtonSize = 36;
    private float lastX = -1, lastY = -1;
    private bool dragging;
    private Vector2 dragOffset;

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
        button.Width.Set(ButtonSize, 0);
        button.Height.Set(ButtonSize, 0);
        // The Buff texture is a byte-identical copy of the root small icon.
        // Native UIImage owns the normal UI transform, no sampler change.
        icon = new UIImage(ModContent.Request<Texture2D>(
            ModContent.GetInstance<LiveConfigStatusBuff>().Texture, AssetRequestMode.ImmediateLoad))
        {
            IgnoresMouseInteraction = true,
            AllowResizingDimensions = false
        };
        button.Append(icon);
        ApplyAppearance(LiveModConfigClientConfig.Settings.UseLegacyLauncherIcon);
        button.OnLeftClick += (_, _) => { if (!dragging) toggle(); };
        button.OnRightMouseDown += (evt, _) =>
        {
            if (!Main.hasFocus)
                return;
            var bounds = button.GetDimensions();
            dragOffset = evt.MousePosition - new Vector2(bounds.X, bounds.Y);
            dragging = true;
        };
        Append(button);
    }

    private void ApplyAppearance(bool legacy)
    {
        if (legacyAppearance == legacy) return;
        legacyAppearance = legacy;
        if (legacy)
        {
            Main.instance.LoadItem(ItemID.BluePhaseblade);
            icon.SetImage(TextureAssets.Item[ItemID.BluePhaseblade]);
            icon.ScaleToFit = true;
            icon.HAlign = icon.VAlign = 0f;
            icon.Width.Set(0, 1);
            icon.Height.Set(0, 1);
        }
        else
        {
            icon.SetImage(ModContent.Request<Texture2D>(
                ModContent.GetInstance<LiveConfigStatusBuff>().Texture, AssetRequestMode.ImmediateLoad));
            icon.ScaleToFit = false;
            icon.HAlign = icon.VAlign = .5f;
            icon.Width.Set(30, 0);
            icon.Height.Set(30, 0);
        }
        button.Recalculate();
    }

    public override void Update(GameTime gameTime)
    {
        var view = GetDimensions();
        float width = view.Width > 0 ? view.Width : Main.screenWidth / Main.UIScale;
        float height = view.Height > 0 ? view.Height : Main.screenHeight / Main.UIScale;
        var settings = LiveModConfigClientConfig.Settings;
        ApplyAppearance(settings.UseLegacyLauncherIcon);
        float maxX = Math.Max(0, width - ButtonSize);
        float maxY = Math.Max(0, height - ButtonSize);
        Vector2 anchor = InventoryAnchor(settings.AnchorLauncherToInventory);
        float x = settings.AnchorLauncherToInventory || settings.LauncherX < 0
            ? Math.Clamp(anchor.X, 0, maxX)
            : maxX * (Math.Clamp(settings.LauncherX, 0, 100) / 100f);
        float y = settings.AnchorLauncherToInventory || settings.LauncherY < 0
            ? Math.Clamp(anchor.Y, 0, maxY)
            : maxY * (Math.Clamp(settings.LauncherY, 0, 100) / 100f);

        if (dragging)
        {
            if (!Main.hasFocus)
                dragging = false;
            else
            {
                Vector2 target = pointer() - dragOffset;
                x = Math.Clamp(target.X, 0, maxX);
                y = Math.Clamp(target.Y, 0, maxY);
                if (Mouse.GetState().RightButton != ButtonState.Pressed)
                {
                    dragging = false;
                    int horizontal = maxX > 0 ? (int)Math.Round(x / maxX * 100) : 0;
                    int vertical = maxY > 0 ? (int)Math.Round(y / maxY * 100) : 0;
                    LiveModConfigClientConfig.SaveLauncherPosition(horizontal, vertical);
                }
            }
        }
        if (x != lastX || y != lastY)
        {
            lastX = x;
            lastY = y;
            button.Left.Set(x, 0);
            button.Top.Set(y, 0);
            button.Recalculate();
        }

        bool hover = button.ContainsPoint(pointer());
        if (hover || dragging)
        {
            Main.LocalPlayer.mouseInterface = true;
            PlayerInput.LockVanillaMouseScroll("LiveModConfig/Launcher");
        }
        button.BorderColor = hover || dragging ? new Color(235, 202, 126) : new Color(190, 155, 75);
        button.BackgroundColor = hover || dragging ? new Color(65, 97, 143) : new Color(23, 34, 56, 220);
        base.Update(gameTime);
    }

    // Terraria 1.4.4 Main.DrawTrashItemSlot uses this inventory-space
    // origin and the tML trashSlotOffset branch. Follow the same layout
    // without touching vanilla input, private methods or global UI state.
    // Unbound automatic coordinates use the ordinary trash origin, not transient offsets.
    private static Vector2 InventoryAnchor(bool followInventory)
    {
        float x = 448f;
        float y = 258f;
        float scale = 0.85f;
        if (followInventory && (Main.LocalPlayer.chest != -1 || Main.npcShop > 0) && !Main.recBigList)
        {
            x += 5f;
            y += 168f;
            scale = 0.755f;
        }
        else if (followInventory && (Main.LocalPlayer.chest == -1 || Main.npcShop == -1))
        {
            var offset = Main.trashSlotOffset;
            if (offset.X != 0 || offset.Y != 0)
            {
                x += offset.X;
                y += offset.Y;
                scale = 0.755f;
            }
        }

        var slot = TextureAssets.InventoryBack.Value;
        return new Vector2(x + (slot.Width * scale - ButtonSize) / 2f,
            y + slot.Height * scale + 6f);
    }

    public override void OnDeactivate()
    {
        dragging = false;
        base.OnDeactivate();
    }

    private static string NeutralHint(string hint) =>
        string.Join("\n", System.Array.ConvertAll(hint.Replace("\r", "").Split('\n'),
            line => "[c/AAAAAA:" + line.Replace('[', '［').Replace(']', '］') + "]"));

    public override void Draw(SpriteBatch spriteBatch)
    {
        base.Draw(spriteBatch);
        if (!dragging && button?.IsMouseHovering == true)
            TooltipText.Show(Lang.GetBuffName(ModContent.BuffType<LiveConfigStatusBuff>()) + "\n" +
                LmcStatistics.StatusSummary() + "\n" + NeutralHint(LiveConfigUIState.L("LauncherHint")));
    }
}
