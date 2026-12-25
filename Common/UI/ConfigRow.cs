using System;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using AnakinsQoL.Internal;
using LiveModConfig.Common.Discovery;
using LiveModConfig.Common.Editing;
using LiveModConfig.Common.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.GameInput;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;
using Terraria.ModLoader.UI;
using Terraria.UI;

namespace LiveModConfig.Common.UI;

internal sealed class ConfigRow : UIPanel
{
    // One layout contract for all editable setting types, including favorites.
    private const float RowHorizontalPadding = 5f;
    private const float RowVerticalPadding = 8f;
    private const float TwoBandOpticalTopInset = 2f;
    private const float TopBandHeight = 22f;
    private const float BandGap = 4f;
    private const float LowerBandHeight = 26f;
    private const float LowerBandTop = TopBandHeight + BandGap;
    private const float NumericStepWidth = 22f, NumericStepGap = 2f, NumericStepReserve = 48f;
    private readonly LiveConfigUIState state;
    private readonly Mod owner;
    private readonly ModConfig config;
    private readonly ConfigDescriptor descriptor;
    private readonly ConfigEntry entry;
    private readonly Action<string> status;
    private readonly string label;
    private readonly string configCaption;
    private readonly string tooltip;
    private readonly TooltipCatalogPager tooltipCatalog;
    private readonly DeclaredPresentation declared;
    private readonly Color nativeRowColor;
    private bool HasRiskWarning => entry.UnverifiedCustomEditor || declared.Kind == DeclaredPresentationKind.Risk;
    private readonly NumericSpec numeric;
    private readonly bool isNumeric;
    private readonly bool useSlider;
    private readonly bool isColor;
    private readonly bool isFreeText;
    private readonly string[] options;
    private readonly bool noAlpha;
    private readonly PropertyInfo textPalette;
    private Color? currentPalette;
    private UIText precisionHint;
    private NumericInput numericInput;
    private readonly MovementEditorScope preset;
    private int presetRevision;
    private readonly LiveSlider slider;
    private UIText nameLabel;
    private UIAutoScaleTextTextPanel<string> choiceButton;
    private float lastWidth = -1;
    private object current;
    private bool failed;
    private bool dependencyDisabled;
    private Color normalLabelColor;
    private readonly System.Collections.Generic.Dictionary<UIElement, bool> numericMouse = new();

