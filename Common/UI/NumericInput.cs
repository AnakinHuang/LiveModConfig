using System;
using System.Globalization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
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
    private readonly Func<Color?> palette;
    private Color? displayedPalette;
    private string draft = "";
    private string originalDraft = "";
    private string displayed = "";
    private float displayedWidth = -1;

    internal bool Focused => state.FocusedInput == this;

    internal NumericInput(LiveConfigUIState state, Func<string> read,
        Func<double, bool> submit, Action<string> status,
        Func<string, bool> textSubmit = null, Func<string> initialDraft = null,
        Action<string> changed = null, string hintKey = "NumericHint", int maxLength = 48,
        Func<Color?> palette = null, bool leftAligned = false)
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
        this.palette = palette;
        SetPadding(2);
        Width.Set(104, 0);
        Height.Set(22, 0);
        HAlign = 1f;
        BackgroundColor = new Color(15, 23, 38, 235);
        BorderColor = new Color(89, 115, 151);
        text = new UIText("", 0.76f)
        {
            HAlign = leftAligned ? 0f : 0.5f,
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
                // Edit the complete current value, never the truncated label.
                draft = initialDraft?.Invoke() ?? read() ?? "";
                originalDraft = draft;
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
                (Mouse.GetState().LeftButton == ButtonState.Pressed && !ContainsPoint(state.PointerPosition)))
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
        string value = Focused ? draft + "|" : read() ?? "";
        float width = GetInnerDimensions().Width;
        Color? tint = palette?.Invoke();
        if (value == displayed && width == displayedWidth && tint == displayedPalette)
            return;
        displayed = value;
        displayedWidth = width;
        displayedPalette = tint;
        float available = Math.Max(0, width - 2);
        text.TextColor = tint.HasValue && Focused ? new Color(tint.Value.R, tint.Value.G, tint.Value.B) : Color.White;
        if (tint.HasValue && !Focused)
            text.SetText(RichConfigText.Fit(RichConfigText.PaletteCaption(value, tint.Value), available, 0.76f));
        else if (tint.HasValue && Focused)
            text.SetText(FitTail(value, available).Replace('[', '［').Replace(']', '］'));
        else
            text.SetText(Focused ? FitTail(value, available) : LiveConfigUIState.Fit(value, available, 0.76f));
    }

    // Terraria's native GetInputText appends at the end. Show the end of
    // long drafts (and caret) while editing, without truncating stored text.
    private static string FitTail(string value, float width)
    {
        var font = Terraria.GameContent.FontAssets.MouseText.Value;
        if (font.MeasureString(value).X * 0.76f <= width)
            return value;
        if (font.MeasureString("...|").X * 0.76f > width)
            return LiveConfigUIState.Fit("|", width, 0.76f);

        // Binary search the suffix rather than measuring thousands of
        // progressively shorter strings for long third-party titles.
        int lo = 0, hi = value.Length - 1;
        while (lo < hi)
        {
            int mid = lo + (hi - lo) / 2;
            if (font.MeasureString("..." + value.Substring(mid)).X * 0.76f <= width)
                hi = mid;
            else
                lo = mid + 1;
        }
        if (lo < value.Length && char.IsLowSurrogate(value[lo]))
            lo++;
        return "..." + value.Substring(lo);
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
        // Existing over-limit values remain intact; users may shorten them.
        if ((next.Length <= maxLength || next.Length < draft.Length) && next != draft)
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
            // Enter without edits must not normalize an existing off-step
            // number, turn null into empty text, or send a server request.
            if (draft == originalDraft)
            {
                Cancel();
                RefreshDisplay();
                return;
            }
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
            // Another UI may have acquired text ownership since UpdateUI.
            // Drawing must not steal that focus back.
            if (!Main.hasFocus || Main.drawingPlayerChat || Main.editSign || Main.editChest ||
                (Main.CurrentInputTextTakerOverride != null &&
                 !ReferenceEquals(Main.CurrentInputTextTakerOverride, this)))
                Cancel();
            else
            {
                ClaimInput();
                Main.instance.HandleIME();
            }
        }
        base.DrawSelf(spriteBatch);
        if (IsMouseHovering && !Focused)
            UICommon.TooltipMouseText(LiveConfigUIState.L(hintKey));
    }
}
