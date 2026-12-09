using System;
using System.Collections.Generic;
using LiveModConfig.Common.Discovery;
using LiveModConfig.Common.Diagnostics;
using LiveModConfig.Common.Status;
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
    private bool launcherCommitted, windowCommitted, statusTogglePending;
    private ulong launcherTick, windowTick, statusToggleTick;

    internal string PublicState(string surface)
    {
        bool available = LmcStatistics.TryLocalPlayer(out _);
        if (!available) return "Unavailable";
        var settings = LiveModConfigClientConfig.Settings;
        if (surface == "Launcher")
            return LmcPolicy.HudState(true, settings.ShowLauncher,
                ui?.CurrentState == null && (!settings.LauncherInventoryOnly || Main.playerInventory),
                launcher != null && interfaceAvailable && CanToggle(), launcherCommitted, launcherTick, Main.GameUpdateCount);
        return LmcPolicy.HudState(true, true, ui?.CurrentState != null,
            interfaceAvailable && CanDraw(),
            windowCommitted, windowTick, Main.GameUpdateCount);
    }

    private bool CanUseStatus() =>
        ui != null && interfaceAvailable && CanToggle() &&
        LmcStatistics.TryLocalPlayer(out Player player) && !player.dead &&
        LiveModConfigClientConfig.Settings.ShowStatusBuff;

    // The native Buff callback may run inside the native/compact draw stack.
    // Only record an edge here; discover configs and open the editor in UpdateUI.
    internal void RequestStatusToggle()
    {
        if (!CanUseStatus() ||
            (ui?.CurrentState is LiveConfigUIState editor && editor.PointerOwned) ||
            (launcher?.CurrentState != null && launcherState?.PointerOwned == true))
            return;
        statusTogglePending = true;
        statusToggleTick = Main.GameUpdateCount;
    }

    private bool ConsumeStatusToggle()
    {
        if (!statusTogglePending) return false;
        statusTogglePending = false;
        ulong now = Main.GameUpdateCount;
        if (now < statusToggleTick || now - statusToggleTick > 2UL || !CanUseStatus() ||
            !LmcStatistics.TryLocalPlayer(out Player player)) return false;
        int type = ModContent.BuffType<LiveConfigStatusBuff>();
        int capacity = Player.MaxBuffs;
        if (capacity <= 0 || player.buffType.Length != capacity || player.buffTime.Length != capacity)
            return false;
        int slot = player.FindBuffIndex(type);
        if (slot < 0 || slot >= player.buffTime.Length || player.buffTime[slot] <= 0)
            return false;
        Toggle();
        return true;
    }

    public override void Load()
    {
        if (Main.dedServ)
            return;
        ui = new UserInterface();
        launcher = new UserInterface();
    }

    internal void Toggle()
    {
        if (ui == null || !interfaceAvailable || !CanToggle())
            return;
        if (ui.CurrentState != null)
        {
            Close();
            return;
        }

        windowCommitted = launcherCommitted = false;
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

    // Draw eligibility is independent of owned text and OS focus.
    internal static bool CanDraw() =>
        !Main.inFancyUI && !Main.mapFullscreen && !Main.ingameOptionsWindow &&
        LmcStatistics.TryLocalPlayer(out _);

    internal static bool CanInteract(NumericInput own = null) =>
        LmcPolicy.CanInteract(CanDraw(), Main.hasFocus,
            Main.drawingPlayerChat || Main.editSign || Main.editChest,
            Main.CurrentInputTextTakerOverride != null &&
                !ReferenceEquals(Main.CurrentInputTextTakerOverride, own),
            PlayerInput.WritingText, own != null);

    internal static bool CanToggle() => CanInteract();

    private bool ShowLauncher() =>
        launcher != null && interfaceAvailable && ui?.CurrentState == null && CanToggle() &&
        LiveModConfigClientConfig.Settings.ShowLauncher &&
        (!LiveModConfigClientConfig.Settings.LauncherInventoryOnly || Main.playerInventory);

    private void Close()
    {
        windowCommitted = false;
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

    public override void OnWorldLoad() => LmcStatistics.InvalidateDiscovery();

    public override void OnWorldUnload()
    {
        ConfigAccess.ClearSeriesPermissionCache();
        Close();
        ConfigEditor.ClearPending();
        DebugLog.Clear();
        TooltipText.Clear();
        launcher?.SetState(null);
        launcherState = null;
        interfaceAvailable = true;
        launcherCommitted = windowCommitted = statusTogglePending = false;
        launcherTick = windowTick = statusToggleTick = 0;
        LmcStatistics.InvalidateDiscovery();
        consumeEnter = consumeEscape = false;
        escapeWasDown = enterWasDown = false;
    }

    public override void Unload()
    {
        ConfigAccess.ClearSeriesPermissionCache();
        OnWorldUnload();
        ui = launcher = null;
    }

    public override void PostUpdateInput()
    {
        // Called immediately after PlayerInput.UpdateInput. Consume only
        // Escape handled by our open overlay, not unrelated keyboard keys.
        if (ui == null) return;
        if (!CanDraw())
        {
            if (ui?.CurrentState is LiveConfigUIState blocked) blocked.FocusInput(null);
            consumeEnter = consumeEscape = false;
            var blockedKeys = Keyboard.GetState();
            enterWasDown = blockedKeys.IsKeyDown(Keys.Enter);
            escapeWasDown = blockedKeys.IsKeyDown(Keys.Escape);
            return;
        }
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
            bool ownsText = CanInteract(input);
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
        if (Main.drawingPlayerChat || Main.editSign || Main.editChest ||
            (Main.CurrentInputTextTakerOverride != null &&
             !(ui?.CurrentState is LiveConfigUIState inputOwner &&
               ReferenceEquals(Main.CurrentInputTextTakerOverride, inputOwner.FocusedInput))))
            consumeEnter = consumeEscape = false;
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
            CanInteract(state.FocusedInput))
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
        DebugLog.ObserveToggle();
        if (ConsumeStatusToggle()) return;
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
        else
        {
            launcherCommitted = false;
            if (launcher?.CurrentState != null) launcher.SetState(null);
        }

        if (ui.CurrentState == null)
            return;

        if (!CanDraw())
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
            launcherCommitted = statusTogglePending = false;
            launcher?.SetState(null);
            return;
        }

        if (ui.CurrentState == null && launcher?.CurrentState == null)
            return;

        layers.Insert(index, new LegacyGameInterfaceLayer("LiveModConfig: Floating editor",
            () =>
            {
                windowCommitted = launcherCommitted = false;
                if (ui?.CurrentState != null && CanDraw())
                {
                    ui.Draw(Main.spriteBatch, lastUpdate);
                    windowTick = Main.GameUpdateCount;
                    windowCommitted = true;
                }
                else if (ShowLauncher() && launcher?.CurrentState != null)
                {
                    launcher.Draw(Main.spriteBatch, lastUpdate);
                    launcherTick = Main.GameUpdateCount;
                    launcherCommitted = true;
                }
                return true;
            }, InterfaceScaleType.UI));
    }
}
