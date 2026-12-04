using System;
using System.Globalization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent.UI.Elements;
using Terraria.GameInput;
using Terraria.ModLoader.UI;
using Terraria.UI;

namespace LiveModConfig.Common.UI;

// Native text input, with one focused field per overlay. Enter submits;
// Esc, clicking elsewhere, switching pages or closing cancels the draft.
internal sealed class NumericInput : UIPanel
{
    private readonly LiveConfigUIState state;
    private readonly Func<string> read;
    private readonly Func<double, bool> submit;
    private readonly Action<string> status;
    private readonly UIText text;
    private readonly Func<string, bool> textSubmit;
    private readonly Func<string> initialDraft;
    private readonly Action<string> changed;
    private readonly string hintKey;
    private readonly int maxLength;
    private string draft = "";
    private string displayed = "";
    private float displayedWidth = -1;

    internal bool Focused => state.FocusedInput == this;

    internal NumericInput(LiveConfigUIState state, Func<string> read,
        Func<double, bool> submit, Action<string> status,
        Func<string, bool> textSubmit = null, Func<string> initialDraft = null,
        Action<string> changed = null, string hintKey = "NumericHint", int maxLength = 48)
    {
        this.state = state;
        this.read = read;
        this.submit = submit;
        this.status = status;
        this.textSubmit = textSubmit;
        this.initialDraft = initialDraft;
        this.changed = changed;
        this.hintKey = hintKey;
        this.maxLength = maxLength;
        SetPadding(2);
        Width.Set(104, 0);
        Height.Set(22, 0);
        HAlign = 1f;
        BackgroundColor = new Color(15, 23, 38, 235);
        BorderColor = new Color(89, 115, 151);
        text = new UIText("", 0.76f)
        {
            HAlign = 0.5f,
            VAlign = 0.5f,
            IgnoresMouseInteraction = true
        };
        Append(text);
        OnLeftClick += (_, _) =>
        {
            if (Main.drawingPlayerChat || Main.editSign || Main.editChest ||
                (Main.CurrentInputTextTakerOverride != null &&
                 !ReferenceEquals(Main.CurrentInputTextTakerOverride, this)))
                return;
            if (!Focused)
            {
                state.FocusInput(this);
                // Start empty so users can type a replacement immediately.
                draft = initialDraft?.Invoke() ?? "";
                Main.clrInput();
                Main.inputTextEnter = false;
                Main.inputTextEscape = false;
            }
        };
    }

    internal void Cancel()
    {
        if (Focused)
            state.FocusInput(null);
    }

    public override void Update(GameTime gameTime)
    {
        if (Focused)
        {
            if (!Main.hasFocus || Main.drawingPlayerChat || Main.editSign || Main.editChest ||
                (Main.CurrentInputTextTakerOverride != null &&
                 !ReferenceEquals(Main.CurrentInputTextTakerOverride, this)) ||
                (Main.mouseLeft && !ContainsPoint(Main.MouseScreen)))
                Cancel();
            else
                ClaimInput();
        }

        BorderColor = Focused ? new Color(226, 192, 110) : new Color(89, 115, 151);
        base.Update(gameTime);
        RefreshDisplay();
    }

    private void RefreshDisplay()
    {
        string value = Focused ? draft + "|" : read();
        float width = GetInnerDimensions().Width;
        if (value == displayed && width == displayedWidth)
            return;
        displayed = value;
        displayedWidth = width;
        text.SetText(LiveConfigUIState.Fit(value, Math.Max(0, width - 2), 0.76f));
    }

    private void ClaimInput()
    {
        PlayerInput.WritingText = true;
        Main.CurrentInputTextTakerOverride = this;
        // Vanilla's Enter-to-chat path checks chatRelease, not WritingText.
        Main.chatRelease = false;
    }

    // Read once during the input phase, never during drawing. Keep Enter
    // and Escape handling independent from the overlay's rendering rate.
    internal void ProcessInput(bool enterPressed)
    {
        if (!Focused)
            return;
        if (!Main.hasFocus || Main.editSign || Main.editChest || Main.drawingPlayerChat ||
            (Main.CurrentInputTextTakerOverride != null &&
             !ReferenceEquals(Main.CurrentInputTextTakerOverride, this)))
        {
            Cancel();
            return;
        }
        ClaimInput();
        string next = Main.GetInputText(draft);
        if (next.Length <= maxLength && next != draft)
        {
            draft = next;
            changed?.Invoke(draft);
        }

        if (Main.inputTextEscape)
        {
            Main.inputTextEscape = false;
            Cancel();
        }
        else if (Main.inputTextEnter || enterPressed)
        {
            Main.inputTextEnter = false;
            Main.chatRelease = false;
            if (textSubmit != null)
            {
                if (textSubmit(draft))
                    Cancel();
                RefreshDisplay();
                return;
            }
            bool parsed = double.TryParse(draft, NumberStyles.Float, CultureInfo.InvariantCulture, out double value) ||
                double.TryParse(draft, NumberStyles.Float, CultureInfo.CurrentCulture, out value);
            if (parsed && double.IsFinite(value) && submit(value))
                Cancel();
            else if (!parsed || !double.IsFinite(value))
                status("InvalidNumber");
        }
        RefreshDisplay();
    }

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        if (Focused)
        {
            ClaimInput();
            Main.instance.HandleIME();
        }
        base.DrawSelf(spriteBatch);
        if (IsMouseHovering && !Focused)
            UICommon.TooltipMouseText(LiveConfigUIState.L(hintKey));
    }
}
