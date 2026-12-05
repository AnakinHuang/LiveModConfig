using System;
using System.Collections.Generic;
using LiveModConfig.Common.Discovery;
using LiveModConfig.Common.Editing;
using LiveModConfig.Common.UI;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Terraria;
using Terraria.GameInput;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;

namespace LiveModConfig.Common.Systems;

internal sealed class LiveConfigUISystem : ModSystem
{
    private UserInterface ui;
    private UserInterface launcher;
    private LauncherUIState launcherState;
    private bool interfaceAvailable = true;
    private GameTime lastUpdate = new GameTime();
    private bool escapeWasDown;
    private bool consumeEscape;
    private bool enterWasDown;
    private bool consumeEnter;

    public override void Load()
    {
        if (Main.dedServ)
            return;
        ui = new UserInterface();
        launcher = new UserInterface();
    }

    internal void Toggle()
    {
        if (ui == null || !CanToggle())
            return;
        if (ui.CurrentState != null)
        {
            Close();
            return;
        }

        var layout = WindowLayout.Load(Mod);
        bool relaxed = LiveModConfigClientConfig.Relaxed;
        if (!ConfigDiscovery.TryCollect(Mod, out List<ConfigDescriptor> configs, relaxed))
        {
            DebugLog.Notify(Language.GetTextValue("Mods.LiveModConfig.Diagnostics.Unavailable"));
            return;
        }

        try
        {
            ui.SetState(new LiveConfigUIState(Mod, configs, layout, Close, () => ui.MousePosition));
        }
        catch (Exception ex)
        {
            // Malformed third-party UI metadata must not leave a partial overlay
            // or a text focus owner behind. Fail closed, log once per attempt.
            Mod.Logger.Warn($"Live Mod Config could not open: {ex.GetType().Name}");
            Close();
            DebugLog.Notify(Language.GetTextValue("Mods.LiveModConfig.UI.SaveFailed"));
        }
    }

    internal static bool CanToggle() =>
        Main.hasFocus && !Main.gameMenu && !Main.drawingPlayerChat && !Main.editSign &&
        !Main.editChest && !Main.inFancyUI && !Main.mapFullscreen && !PlayerInput.WritingText &&
        Main.CurrentInputTextTakerOverride == null;

    private bool ShowLauncher() =>
        launcher != null && interfaceAvailable && ui?.CurrentState == null && CanToggle() &&
        LiveModConfigClientConfig.Settings.ShowLauncher &&
        (!LiveModConfigClientConfig.Settings.LauncherInventoryOnly || Main.playerInventory);

    private void Close()
    {
        try
        {
            if (ui?.CurrentState is LiveConfigUIState state)
                state.Persist();
        }
        catch (Exception ex)
        {
            Mod.Logger.Warn($"Live Mod Config could not persist overlay: {ex.GetType().Name}");
        }
        finally
        {
            ui?.SetState(null);
        }
    }

    public override void OnWorldUnload()
    {
        Close();
        ConfigEditor.ClearPending();
        DebugLog.Clear();
        TooltipText.Clear();
        launcher?.SetState(null);
        launcherState = null;
        interfaceAvailable = true;
        consumeEnter = consumeEscape = false;
        escapeWasDown = enterWasDown = false;
    }

    public override void Unload()
    {
        OnWorldUnload();
        ui = launcher = null;
    }

    public override void PostUpdateInput()
    {
        // Called immediately after PlayerInput.UpdateInput. Consume only
        // Escape handled by our open overlay, not unrelated keyboard keys.
        KeyboardState keys = Keyboard.GetState();
        bool down = Main.hasFocus && keys.IsKeyDown(Keys.Escape);
        bool enterDown = Main.hasFocus && keys.IsKeyDown(Keys.Enter);
        bool enterPressed = enterDown && !enterWasDown;
        enterWasDown = enterDown;
        if (!enterDown)
            consumeEnter = false;

        // Claim only our focused editor. Preserve another mod's text owner.
        if (ui?.CurrentState is LiveConfigUIState editor &&
            editor.FocusedInput is NumericInput input)
        {
            bool ownsText = Main.hasFocus && !Main.gameMenu &&
                !Main.drawingPlayerChat && !Main.editSign && !Main.editChest &&
                !Main.inFancyUI && !Main.mapFullscreen &&
                (Main.CurrentInputTextTakerOverride == null ||
                 ReferenceEquals(Main.CurrentInputTextTakerOverride, input));
            if (!ownsText)
            {
                input.Cancel();
                consumeEnter = false;
            }
            else
            {
                if (enterDown)
                    consumeEnter = true;
                if (!down)
                    input.ProcessInput(enterPressed);
            }
        }
        if (consumeEnter)
        {
            // Also suppress chat for the remainder of the physical Enter hold
            // after a successful commit released the input focus.
            Main.chatRelease = false;
            Main.inputTextEnter = false;
        }
        if (!down)
            consumeEscape = false;
        if (down && !escapeWasDown && ui?.CurrentState is LiveConfigUIState state && state.CanHandleEscape &&
            !Main.gameMenu && !Main.drawingPlayerChat && !Main.editSign &&
            !Main.editChest && !Main.inFancyUI && !Main.mapFullscreen &&
            (Main.CurrentInputTextTakerOverride == null ||
             ReferenceEquals(Main.CurrentInputTextTakerOverride, state.FocusedInput)))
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
        if (ui == null)
            return;
        if (!Main.gameMenu)
            ConfigEditor.PollPending(Mod);

        if (ShowLauncher())
        {
            if (launcher.CurrentState == null)
            {
                try
                {
                    launcherState ??= new LauncherUIState(Toggle, () => launcher.MousePosition);
                    launcher.SetState(launcherState);
                }
                catch (Exception ex)
                {
                    Mod.Logger.Warn($"Live Mod Config launcher unavailable: {ex.GetType().Name}");
                    launcher = null; // Keep keyboard access; avoid retrying every frame.
                    launcherState = null;
                }
            }
            launcher?.Update(gameTime);
            // A launcher click can open the overlay during this update.
            // Do not pass the same physical click to the newly opened editor.
            return;
        }
        else if (launcher?.CurrentState != null)
            launcher.SetState(null);

        if (ui.CurrentState == null)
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
        if (ui == null)
            return;
        int index = layers.FindIndex(layer => layer.Name == "Vanilla: Mouse Text");
        interfaceAvailable = index >= 0;
        if (index < 0)
        {
            // Do not leave an invisible interactive overlay if a UI mod
            // removes the vanilla layer used as our draw anchor.
            Close();
            launcher?.SetState(null);
            return;
        }

        if (ui.CurrentState == null && launcher?.CurrentState == null)
            return;

        layers.Insert(index, new LegacyGameInterfaceLayer("LiveModConfig: Floating editor",
            () =>
            {
                if (ui?.CurrentState != null)
                    ui.Draw(Main.spriteBatch, lastUpdate);
                else if (ShowLauncher() && launcher?.CurrentState != null)
                    launcher.Draw(Main.spriteBatch, lastUpdate);
                return true;
            }, InterfaceScaleType.UI));
    }
}
