using System;
using System.Diagnostics;
using System.Globalization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.GameInput;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;
using Terraria.ModLoader.UI;
using Terraria.UI;
using LiveModConfig.Common.Discovery;
using LiveModConfig.Common.Editing;

namespace LiveModConfig.Common.UI;

internal sealed class ConfigRow : UIPanel
{
    private readonly Mod owner;
    private readonly ModConfig config;
    private readonly ConfigEntry entry;
    private readonly Action<string> status;
    private readonly string label;
    private readonly string tooltip;
    private readonly NumericSpec numeric;
    private readonly bool isNumeric;
    private UIText valueLabel;
    private UIText nameLabel;
    private UITextPanel<string> choiceButton;
    private float lastWidth = -1;
    private object current;
    private bool failed;

    internal ConfigRow(Mod owner, ModConfig config, ConfigEntry entry, Action<string> status)
    {
        this.owner = owner;
        this.config = config;
        this.entry = entry;
        this.status = status;
        label = ConfigLocalization.Text(config, entry.Member);
        tooltip = ConfigLocalization.Text(config, entry.Member, true);
        current = ConfigEditor.Read(config, entry);
        isNumeric = NumericSpec.TryCreate(entry, out numeric);

        Width.Set(0, 1);
        Height.Set(66, 0);
        SetPadding(5);
        BackgroundColor = new Color(38, 53, 81, 230);

        nameLabel = new UIText(label, 0.78f);
        Append(nameLabel);

        if (isNumeric)
        {
            valueLabel = new UIText(Format(current), 0.78f);
            valueLabel.HAlign = 1;
            valueLabel.Top.Set(2, 0);
            Append(valueLabel);
        }

        if (isNumeric)
        {
            AddButton("−", 0, () => Step(-1));
            var slider = new LiveSlider(numeric, entry.ValueType,
                () => Convert.ToDouble(current, CultureInfo.InvariantCulture),
                Apply);
            slider.Left.Set(38, 0);
            slider.Top.Set(25, 0);
            slider.Width.Set(-76, 1);
            slider.Height.Set(24, 0);
            Append(slider);
            var plus = AddButton("+", 0, () => Step(1));
            plus.HAlign = 1;
        }
        else
        {
            choiceButton = AddButton(Format(current), 0, Cycle);
            choiceButton.Width.Set(0, 1);
        }
    }

    private UITextPanel<string> AddButton(string text, float left, Action click)
    {
        var button = new UITextPanel<string>(text, 0.8f);
        button.Left.Set(left, 0);
        button.Top.Set(25, 0);
        button.Width.Set(32, 0);
        button.Height.Set(26, 0);
        button.SetPadding(2);
        button.OnLeftClick += (_, _) => click();
        Append(button);
        return button;
    }

    private void Step(int direction)
    {
        if (!failed)
            Apply(numeric.Normalize(Convert.ToDouble(current, CultureInfo.InvariantCulture)
                + direction * numeric.Step, entry.ValueType));
    }

    private void Cycle()
    {
        if (failed)
            return;
        if (entry.ValueType == typeof(bool))
            Apply(!(bool)current);
        else if (entry.ValueType.IsEnum)
        {
            Array values = Enum.GetValues(entry.ValueType);
            if (values.Length == 0)
                return;
            int i = Array.IndexOf(values, current);
            Apply(values.GetValue((i + 1) % values.Length));
        }
    }

    private string Format(object value) =>
        value is bool boolean ? LiveConfigUIState.L(boolean ? "On" : "Off") :
        value is float or double ? Convert.ToDouble(value).ToString("0.########", CultureInfo.InvariantCulture) :
        entry.ValueType.IsEnum ? ConfigLocalization.EnumText(config, entry.ValueType, value) :
        value?.ToString() ?? "—";

    private bool Apply(object value)
    {
        if (failed)
            return false;
        bool success = ConfigEditor.TrySave(owner, config, entry, value, out string result);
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
            valueLabel?.SetText("—");
            choiceButton?.SetText("—");
            status("SaveFailed");
        }
    }

    private void UpdateLabels(bool force = false)
    {
        float width = GetInnerDimensions().Width;
        if (!force && width == lastWidth)
            return;
        lastWidth = width;

        string value = failed ? "—" : Format(current);
        if (isNumeric)
        {
            float valueWidth = Math.Min(width * 0.38f,
                FontAssets.MouseText.Value.MeasureString(value).X * 0.78f + 8);
            nameLabel.SetText(LiveConfigUIState.Fit(label, Math.Max(0, width - valueWidth - 10), 0.78f));
            valueLabel.SetText(LiveConfigUIState.Fit(value, Math.Max(0, valueWidth), 0.78f));
        }
        else
        {
            nameLabel.SetText(LiveConfigUIState.Fit(label, Math.Max(0, width), 0.78f));
            choiceButton.SetText(LiveConfigUIState.Fit(value, Math.Max(0, width - 10), 0.8f));
        }
    }

    public override void Update(GameTime gameTime)
    {
        RefreshValue();
        base.Update(gameTime);
        UpdateLabels();
    }

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        base.DrawSelf(spriteBatch);
        if (IsMouseHovering)
        {
            string text = label + ": " + Format(current);
            if (!string.IsNullOrEmpty(tooltip))
                text += "\n" + tooltip;
            if (entry.ValueType.IsEnum)
            {
                string enumTooltip = ConfigLocalization.EnumText(config, entry.ValueType, current, true);
                if (!string.IsNullOrEmpty(enumTooltip) && enumTooltip != tooltip)
                    text += "\n" + enumTooltip;
            }
            UICommon.TooltipMouseText(text);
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
        private bool dragging;
        private bool rejected;
        private object lastSubmitted;

        internal LiveSlider(NumericSpec spec, Type type, Func<double> read, Func<object, bool> apply)
        {
            this.spec = spec;
            this.type = type;
            this.read = read;
            this.apply = apply;
        }

        public override void LeftMouseDown(UIMouseEvent evt)
        {
            base.LeftMouseDown(evt);
            if (Main.drawingPlayerChat || PlayerInput.WritingText)
                return;
            dragging = true;
            rejected = false;
            lastSubmitted = null;
            Submit(evt.MousePosition.X, true);
        }

        public override void LeftMouseUp(UIMouseEvent evt)
        {
            Finish(evt.MousePosition.X);
            base.LeftMouseUp(evt);
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);
            if (!dragging)
                return;

            Main.LocalPlayer.mouseInterface = true;
            PlayerInput.LockVanillaMouseScroll("LiveModConfig/Slider");
            if (!Main.mouseLeft)
                Finish(Main.MouseScreen.X);
            else
                Submit(Main.MouseScreen.X, false);
        }

        private void Finish(float x)
        {
            if (!dragging)
                return;
            Submit(x, true);
            dragging = false;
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
            int width = Math.Max(1, (int)area.Width);
            int x = (int)area.X;
            int y = (int)(area.Y + area.Height / 2);
            var pixel = TextureAssets.MagicPixel.Value;
            spriteBatch.Draw(pixel, new Rectangle(x, y - 3, width, 6), new Color(12, 19, 32));
            spriteBatch.Draw(pixel, new Rectangle(x, y - 3, (int)(width * proportion), 6), new Color(72, 149, 225));
            spriteBatch.Draw(pixel, new Rectangle(x + (int)((width - 6) * proportion), y - 9, 6, 18), Color.LightGoldenrodYellow);
        }
    }
}