    internal ConfigRow(LiveConfigUIState state, Mod owner, ConfigDescriptor descriptor, ConfigEntry entry, Action<string> status)
    {
        this.state = state;
        this.owner = owner;
        this.descriptor = descriptor;
        config = descriptor.Config;
        preset = state.MovementEditor(config);
        presetRevision = preset?.Revision ?? 0;
        this.entry = entry;
        nativeRowColor = ConfigPresentation.RowColor(entry) ?? new Color(38, 53, 81);
        this.status = status;
        label = ConfigLocalization.Text(config, entry.Member, rich: true);
        ConfigLocalization.ConfigCaption(config, out _, out string scope);
        configCaption = scope;
        string nativeTooltip = ConfigLocalization.Text(config, entry.Member, true);
        // Recognize the series' native, localized first-line warning format.
        // Presentation only: this must not change discovery or safety policy.
        declared = DeclaredPresentation.Extract(ref nativeTooltip);
        tooltip = nativeTooltip;
        var catalog = ScalarEditorRegistry.TooltipCatalog(config.Mod, config, entry.Member.Name);
        if (catalog != null) tooltipCatalog = new TooltipCatalogPager(catalog, state.CatalogHit(config, entry));
        current = ConfigEditor.Read(config, entry);
        isNumeric = NumericSpec.TryCreate(entry, out numeric);
        isColor = entry.ValueType == typeof(Color);
        isFreeText = AdditionalValueTypes.IsFreeText(entry);
        noAlpha = isColor && AdditionalValueTypes.NoAlpha(entry);
        textPalette = isFreeText ? ScalarEditorRegistry.TextPalette(config.Mod, config, entry.Member.Name) : null;
        RefreshPalette();
        options = entry.ValueType == typeof(string) ? AdditionalValueTypes.Options(entry) : Array.Empty<string>();
        // A finite declared range is not necessarily practical for an absolute
        // slider. Never replace the author's validation limits with guessed ones.
        useSlider = isNumeric && (numeric.Max - numeric.Min) / numeric.Step <= 10000d;

        Width.Set(0, 1);
        bool singleBand = entry.ValueType == typeof(bool);
        float topPadding = RowVerticalPadding + (singleBand ? 0f : TwoBandOpticalTopInset);
        Height.Set(topPadding + RowVerticalPadding + (singleBand ? TopBandHeight : LowerBandTop + LowerBandHeight), 0);
        SetPadding(RowHorizontalPadding);
        PaddingTop = topPadding;
        PaddingBottom = RowVerticalPadding;
        BackgroundColor = RowColor();

        // Fit after layout rather than assigning an unbounded native minimum width.
        nameLabel = new UIText("", 0.78f);
        if (HasRiskWarning)
        {
            nameLabel.TextColor = new Color(255, 150, 150);
            BorderColor = new Color(185, 72, 72);
        }
        else if (declared.Kind == DeclaredPresentationKind.Performance)
            nameLabel.TextColor = new Color(240, 166, 110);
        else if (declared.Kind == DeclaredPresentationKind.Maintained)
            nameLabel.TextColor = new Color(125, 220, 155);
        normalLabelColor = nameLabel.TextColor;
        nameLabel.IgnoresMouseInteraction = true;
        nameLabel.Left.Set(26, 0);
        Append(nameLabel);
        string favoriteKey = LiveConfigUIState.FavoriteKey(config, entry);
        var favorite = new FavoriteMark(() => state.IsFavorite(favoriteKey),
            () => state.ToggleFavorite(favoriteKey));
        if (entry.ValueType == typeof(bool))
            favorite.VAlign = 0.5f;
        Append(favorite);

        if (isNumeric)
        {
            numericInput = new NumericInput(state, () => failed ? "-" : Format(current),
                SubmitNumber, ReportInputStatus, initialDraft: () => Format(current));
            numericInput.Left.Set(-NumericStepReserve, 0);
            Append(numericInput);
        }

        if (isNumeric)
        {
            var minus = AddButton("-", -(NumericStepWidth + NumericStepGap), () => Step(-1));
            minus.HAlign = 1f;
            if (useSlider)
            {
                slider = new LiveSlider(numeric, entry.ValueType,
                    () => NumericSpec.ToNumber(current),
                    Apply, ConfigAccess.IsRemoteServerConfig(config), () => state.PointerPosition,
                    HasRiskWarning ? new Color(255, 150, 150) :
                        ConfigPresentation.SliderColor(entry) ?? new Color(72, 149, 225));
                slider.Left.Set(0, 0);
                slider.Top.Set(LowerBandTop + (LowerBandHeight - 24f) / 2f, 0);
                slider.Width.Set(0, 1);
                slider.Height.Set(24, 0);
                Append(slider);
            }
            else
            {
                precisionHint = new UIText("", 0.72f)
                {
                    HAlign = 0.5f,
                    IgnoresMouseInteraction = true,
                    TextColor = new Color(174, 194, 220)
                };
                precisionHint.Top.Set(LowerBandTop + 4f, 0);
                Append(precisionHint);
            }
            var plus = AddButton("+", 0, () => Step(1));
            plus.HAlign = 1;
        }
        else if (entry.ValueType == typeof(bool))
        {
            nameLabel.VAlign = 0.5f;
            var checkbox = new CheckMark(() => !failed && current is true);
            checkbox.Width.Set(22, 0);
            checkbox.Height.Set(22, 0);
            checkbox.HAlign = 1f;
            checkbox.VAlign = 0.5f;
            checkbox.IgnoresMouseInteraction = true;
            Append(checkbox);
            // Like a native toggle, handle one mouse-down on the row.
            // Decorative children do not participate in hit testing.
            OnLeftMouseDown += (evt, _) =>
            {
                if (evt.Target == this)
                    ToggleBoolean();
            };
        }
        else if (isColor)
        {
            numericInput = new NumericInput(state, () => failed ? "-" : Format(current),
                null, ReportInputStatus, textSubmit: SubmitColor, initialDraft: () => Format(current),
                hintKey: noAlpha ? "ColorRGBHint" : "ColorRGBAHint");
            numericInput.HAlign = 0;
            numericInput.Left.Set(0, 0);
            numericInput.Top.Set(LowerBandTop, 0);
            numericInput.Width.Set(-28, 1);
            numericInput.Height.Set(LowerBandHeight, 0);
            Append(numericInput);
            var swatch = new ColorSwatch(() => current is Color c ? c : Color.Transparent);
            swatch.HAlign = 1f;
            swatch.Top.Set(LowerBandTop + (LowerBandHeight - 22f) / 2f, 0);
            swatch.Width.Set(22, 0);
            swatch.Height.Set(22, 0);
            swatch.IgnoresMouseInteraction = true;
            Append(swatch);
        }
        else if (isFreeText)
        {
            numericInput = new NumericInput(state, () => failed ? "-" :
                (current as string ?? ""), null, ReportInputStatus, textSubmit: SubmitText,
                initialDraft: () => current as string ?? "", hintKey: "TextHint",
                maxLength: AdditionalValueTypes.MaxTextLength, palette: () => currentPalette);
            numericInput.HAlign = 0;
            numericInput.Left.Set(0, 0);
            numericInput.Top.Set(LowerBandTop, 0);
            numericInput.Width.Set(0, 1);
            numericInput.Height.Set(LowerBandHeight, 0);
            Append(numericInput);
        }
        else
        {
            choiceButton = AddButton(ConfigLocalization.PlainDisplay(Format(current)), 0, Cycle);
            choiceButton.Width.Set(0, 1);
        }
        if (isNumeric)
        {
            foreach (var child in Children)
                if (child is NumericInput or LiveSlider or UIAutoScaleTextTextPanel<string>)
                    CaptureNumeric(child);
            RefreshDependency();
        }
    }

