using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.UI.Elements;
using Terraria.GameContent;
using Terraria.GameInput;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;
using Terraria.ModLoader.UI;
using Terraria.UI;
using LiveModConfig.Common.Discovery;

namespace LiveModConfig.Common.UI;

internal sealed class LiveConfigUIState : UIState
{
    private readonly Mod owner;
    private readonly IReadOnlyList<ConfigDescriptor> configs;
    private readonly Action close;
    private UIPanel panel;
    private UIList entries;
    private UIText title;
    private UIText status;

    internal LiveConfigUIState(Mod owner, IReadOnlyList<ConfigDescriptor> configs, Action close)
    {
        this.owner = owner;
        this.configs = configs;
        this.close = close;
    }

    internal static string L(string key) => Language.GetTextValue("Mods.LiveModConfig.UI." + key);

    internal static string Fit(string value, float pixels, float scale)
    {
        if (string.IsNullOrEmpty(value) || pixels <= 0)
            return string.Empty;
        var font = FontAssets.MouseText.Value;
        if (font.MeasureString(value).X * scale <= pixels)
            return value;
        const string suffix = "…";
        if (font.MeasureString(suffix).X * scale > pixels)
            return string.Empty;
        int length = value.Length;
        while (length > 0)
        {
            length--;
            // Avoid splitting surrogate pairs in localized names.
            if (length > 0 && char.IsHighSurrogate(value[length - 1]))
                length--;
            string candidate = value.Substring(0, length) + suffix;
            if (font.MeasureString(candidate).X * scale <= pixels)
                return candidate;
        }
        return suffix;
    }

    private string selectedTitle = "";

    public override void OnInitialize()
    {
        panel = new UIPanel
        {
            BackgroundColor = new Color(23, 34, 56, 232),
            BorderColor = new Color(190, 155, 75),
            HAlign = 0.97f,
            VAlign = 0.5f
        };
        panel.SetPadding(8);
        panel.Width.Set(620, 0);
        panel.MaxWidth.Set(-24, 1);
        panel.Height.Set(500, 0);
        panel.MaxHeight.Set(-40, 1);
        Append(panel);

        var heading = new UIText(L("Title"), 1f);
        heading.Left.Set(4, 0);
        heading.Top.Set(4, 0);
        panel.Append(heading);

        var dismiss = new UITextPanel<string>("×", 1f);
        dismiss.Width.Set(32, 0);
        dismiss.Height.Set(30, 0);
        dismiss.HAlign = 1f;
        dismiss.OnLeftClick += (_, _) => close();
        panel.Append(dismiss);

        var list = AddList(0, 46, 186, -78, 0);
        entries = AddList(210, 78, -230, -110, 1);

        title = new UIText(L("ChooseConfig"), 0.8f);
        title.Left.Set(210, 0);
        title.Top.Set(48, 0);
        panel.Append(title);

        status = new UIText(L("Ready"), 0.75f);
        status.Left.Set(4, 0);
        status.Top.Set(-22, 1);
        panel.Append(status);

        // Stable ordering independent of translation/culture: mod internal name
        // A–Z, then client before server, then config internal name.
        var ordered = configs.OrderBy(c => c.Config.Mod.Name, StringComparer.OrdinalIgnoreCase)
            .ThenBy(c => c.Config.Mod.Name, StringComparer.Ordinal)
            .ThenBy(c => c.Config.Mode == ConfigScope.ClientSide ? 0 : 1)
            .ThenBy(c => c.Config.Name, StringComparer.OrdinalIgnoreCase)
            .ThenBy(c => c.Config.Name, StringComparer.Ordinal)
            .ToList();

        foreach (ConfigDescriptor descriptor in ordered)
            list.Add(new ConfigButton(descriptor, () => Select(descriptor)));

        if (ordered.Count > 0)
            Select(ordered[0]);
        else
            SetStatus("Empty");
    }

    private UIList AddList(float left, float top, float width, float height, float widthPercent)
    {
        // UIList otherwise sorts again using UIElement.CompareTo (default 0).
        // Preserve the insertion order of the already sorted descriptors and rows.
        var list = new UIList { ListPadding = 4, ManualSortMethod = _ => { } };
        list.Left.Set(left, 0);
        list.Top.Set(top, 0);
        list.Width.Set(width, widthPercent);
        list.Height.Set(height, 1);
        panel.Append(list);

        var scroll = new UIScrollbar();
        scroll.Left.Set(left + width + 4, widthPercent);
        scroll.Top.Set(top, 0);
        scroll.Height.Set(height, 1);
        panel.Append(scroll);
        list.SetScrollbar(scroll);
        return list;
    }

    private void Select(ConfigDescriptor descriptor)
    {
        entries.Clear();
        selectedTitle = descriptor.Config.Mod.DisplayName + " / " + descriptor.Config.DisplayName.Value;
        title.SetText(Fit(selectedTitle, Math.Max(0, panel.GetInnerDimensions().Width - 230), 0.8f));
        foreach (ConfigEntry entry in descriptor.Entries)
        {
            try
            {
                entries.Add(new ConfigRow(owner, descriptor.Config, entry, SetStatus));
            }
            catch (Exception ex)
            {
                owner.Logger.Warn($"Live Mod Config skipped UI row {descriptor.Config.FullName}/{entry.Member.Name}: {ex.GetType().Name}");
            }
        }
        SetStatus("Ready");
    }

    private void SetStatus(string key) => status.SetText(L(key));

    public override void Update(GameTime gameTime)
    {
        if (panel != null && panel.ContainsPoint(Main.MouseScreen))
        {
            Main.LocalPlayer.mouseInterface = true;
            PlayerInput.LockVanillaMouseScroll("LiveModConfig");
        }
        base.Update(gameTime);
        if (title != null && !string.IsNullOrEmpty(selectedTitle))
        {
            float width = Math.Max(0, panel.GetInnerDimensions().Width - 230);
            if (width != lastTitleWidth)
            {
                title.SetText(Fit(selectedTitle, width, 0.8f));
                lastTitleWidth = width;
            }
        }
    }

    private float lastTitleWidth = -1;

    private sealed class ConfigButton : UITextPanel<string>
    {
        private readonly string fullCaption;

        internal ConfigButton(ConfigDescriptor descriptor, Action selected)
            : base(Fit(descriptor.Config.Mod.DisplayName, 174, 0.67f) + "\n" +
                   Fit(L(descriptor.Config.Mode == ConfigScope.ClientSide ? "ClientScope" : "ServerScope")
                       + " · " + descriptor.Config.DisplayName.Value, 174, 0.67f), 0.67f)
        {
            fullCaption = descriptor.Config.Mod.DisplayName + "\n" +
                L(descriptor.Config.Mode == ConfigScope.ClientSide ? "ClientScope" : "ServerScope")
                + " · " + descriptor.Config.DisplayName.Value;
            Width.Set(0, 1);
            Height.Set(50, 0);
            SetPadding(3);
            OnLeftClick += (_, _) => selected();
        }

        protected override void DrawSelf(Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch)
        {
            base.DrawSelf(spriteBatch);
            if (IsMouseHovering)
                UICommon.TooltipMouseText(fullCaption);
        }
    }
}
