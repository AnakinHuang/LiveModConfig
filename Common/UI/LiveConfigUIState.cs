using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.UI.Elements;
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

    // Use standard tML localization keys and explicit LabelKey / TooltipKey
    // constructor arguments without reflecting into internal localization methods.
    internal static string MemberText(ModConfig config, MemberInfo member, bool tooltip = false)
    {
        var attributeType = tooltip ? typeof(TooltipKeyAttribute) : typeof(LabelKeyAttribute);
        var attribute = member.GetCustomAttributesData().FirstOrDefault(a => a.AttributeType == attributeType);
        string key = attribute?.ConstructorArguments.Count > 0
            ? attribute.ConstructorArguments[0].Value as string : null;
        if (!string.IsNullOrEmpty(key))
            key = key.TrimStart('$');
        else
            key = $"Mods.{config.Mod.Name}.Configs.{member.DeclaringType?.Name}.{member.Name}.{(tooltip ? "Tooltip" : "Label")}";

        if (Language.Exists(key))
        {
            string value = Language.GetTextValue(key);
            if (!string.IsNullOrWhiteSpace(value))
                return value;
        }
        return tooltip ? string.Empty : member.Name;
    }

    internal static string Short(string value, int max) =>
        value.Length <= max ? value : value.Substring(0, max - 1) + "…";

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

        var list = AddList(0, 46, 166, -78, 0);
        entries = AddList(190, 78, -210, -110, 1);

        title = new UIText(L("ChooseConfig"), 0.8f);
        title.Left.Set(190, 0);
        title.Top.Set(48, 0);
        panel.Append(title);

        status = new UIText(L("Ready"), 0.75f);
        status.Left.Set(4, 0);
        status.Top.Set(-22, 1);
        panel.Append(status);

        foreach (ConfigDescriptor descriptor in configs.OrderBy(c => c.Config.Mod.DisplayName)
                     .ThenBy(c => c.Config.Name))
        {
            string caption = descriptor.Config.Mod.DisplayName + "\n" + descriptor.Config.DisplayName.Value;
            var button = new ConfigButton(caption, descriptor, () => Select(descriptor));
            list.Add(button);
        }

        if (configs.Count > 0)
            Select(configs[0]);
        else
            SetStatus("Empty");
    }

    private UIList AddList(float left, float top, float width, float height, float widthPercent)
    {
        var list = new UIList { ListPadding = 4 };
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
        title.SetText(Short(descriptor.Config.DisplayName.Value, 34));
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
    }

    private sealed class ConfigButton : UITextPanel<string>
    {
        private readonly string fullCaption;

        internal ConfigButton(string caption, ConfigDescriptor descriptor, Action selected)
            : base(Short(descriptor.Config.Mod.DisplayName, 22) + "\n" +
                   Short(descriptor.Config.DisplayName.Value, 22), 0.67f)
        {
            fullCaption = caption;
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