    private void CaptureNumeric(UIElement element)
    {
        numericMouse[element] = element.IgnoresMouseInteraction;
        foreach (var child in element.Children) CaptureNumeric(child);
    }

    private void RefreshDependency()
    {
        if (!isNumeric) return;
        bool disabled = !SeriesConfigControls.CanAdjust(config, entry.Member);
        if (disabled && !dependencyDisabled) numericInput?.Cancel();
        dependencyDisabled = disabled;
        foreach (var pair in numericMouse)
            pair.Key.IgnoresMouseInteraction = disabled || pair.Value;
        nameLabel.TextColor = disabled ? Color.Gray : normalLabelColor;
    }

    private UIAutoScaleTextTextPanel<string> AddButton(string text, float left, Action click)
    {
        UIAutoScaleTextTextPanel<string> button = isNumeric && (text is "+" or "-")
            ? new StepButton(text == "+")
            : new UIAutoScaleTextTextPanel<string>(text, 0.8f);
        button.Left.Set(left, 0);
        if (isNumeric && (text is "+" or "-"))
        {
            button.Top.Set(0, 0);
            button.Width.Set(NumericStepWidth, 0);
            button.Height.Set(TopBandHeight, 0);
        }
        else
        {
            button.Top.Set(LowerBandTop, 0);
            button.Width.Set(32, 0);
            button.Height.Set(LowerBandHeight, 0);
        }
        button.SetPadding(2);
        button.OnLeftClick += (_, _) => click();
        Append(button);
        return button;
    }

    private void ReportInputStatus(string key)
    {
        DebugLog.Edit(config.FullName + "/" + entry.Member.Name, key);
        status(key);
    }

