using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Terraria.GameInput;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;
using LiveModConfig.Common.Discovery;
using LiveModConfig.Common.UI;

namespace LiveModConfig.Common.Systems;

internal sealed class LiveConfigUISystem : ModSystem
{
    private UserInterface ui;
    private GameTime lastUpdate = new GameTime();
    private bool escapeWasDown;
    private bool consumeEscape;

    public override void Load()
    {
        if (!Main.dedServ)
            ui = new UserInterface();
    }

    internal void Toggle()
    {
        if (ui == null || Main.gameMenu)
            return;
        if (ui.CurrentState != null)
        {
            Close();
            return;
        }

        if (!ConfigDiscovery.TryCollect(Mod, out List<ConfigDescriptor> configs))
        {
            Main.NewText(Language.GetTextValue("Mods.LiveModConfig.Diagnostics.Unavailable"));
            return;
        }

        ui.SetState(new LiveConfigUIState(Mod, configs, Close));
    }

    private void Close()
    {
        if (ui?.CurrentState is LiveConfigUIState state)
            state.Persist();
        ui?.SetState(null);
    }

    public override void OnWorldUnload() => Close();

    public override void Unload()
    {
        Close();
        ui = null;
    }

    public override void PostUpdateInput()
    {
        // Called immediately after PlayerInput.UpdateInput. Consume only
        // Escape handled by our open overlay, not unrelated keyboard keys.
        bool down = Main.hasFocus && Keyboard.GetState().IsKeyDown(Keys.Escape);
        if (!down)
            consumeEscape = false;
        if (down && !escapeWasDown && ui?.CurrentState is LiveConfigUIState state &&
            !Main.gameMenu && !Main.drawingPlayerChat && !Main.editSign &&
            !Main.editChest && !Main.inFancyUI && !Main.mapFullscreen)
        {
            consumeEscape = true;
            state.HandleEscape();
        }
        escapeWasDown = down;
        if (consumeEscape)
        {
            PlayerInput.Triggers.Current.Inventory = false;
            PlayerInput.Triggers.JustPressed.Inventory = false;
        }
    }

    public override void UpdateUI(GameTime gameTime)
    {
        lastUpdate = gameTime;
        if (ui?.CurrentState == null)
            return;

        if (Main.gameMenu || Main.inFancyUI || Main.mapFullscreen)
        {
            Close();
            return;
        }

        ui.Update(gameTime);
    }

    public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
    {
        if (ui?.CurrentState == null)
            return;
        int index = layers.FindIndex(layer => layer.Name == "Vanilla: Mouse Text");
        if (index < 0)
            return;

        layers.Insert(index, new LegacyGameInterfaceLayer("LiveModConfig: Floating editor",
            () =>
            {
                if (ui?.CurrentState != null)
                    ui.Draw(Main.spriteBatch, lastUpdate);
                return true;
            }, InterfaceScaleType.UI));
    }
}