    private Color RowColor() => (HasRiskWarning
        ? new Color(75, 36, 48) : nativeRowColor) * state.BackgroundOpacity;

    private bool SubmitText(string text)
    {
        if (failed || !AdditionalValueTypes.IsValidText(text))
        {
            DebugLog.Edit(config.FullName + "/" + entry.Member.Name, "InvalidText");
            status("InvalidText");
            return false;
        }
        return Apply(text);
    }

    private bool SubmitColor(string text)
    {
        if (failed || current is not Color color ||
            !AdditionalValueTypes.TryParseColor(text, color, noAlpha, out Color result))
        {
            DebugLog.Edit(config.FullName + "/" + entry.Member.Name, "InvalidColor");
            status("InvalidColor");
            return false;
        }
        return Apply(result);
    }

    private bool SubmitNumber(double value)
    {
        if (failed || !double.IsFinite(value) || value < numeric.Min || value > numeric.Max)
        {
            DebugLog.Edit(config.FullName + "/" + entry.Member.Name, "InvalidNumber");
            status("InvalidNumber");
            return false;
        }
        return Apply(numeric.Normalize(value, entry.ValueType));
    }

    private void Step(int direction)
    {
        if (failed)
            return;
        double value = NumericSpec.ToNumber(current);
        if (!double.IsFinite(value))
        {
            // A broken third-party value can still be repaired through direct input.
            DebugLog.Edit(config.FullName + "/" + entry.Member.Name, "InvalidNumber");
            status("InvalidNumber");
            return;
        }
        // Advance using decimal step arithmetic when available, then snap.
        // Canonical float conversion avoids widening endpoints out of range.
        double next = numeric.Next(value, direction);
        Apply(numeric.Normalize(next, entry.ValueType));
    }

    private void ToggleBoolean()
    {
        if (Main.drawingPlayerChat || Main.editSign || Main.editChest)
            return;
        state.FocusInput(null);
        Cycle();
    }

    private void Cycle()
    {
        if (failed)
            return;
        if (entry.ValueType == typeof(bool))
            Apply(!(bool)current);
        else if (options.Length > 0)
        {
            int i = Array.IndexOf(options, current as string);
            Apply(options[(i + 1) % options.Length]);
        }
        else if (entry.ValueType.IsEnum)
        {
            if (SeriesConfigControls.IsVisibilityBatch(config, entry.Member))
            {
                Apply(SeriesConfigControls.NextBatchChoice(entry.ValueType, current));
                return;
            }
            Array values = Enum.GetValues(entry.ValueType);
            if (values.Length == 0)
                return;
            int i = Array.IndexOf(values, current);
            Apply(values.GetValue((i + 1) % values.Length));
        }
    }

    private string DisplayLabel => HasRiskWarning ? ConfigLocalization.PlainDisplay(label) : label;

    private string ChoiceCaption() => failed ? "-" : entry.ValueType.IsEnum
        ? ConfigLocalization.EnumText(config, entry.ValueType, current, rich: true)
        : ConfigLocalization.PlainDisplay(Format(current));

    private string Format(object value) =>
        value is Color color ? AdditionalValueTypes.FormatColor(color, noAlpha) :
        value is bool boolean ? LiveConfigUIState.L(boolean ? "On" : "Off") :
        value is float single ? single.ToString("G", CultureInfo.InvariantCulture) :
        value is double number ? number.ToString("G", CultureInfo.InvariantCulture) :
        entry.ValueType.IsEnum ? ConfigLocalization.EnumText(config, entry.ValueType, value) :
        value?.ToString() ?? "-";

    private bool Apply(object value)
    {
        if (failed || !LiveConfigUISystem.CanInteract(state.FocusedInput))
            return false;
        if (preset != null && (presetRevision != preset.Revision || !preset.Current))
        {
            status("PresetChanged");
            return false;
        }
        bool success = ConfigEditor.TrySave(owner, descriptor, entry, value, out string result,
            state.AllowUnverifiedCustomEditors);
        status(result);
        RefreshValue();
        return success;
    }

    private void RefreshValue()
    {
        if (failed)
            return;
        try
        {
            object next = ConfigEditor.Read(config, entry);
            if (!Equals(next, current))
            {
                current = next;
                UpdateLabels(true);
            }
        }
        catch (Exception ex)
        {
            failed = true;
            owner.Logger.Warn($"Live Mod Config stopped reading {config.FullName}/{entry.Member.Name}: {ex.GetType().Name}");
            numericInput?.Cancel();
            choiceButton?.SetText("-");
            status("SaveFailed");
        }
    }

    private void UpdateLabels(bool force = false)
    {
        float width = GetInnerDimensions().Width;
        if (!force && width == lastWidth)
            return;
        lastWidth = width;

        if (isNumeric)
        {
            float valueWidth = Math.Max(48, Math.Min(112, (width - NumericStepReserve) * 0.38f));
            if (numericInput.Width.Pixels != valueWidth)
            {
                numericInput.Width.Set(valueWidth, 0);
                numericInput.Recalculate();
            }
            precisionHint?.SetText(LiveConfigUIState.Fit(LiveConfigUIState.L("PreciseMode"), Math.Max(0, width - 8), 0.72f));
            nameLabel.SetText(RichConfigText.Fit(DisplayLabel, Math.Max(0, width - valueWidth - NumericStepReserve - 36), 0.78f));
        }
        else if (entry.ValueType == typeof(bool))
            nameLabel.SetText(RichConfigText.Fit(DisplayLabel, Math.Max(0, width - 56), 0.78f));
        else if (isColor || isFreeText)
            nameLabel.SetText(RichConfigText.Fit(DisplayLabel, Math.Max(0, width - 26), 0.78f));
        else
        {
            nameLabel.SetText(RichConfigText.Fit(DisplayLabel, Math.Max(0, width - 26), 0.78f));
            choiceButton.SetText(RichConfigText.Fit(ChoiceCaption(), Math.Max(0, width - 10), 0.8f));
        }
    }

    private void RefreshPalette()
    {
        if (textPalette == null) return;
        try { currentPalette = textPalette.GetValue(config) is Color color ? color : null; }
        catch (Exception) { currentPalette = null; }
    }

    public override void Update(GameTime gameTime)
    {
        if (preset != null && presetRevision != preset.Revision)
        {
            presetRevision = preset.Revision;
            if (numericInput?.Focused == true || slider?.Dragging == true)
            {
                numericInput?.Cancel();
                slider?.Cancel();
                status("PresetChanged");
            }
        }
        tooltipCatalog?.Update(IsMouseHovering && state.FocusedInput == null);
        RefreshValue();
        RefreshPalette();
        RefreshDependency();
        BackgroundColor = RowColor();
        base.Update(gameTime);
        UpdateLabels();
    }

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        base.DrawSelf(spriteBatch);
        if (!HasRiskWarning && declared.Kind == DeclaredPresentationKind.None)
            ShowRowTooltip();
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        base.Draw(spriteBatch);
        // Child controls may provide their own tooltip. For a risky row,
        // render the warning last so the red heading is never replaced.
        if (HasRiskWarning || declared.Kind != DeclaredPresentationKind.None)
            ShowRowTooltip();
    }

    private void ShowRowTooltip()
    {
        if (IsMouseHovering && state.FocusedInput == null)
        {
            string shown = entry.ValueType.IsEnum ? ChoiceCaption() :
                isFreeText && currentPalette is Color tint ? RichConfigText.PaletteCaption(Format(current), tint) :
                ReadOnlySection.SafeCaption(Format(current));
            string text = configCaption + "\n" + label + ": " + shown;
            string providerHeading = declared.Heading;
            string optionTooltip = entry.ValueType.IsEnum
                ? ConfigLocalization.EnumText(config, entry.ValueType, current, true) : "";
            var optionHeading = DeclaredPresentation.Extract(ref optionTooltip);
            if (optionHeading.Heading != null && optionHeading.Heading != providerHeading)
                providerHeading = string.IsNullOrEmpty(providerHeading) ? optionHeading.Heading :
                    providerHeading + "\n" + optionHeading.Heading;
            if (entry.UnverifiedCustomEditor)
                text += "\n" + LiveConfigUIState.L("UnsafeEditorHint");
            if (!string.IsNullOrEmpty(optionTooltip) && optionTooltip != tooltip)
                text += "\n" + optionTooltip;
            if (!string.IsNullOrEmpty(tooltip))
                text += "\n" + tooltip;
            if (dependencyDisabled)
                text += "\n" + LiveConfigUIState.L("DependencyDisabled");
            if (tooltipCatalog != null)
                text += "\n" + tooltipCatalog.Text;
            if (ConfigAccess.IsRemoteServerConfig(config))
                text += "\n" + LiveConfigUIState.L("HostServerHint");
            if (isNumeric && !useSlider)
                text += "\n" + LiveConfigUIState.L("WideRangeHint") + "\n" +
                    numeric.Min.ToString("G", CultureInfo.InvariantCulture) + " - " +
                    numeric.Max.ToString("G", CultureInfo.InvariantCulture) + "  |  " +
                    LiveConfigUIState.L("Step") + ": " + numeric.Step.ToString("G", CultureInfo.InvariantCulture);
            // Preserve provider heading and actual consumer editor risk independently.
            string risk = entry.UnverifiedCustomEditor && declared.Kind != DeclaredPresentationKind.Risk
                ? LiveConfigUIState.L("RiskWarning") : null;
            TooltipText.Show(text, risk, ConfigLocalization.OwnerFooter(config), providerHeading);
        }
    }

    private sealed class ColorSwatch : UIElement
    {
        private readonly Func<Color> read;
        internal ColorSwatch(Func<Color> read) => this.read = read;

        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            Rectangle r = GetDimensions().ToRectangle();
            Color c = read();
            ConfigControlFrame.Draw(spriteBatch, r, new Color(96, 111, 138), c, checker: true);
        }
    }

    private sealed class CheckMark : UIElement
    {
        private readonly Func<bool> read;
        internal CheckMark(Func<bool> read) => this.read = read;

        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            Rectangle r = GetDimensions().ToRectangle();
            var pixel = TextureAssets.MagicPixel.Value;
            bool active = read();
            ConfigControlFrame.Draw(spriteBatch, r,
                active ? new Color(88, 166, 128) : new Color(96, 111, 138),
                active ? new Color(38, 93, 70) : new Color(17, 25, 39));
            if (!active) return;
            for (int i = 0; i < 5; i++)
                spriteBatch.Draw(pixel, new Rectangle(r.X + 4 + i, r.Y + 9 + i, 3, 3), Color.White);
            for (int i = 0; i < 9; i++)
                spriteBatch.Draw(pixel, new Rectangle(r.X + 8 + i, r.Y + 13 - i, 3, 3), Color.White);
        }
    }

    // Draw only the track; use normal Terraria UI hit testing and events.
    private sealed class LiveSlider : UIElement
    {
        private readonly NumericSpec spec;
        private readonly Type type;
        private readonly Func<double> read;
        private readonly Func<object, bool> apply;
        private readonly Stopwatch timer = Stopwatch.StartNew();
        private readonly bool releaseOnly;
        private readonly Color fillColor;
        private readonly Func<Vector2> pointer;
        private float previewFraction;
        private bool dragging;
        internal bool Dragging => dragging;
        internal void Cancel() => dragging = false;
        private bool rejected;
        private object lastSubmitted;

        internal LiveSlider(NumericSpec spec, Type type, Func<double> read, Func<object, bool> apply, bool releaseOnly, Func<Vector2> pointer, Color fillColor)
        {
            this.spec = spec;
            this.type = type;
            this.read = read;
            this.apply = apply;
            this.releaseOnly = releaseOnly;
            this.fillColor = fillColor;
            this.pointer = pointer;
        }

        public override void LeftMouseDown(UIMouseEvent evt)
        {
            base.LeftMouseDown(evt);
            if (!LiveConfigUISystem.CanInteract())
                return;
            dragging = true;
            rejected = false;
            lastSubmitted = null;
            if (releaseOnly)
                Preview(evt.MousePosition.X);
            else
                Submit(evt.MousePosition.X, true);
        }

        public override void LeftMouseUp(UIMouseEvent evt)
        {
            // Vanilla may report a release after another UI consumes mouseLeft.
            // Physical release (or focus loss) determines the end of our drag.
            if (!Main.hasFocus || Mouse.GetState().LeftButton != ButtonState.Pressed)
                Finish(evt.MousePosition.X);
            base.LeftMouseUp(evt);
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);
            if (!dragging)
                return;
            // Losing OS focus cancels an unsubmitted preview. Never commit
            // a slider value using a stale pointer after alt-tab.
            if (!LiveConfigUISystem.CanInteract())
            {
                dragging = false;
                return;
            }

            Main.LocalPlayer.mouseInterface = true;
            PlayerInput.LockVanillaMouseScroll("LiveModConfig/Slider");
            float x = pointer().X;
            if (Mouse.GetState().LeftButton != ButtonState.Pressed)
                Finish(x);
            else if (releaseOnly)
                Preview(x);
            else
                Submit(x, false);
        }

        private void Finish(float x)
        {
            if (!dragging)
                return;
            if (LiveConfigUISystem.CanInteract())
                Submit(x, true);
            dragging = false;
        }

        private void Preview(float x)
        {
            var area = GetDimensions();
            if (area.Width > 0)
                previewFraction = Math.Clamp((x - area.X) / area.Width, 0f, 1f);
        }

        private void Submit(float x, bool force)
        {
            if (rejected || (!force && timer.ElapsedMilliseconds < 200))
                return;

            var area = GetDimensions();
            if (area.Width <= 0)
                return;

            double fraction = Math.Clamp((x - area.X) / area.Width, 0f, 1f);
            object value = spec.Normalize(spec.Min + fraction * (spec.Max - spec.Min), type);
            if (Equals(value, lastSubmitted))
                return;

            lastSubmitted = value;
            timer.Restart();
            if (!apply(value))
                rejected = true; // stop retries for this drag after a rejection
        }

        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            var area = GetDimensions();
            if (area.Width <= 0)
                return;
            double current = read();
            float proportion = double.IsFinite(current)
                ? (float)Math.Clamp((current - spec.Min) / (spec.Max - spec.Min), 0d, 1d) : 0f;
            if (releaseOnly && dragging)
                proportion = previewFraction;
            int width = Math.Max(1, (int)area.Width);
            int x = (int)area.X;
            int y = (int)(area.Y + area.Height / 2);
            var pixel = TextureAssets.MagicPixel.Value;
            spriteBatch.Draw(pixel, new Rectangle(x, y - 4, width, 8), Color.Black);
            if (width > 2)
            {
                spriteBatch.Draw(pixel, new Rectangle(x + 1, y - 3, width - 2, 6), new Color(12, 19, 32));
                int filled = (int)((width - 2) * proportion);
                if (filled > 0) spriteBatch.Draw(pixel, new Rectangle(x + 1, y - 3, filled, 6), fillColor);
            }
            int thumbWidth = Math.Min(8, width);
            int thumbX = x + (int)((width - thumbWidth) * proportion);
            spriteBatch.Draw(pixel, new Rectangle(thumbX, y - 9, thumbWidth, 18), Color.Black);
            if (thumbWidth > 2)
                spriteBatch.Draw(pixel, new Rectangle(thumbX + 1, y - 8, thumbWidth - 2, 16), Color.White);
        }
    }
}
