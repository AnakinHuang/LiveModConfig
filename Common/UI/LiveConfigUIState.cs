using System;
using AnakinsQoL.Internal;
using System.Collections.Generic;
using System.Linq;
using LiveModConfig.Common.Discovery;
using LiveModConfig.Common.Diagnostics;
using LiveModConfig.Common.Editing;
using LiveModConfig.Common.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.GameInput;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;
using Terraria.ModLoader.UI;
using Terraria.UI;

namespace LiveModConfig.Common.UI;

internal sealed class LiveConfigUIState : UIState
{
    private readonly Mod owner;
    private readonly IReadOnlyList<ConfigDescriptor> initialConfigs;
    private readonly Action close;
    private readonly Func<Vector2> mousePosition;
    private UIPanel panel;
    private UIList entries;
    private UIPanel configBackdrop;
    private Color pageColor = Color.Transparent;
    private UIList modList;
    private UIScrollbar modScroll, entryScroll;
    private SafetyFilterButton sidebarButton;
    private string revealMod;
    private IReadOnlyList<ConfigDescriptor> ordered;
    private readonly Dictionary<(string ConfigName, ConfigEntry Entry), string> searchIndex = new();
    private ConfigDescriptor selected;
    private ReadOnlyPanelRegistry.Panel selectedPanel;
    private readonly List<ReadOnlyPanelRow> panelRows = new();
    private string[][] lastPanelRows;
    private long lastPanelPoll;
    private bool panelRefreshNeeded;
    private string query = "";
    private bool refreshNeeded;
    private bool rowsRefreshNeeded;
    private UIAutoScaleTextTextPanel<string> favoritePage;
    private SafetyFilterButton safetyButton;
    private SafetyFilterButton resetDefaultsButton;
    private ConfigDescriptor resetTarget;
    private long resetDeadline;
    private bool resetRelaxed;
    private int lastResetButtonState = -1;
    private bool discoveredRelaxed;
    private bool discoveredHost;
    private int discoveredSeriesPermissions;
    private bool discoveredOwnSettings;
    private string discoveredCulture;
    private UIAutoScaleTextTextPanel<string> resetLayout;
    private int lastSafetyButtonState = -1;
    private UIText title;
    private UIText status;
    private readonly WindowLayout layout;
    private UIText opacityLabel;
    private UIAutoScaleTextTextPanel<string> lockButton;
    private UIAutoScaleTextTextPanel<string> heading;
    private ResizeGrip grip;
    private bool mouseWasDown;
    private int gesture; // 0 idle, 1 move, 2 resize
    private Vector2 gestureMouse;
    private Rectangle gestureBounds;
    private string selectedTitle = "";
    private readonly Dictionary<ModConfig, MovementEditorScope> movementEditors = new(ReferenceEqualityComparer.Instance);
    internal MovementEditorScope MovementEditor(ModConfig config) => movementEditors.GetValueOrDefault(config);

    private void RefreshMovementEditors()
    {
        foreach (var pair in movementEditors)
        {
            if (!layout.ShowFavorites && (selected?.Config != pair.Key || selectedPanel != null)) continue;
            if (!pair.Value.Refresh()) continue;
            if (resetTarget?.Config == pair.Key)
            {
                resetTarget = null;
                if (statusKey == "ConfirmDefaults") SetStatus("Ready");
            }
            if (!layout.ShowFavorites)
            {
                selectedTitle = PageTitle();
                lastTitleWidth = -1;
            }
        }
    }

    private string PageTitle()
    {
        if (layout.ShowFavorites) return L("Favorites");
        if (selected == null) return L("ChooseConfig");
        var config = selected.Config;
        string preset = MovementEditor(config)?.Caption;
        string prefix = string.IsNullOrWhiteSpace(preset) ? "" : L("EditingPreset") + " " + preset + " / ";
        return prefix + RichConfigText.Normalize(config.Mod.DisplayName) + " / " + RichConfigText.Normalize(config.DisplayName.Value);
    }
    private string statusKey = "Ready";
    private float lastTitleWidth = -1;
    internal Vector2 PointerPosition => mousePosition();
    internal NumericInput FocusedInput { get; private set; }
    internal bool PointerOwned => gesture != 0 || panel?.ContainsPoint(mousePosition()) == true;
    internal void FocusInput(NumericInput input)
    {
        if (ReferenceEquals(FocusedInput, input))
            return;
        if (FocusedInput != null &&
            ReferenceEquals(Main.CurrentInputTextTakerOverride, FocusedInput))
            Main.CurrentInputTextTakerOverride = null;
        FocusedInput = input;
        if (input != null)
        {
            Main.CurrentInputTextTakerOverride = input;
            PlayerInput.WritingText = true;
            Main.chatRelease = false;
        }
    }

    internal bool CanHandleEscape => FocusedInput != null || LiveModConfigClientConfig.Settings.EscapeClosesWindow;

    internal void HandleEscape()
    {
        if (FocusedInput != null)
        {
            FocusInput(null);
            Main.inputTextEscape = false;
            Main.clrInput();
        }
        else
            close();
    }
    internal float BackgroundOpacity => layout.Opacity / 100f;
    internal bool AllowUnverifiedCustomEditors =>
        LiveModConfigClientConfig.Relaxed;
    internal void Persist()
    {
        FocusInput(null);
        EndGesture();
        layout.Save(owner);
    }

    internal LiveConfigUIState(Mod owner, IReadOnlyList<ConfigDescriptor> configs,
        WindowLayout layout, Action close, Func<Vector2> mousePosition)
    {
        this.owner = owner;
        initialConfigs = configs;
        this.layout = layout;
        this.close = close;
        this.mousePosition = mousePosition;
        discoveredRelaxed = AllowUnverifiedCustomEditors;
        discoveredHost = ConfigAccess.CanChangeSafetyFilter();
        discoveredSeriesPermissions = ConfigAccess.SeriesPermissionMask();
        discoveredOwnSettings = LiveModConfigClientConfig.Settings.ShowOwnSettings;
        discoveredCulture = Language.ActiveCulture.Name;
    }

    internal static string L(string key) => Language.GetTextValue("Mods.LiveModConfig.UI." + key);

    internal static string Fit(string value, float pixels, float scale)
    {
        if (string.IsNullOrEmpty(value) || pixels <= 0)
            return string.Empty;
        var font = FontAssets.MouseText.Value;
        if (font.MeasureString(value).X * scale <= pixels)
            return value;
        const string suffix = "...";
        if (font.MeasureString(suffix).X * scale > pixels)
            return string.Empty;
        // Binary search rather than measuring every possible prefix.
        // Never split a UTF-16 surrogate pair in the displayed result.
        int lo = 0, hi = value.Length;
        while (lo < hi)
        {
            int mid = lo + (hi - lo + 1) / 2;
            if (font.MeasureString(value.Substring(0, mid) + suffix).X * scale <= pixels)
                lo = mid;
            else
                hi = mid - 1;
        }
        if (lo > 0 && lo < value.Length && char.IsHighSurrogate(value[lo - 1]))
            lo--;
        return value.Substring(0, lo) + suffix;
    }

    public override void OnInitialize()
    {
        panel = new UIPanel
        {
            BorderColor = new Color(190, 155, 75)
        };
        panel.SetPadding(8);
        Append(panel);
        ApplyLayout();

        // Only the title bar starts a move. Close and toolbar controls are separate.
        heading = new UIAutoScaleTextTextPanel<string>(RichConfigText.Normalize(owner.DisplayName), 1f) { TextColor = new Color(131, 185, 245) };
        heading.SetPadding(3);
        heading.Width.Set(-42, 1);
        heading.Height.Set(30, 0);
        heading.OnLeftMouseDown += (evt, _) => StartGesture(1, evt.MousePosition);
        heading.OnLeftMouseUp += (evt, _) => FinishGesture(evt.MousePosition);
        panel.Append(heading);

        var dismiss = new UIAutoScaleTextTextPanel<string>("X", 1f);
        dismiss.Width.Set(32, 0);
        dismiss.Height.Set(30, 0);
        dismiss.HAlign = 1f;
        dismiss.OnLeftClick += (_, _) => close();
        panel.Append(dismiss);

        ToolButton("-", 0, 28, () => ChangeOpacity(-5));
        opacityLabel = new UIText("", 0.75f) { IgnoresMouseInteraction = true };
        opacityLabel.Left.Set(36, 0);
        opacityLabel.Top.Set(41, 0);
        panel.Append(opacityLabel);
        ToolButton("+", 178, 28, () => ChangeOpacity(5));
        lockButton = ToolButton("", 0, 100, () =>
        {
            layout.Locked = !layout.Locked;
            EndGesture();
            UpdateToolbar();
            layout.Save(owner);
        });
        lockButton.Left.Set(-216, 1);
        resetLayout = ToolButton(L("ResetLayout"), 0, 108, () =>
        {
            gesture = 0;
            layout.Reset();
            ArrangeSidebar();
            ApplyLayout();
            UpdateToolbar();
            layout.Save(owner);
        });
        resetLayout.Left.Set(-108, 1);
        UpdateToolbar();
        mouseWasDown = Mouse.GetState().LeftButton == ButtonState.Pressed;

        grip = new ResizeGrip(() => layout.Locked, () => gesture == 2);
        grip.Width.Set(26, 0);
        grip.Height.Set(24, 0);
        grip.HAlign = 1f;
        grip.VAlign = 1f;
        grip.OnLeftMouseDown += (evt, _) => StartGesture(2, evt.MousePosition);
        grip.OnLeftMouseUp += (evt, _) => FinishGesture(evt.MousePosition);

        var search = new NumericInput(this, () => string.IsNullOrEmpty(query) ? L("SearchPlaceholder") : query,
            null, SetStatus, textSubmit: _ => true, initialDraft: () => query,
            changed: SetQuery, hintKey: "SearchHint", maxLength: 120);
        search.HAlign = 0;
        sidebarButton = new SafetyFilterButton(() => L(layout.ModListCollapsed ? "ShowModList" : "HideModList"));
        sidebarButton.Top.Set(69, 0);
        sidebarButton.Width.Set(32, 0);
        sidebarButton.Height.Set(26, 0);
        sidebarButton.SetPadding(2);
        sidebarButton.OnLeftClick += (_, _) =>
        {
            FocusInput(null);
            layout.ModListCollapsed = !layout.ModListCollapsed;
            ArrangeSidebar();
            layout.Save(owner);
        };
        panel.Append(sidebarButton);
        search.Left.Set(38, 0);
        search.Top.Set(69, 0);
        search.Width.Set(-76, 1);
        search.Height.Set(26, 0);
        panel.Append(search);

        var clear = new ClearSearchButton();
        clear.SetPadding(2);
        clear.HAlign = 1;
        clear.Top.Set(69, 0);
        clear.Width.Set(32, 0);
        clear.Height.Set(26, 0);
        clear.OnLeftClick += (_, _) => { FocusInput(null); SetQuery(""); };
        panel.Append(clear);

        // One fixed sidebar control, separate from favorites and search results.
        // Guests see the effective safe state but cannot change the preference.
        safetyButton = new SafetyFilterButton(
            () => L(!ConfigAccess.CanChangeSafetyFilter() ? "SafetyFilterLockedHint" : "SafetyFilterHint"),
            showRiskWarning: true);
        safetyButton.Top.Set(104, 0);
        safetyButton.Width.Set(186, 0);
        safetyButton.Height.Set(34, 0);
        safetyButton.SetPadding(3);
        safetyButton.OnLeftClick += (_, _) =>
        {
            if (!LiveConfigUISystem.CanInteract(FocusedInput) || !ConfigAccess.CanChangeSafetyFilter())
            {
                DebugLog.Edit("SafeMode", "ReadOnly");
                return;
            }
            FocusInput(null);
            try
            {
                if (!LiveModConfigClientConfig.ToggleSafety())
                    SetStatus("SaveFailed");
                else
                    DebugLog.Event("SafetyTitle", "SafeMode", AllowUnverifiedCustomEditors ? "SafetyFilterOff" : "SafetyFilterOn");
            }
            catch (Exception ex)
            {
                owner.Logger.Warn($"Live Mod Config safety preference save failed: {ex.GetType().Name}");
                SetStatus("SaveFailed");
            }
            // Rediscover on the next UI update, not during a mouse callback.
        };
        panel.Append(safetyButton);
        UpdateSafetyButton();

        modList = AddList(0, 144, 186, -176, 0);
        configBackdrop = new UIPanel
        {
            IgnoresMouseInteraction = true,
            BackgroundColor = Color.Transparent,
            BorderColor = Color.Transparent
        };
        configBackdrop.SetPadding(0);
        configBackdrop.Left.Set(206, 0);
        configBackdrop.Top.Set(132, 0);
        configBackdrop.Width.Set(-222, 1);
        configBackdrop.Height.Set(-160, 1);
        panel.Append(configBackdrop);
        entries = AddList(210, 136, -230, -168, 1);
        panel.Append(grip);

        title = new UIText(L("ChooseConfig"), 0.8f);
        title.Left.Set(210, 0);
        title.Top.Set(106, 0);
        panel.Append(title);

        resetDefaultsButton = new SafetyFilterButton(() => L("RestoreDefaultsHint"));
        resetDefaultsButton.HAlign = 1f;
        resetDefaultsButton.Top.Set(101, 0);
        resetDefaultsButton.Width.Set(116, 0);
        resetDefaultsButton.Height.Set(30, 0);
        resetDefaultsButton.SetPadding(2);
        resetDefaultsButton.OnLeftClick += (_, _) => RestoreDefaultsClick();
        panel.Append(resetDefaultsButton);

        status = new UIText(L("Ready"), 0.75f);
        status.Left.Set(4, 0);
        status.Top.Set(-22, 1);
        panel.Append(status);

        ArrangeSidebar();
        IndexConfigs(initialConfigs);
        RebuildSearch();
        UpdateRestoreDefaultsButton();
    }

    private void IndexConfigs(IReadOnlyList<ConfigDescriptor> configs)
    {
        searchIndex.Clear();
        // Stable ordering independent of translation/culture: mod internal name
        // Eligible series owners first, then A-Z, client before server, config name.
        ordered = configs.OrderBy(c => LmcPolicy.OwnerOrder(c.Config.Mod.Name))
            .ThenBy(c => c.Config.Mod.Name, StringComparer.OrdinalIgnoreCase)
            .ThenBy(c => c.Config.Mod.Name, StringComparer.Ordinal)
            .ThenBy(c => c.Config.Mode == ConfigScope.ClientSide ? 0 : 1)
            .ThenBy(c => c.Config.Name, StringComparer.OrdinalIgnoreCase)
            .ThenBy(c => c.Config.Name, StringComparer.Ordinal)
            .ToList();

        movementEditors.Clear();
        catalogSearch.Clear();
        foreach (ConfigDescriptor page in ordered)
        {
            if (page.Config.Mod.Name != "MovementSpeedLimiter") continue;
            var editor = page.Entries.FirstOrDefault(e => SeriesConfigControls.IsMovementEditor(page.Config, e));
            if (editor != null) movementEditors[page.Config] = new MovementEditorScope(page, editor);
        }

        selected = ordered.FirstOrDefault(c => c.Config.FullName == layout.SelectedConfig) ?? ordered.FirstOrDefault();
    }

    private void UpdateSafetyButton()
    {
        bool canChange = ConfigAccess.CanChangeSafetyFilter();
        bool relaxed = AllowUnverifiedCustomEditors;
        int buttonState = !canChange ? 0 : relaxed ? 2 : 1;
        if (buttonState == lastSafetyButtonState)
            return;
        lastSafetyButtonState = buttonState;
        safetyButton.SetText(Fit(L(relaxed ? "SafetyFilterOff" : "SafetyFilterOn"), 176, 0.78f));
        safetyButton.BackgroundColor = !canChange ? new Color(42, 48, 60) :
            relaxed ? new Color(116, 46, 53) : new Color(48, 67, 103);
    }

    private void RefreshSafetyDiscovery()
    {
        bool relaxed = AllowUnverifiedCustomEditors;
        bool host = ConfigAccess.CanChangeSafetyFilter();
        bool ownSettings = LiveModConfigClientConfig.Settings.ShowOwnSettings;
        int seriesPermissions = ConfigAccess.SeriesPermissionMask();
        string culture = Language.ActiveCulture.Name;
        bool languageChanged = discoveredCulture != culture;
        bool samePolicy = LmcPolicy.SameDiscoveryContext(discoveredRelaxed, discoveredHost, discoveredOwnSettings,
            relaxed, host, ownSettings) && discoveredSeriesPermissions == seriesPermissions;
        if (samePolicy && !languageChanged)
            return;

        FocusInput(null);
        discoveredRelaxed = relaxed;
        discoveredHost = host;
        discoveredSeriesPermissions = seriesPermissions;
        discoveredOwnSettings = ownSettings;
        resetTarget = null;
        string previousConfig = selected?.Config.FullName;
        var previousPanel = samePolicy ? selectedPanel : null;
        selectedPanel = null;
        discoveredCulture = culture;
        if (languageChanged)
        {
            heading.SetText(RichConfigText.Normalize(owner.DisplayName));
            resetLayout.SetText(L("ResetLayout"));
            lastSafetyButtonState = lastResetButtonState = -1;
            UpdateToolbar();
            UpdateSafetyButton();
            TooltipText.Clear();
        }
        bool success = ConfigDiscovery.TryCollect(owner, out List<ConfigDescriptor> configs, relaxed);
        // If discovery fails, clear stale rows rather than retaining
        // unverified rows after a return to safe mode.
        IndexConfigs(success ? configs : Array.Empty<ConfigDescriptor>());
        if (languageChanged && samePolicy && previousConfig != null)
        {
            selected = ordered.FirstOrDefault(c => c.Config.FullName == previousConfig) ?? selected;
            if (selected?.Config.FullName == previousConfig && previousPanel != null)
                selectedPanel = ReadOnlyPanelRegistry.ForConfig(selected.Config).FirstOrDefault(p =>
                    ReferenceEquals(p.Owner, previousPanel.Owner) && p.Id == previousPanel.Id);
        }
        RebuildSearch();
        if (!success)
            SetStatus("SaveFailed");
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
        if (widthPercent == 0) modScroll = scroll;
        else entryScroll = scroll;
        return list;
    }

    // Both lists have the same right edge in either layout. Keep the safety
    // switch and the search field reachable while editing in a narrow window.
    private void ArrangeSidebar()
    {
        bool folded = layout.ModListCollapsed;
        sidebarButton.SetText(folded ? ">" : "<");
        if (folded && modList.Parent != null)
        {
            modList.Remove();
            modScroll.Remove();
        }
        else if (!folded && modList.Parent == null)
        {
            panel.Append(modList);
            panel.Append(modScroll);
        }
        // In compact mode the first row also sits below the taller safety button.
        int top = folded ? 144 : 136;
        configBackdrop.Top.Set(top - 4, 0);
        configBackdrop.Height.Set(-top - 24, 1);
        configBackdrop.Left.Set(folded ? 0 : 206, 0);
        configBackdrop.Width.Set(folded ? -16 : -222, 1);
        entries.Top.Set(top, 0);
        entries.Height.Set(-top - 32, 1);
        entryScroll.Top.Set(top, 0);
        entryScroll.Height.Set(-top - 32, 1);
        entries.Left.Set(folded ? 4 : 210, 0);
        entries.Width.Set(folded ? -24 : -230, 1);
        panel.Recalculate();
        if (layout.ShowFavorites) rowsRefreshNeeded = true;
    }

    private void ToggleModFavorite(string name)
    {
        FocusInput(null);
        if (!layout.FavoriteMods.Remove(name))
        {
            layout.FavoriteMods.Add(name);
            revealMod = name;
        }
        layout.Save(owner);
        refreshNeeded = true;
    }

    internal static string FavoriteKey(ModConfig config, ConfigEntry entry) =>
        config.FullName + "/" + entry.Member.DeclaringType?.FullName + "/" + entry.Member.Name;

    internal bool IsFavorite(string key) => layout.Favorites.Contains(key);

    private bool IsFavorite(ModConfig config, ConfigEntry entry) =>
        IsFavorite(FavoriteKey(config, entry));

    internal void ToggleFavorite(string key)
    {
        FocusInput(null);
        if (!layout.Favorites.Remove(key))
            layout.Favorites.Add(key);
        layout.Save(owner);
        if (layout.ShowFavorites)
            rowsRefreshNeeded = true; // do not remove a row inside its mouse event
    }

    private void SetQuery(string value)
    {
        if (query == value)
            return;
        query = value;
        selectedPanel = null;
        if (string.IsNullOrWhiteSpace(query))
            selected = ordered.FirstOrDefault(c => c.Config.FullName == layout.SelectedConfig) ?? selected;
        refreshNeeded = true;
    }

    private readonly Dictionary<(string, ConfigEntry), string[]> catalogSearch = new();
    private readonly Dictionary<(string, ConfigEntry), int> catalogHits = new();
    internal int CatalogHit(ModConfig config, ConfigEntry entry) => catalogHits.GetValueOrDefault((config.FullName, entry), -1);

    private bool Matches(ModConfig config, ConfigEntry entry, string[] terms)
    {
        if (terms.Length == 0) return true;
        var key = (config.FullName, entry);
        // Opening an unfiltered window does not have to localize the whole
        // mod pack. Cache strings only while this discovery snapshot is valid.
        if (!searchIndex.TryGetValue(key, out string value))
        {
            value = config.Mod.Name + " " + LmcPolicy.Aliases(config.Mod.Name) + " " + config.Name + " " + entry.Member.Name;
            try
            {
                value += " " + ConfigLocalization.PlainDisplay(config.Mod.DisplayName) +
                    " " + ConfigLocalization.PlainDisplay(config.DisplayName.Value) +
                    " " + ConfigLocalization.Text(config, entry.Member) +
                    " " + ConfigLocalization.PlainDisplay(ConfigLocalization.Text(config, entry.Member, true)) +
                    " " + ConfigLocalization.PlainDisplay(entry.Section);
            }
            catch (Exception) { /* Internal names remain searchable. */ }
            searchIndex[key] = value;
            var rows = ScalarEditorRegistry.TooltipCatalog(config.Mod, config, entry.Member.Name);
            if (rows != null)
            {
                for (int i = 0; i < rows.Length; i++)
                    if (TooltipCatalogPage.TryIdentity(rows[i], out ulong id, out _))
                    {
                        string name = ReviewedHudCopies.SearchName(id);
                        rows[i] += " " + name + " " + LmcPolicy.Aliases(name);
                    }
                catalogSearch[key] = rows;
            }
        }
        foreach (string term in terms)
        {
            if (value.Contains(term, StringComparison.OrdinalIgnoreCase)) continue;
            if (!catalogSearch.TryGetValue(key, out var rows)) return false;
            int index = TooltipCatalogPage.FindRow(value, rows, terms);
            if (index < 0) return false;
            catalogHits[key] = index;
            return true;
        }
        return true;
    }

    private string[] SearchTerms() => query.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);

    private static bool MatchesPanel(ModConfig config, ReadOnlyPanelRegistry.Panel panel, string[] terms)
    {
        if (terms.Length == 0)
            return true;
        string text = config.Mod.Name + " " + LmcPolicy.Aliases(config.Mod.Name) + " " + ConfigLocalization.PlainDisplay(config.Mod.DisplayName) + " " + config.Name + " " + panel.Id + " " + ConfigLocalization.PlainDisplay(panel.Title);
        return terms.All(term => text.Contains(term, StringComparison.OrdinalIgnoreCase));
    }

    private void RebuildSearch()
    {
        refreshNeeded = false;
        rowsRefreshNeeded = false;
        catalogHits.Clear();
        string[] terms = SearchTerms();
        var visible = ordered.Where(c => ConfigAccess.CanEdit(c.Config) &&
            (c.Entries.Any(entry => Matches(c.Config, entry, terms)) ||
             ReadOnlyPanelRegistry.ForConfig(c.Config).Any(p => MatchesPanel(c.Config, p, terms))));
        // Stable partition after filtering. Preserve the existing series and
        // client/server order within both groups and leave setting favorites alone.
        var pages = LmcPolicy.PinnedFirst(visible, c => c.Config.Mod.Name, layout.FavoriteMods);

        modList.Clear();
        var buttons = new List<UIElement>();
        favoritePage = new UIAutoScaleTextTextPanel<string>(L("Favorites"), 0.82f);
        favoritePage.Width.Set(0, 1);
        favoritePage.Height.Set(34, 0);
        favoritePage.SetPadding(3);
        favoritePage.BackgroundColor = layout.ShowFavorites ? new Color(116, 89, 40) : new Color(48, 67, 103);
        favoritePage.OnLeftClick += (_, _) =>
        {
            FocusInput(null);
            layout.ShowFavorites = true;
            selectedPanel = null;
            UpdateFavoritesButton();
            rowsRefreshNeeded = true;
        };
        buttons.Add(favoritePage);

        if (!pages.Any(c => ReferenceEquals(c, selected)))
        {
            selectedPanel = null;
            selected = pages.FirstOrDefault(c => c.Config.FullName == layout.SelectedConfig) ?? pages.FirstOrDefault();
        }

        foreach (ConfigDescriptor descriptor in pages)
            buttons.Add(new ConfigButton(descriptor, () =>
            {
                FocusInput(null);
                layout.ShowFavorites = false;
                selected = descriptor;
                selectedPanel = null;
                layout.SelectedConfig = descriptor.Config.FullName;
                UpdateFavoritesButton();
                rowsRefreshNeeded = true;
            }, () => !layout.ShowFavorites && ReferenceEquals(selected, descriptor),
                AllowUnverifiedCustomEditors, this));

        modList.AddRange(buttons);
        if (revealMod != null)
        {
            modList.Goto(item => item is ConfigButton button && button.Descriptor.Config.Mod.Name == revealMod);
            revealMod = null;
        }
        else if (!layout.ShowFavorites && selected != null)
            modList.Goto(item => item is ConfigButton button && ReferenceEquals(button.Descriptor, selected));
        else
            modList.Goto(item => item == favoritePage);
        RebuildRows(terms);
    }

    private void UpdateFavoritesButton() => favoritePage.BackgroundColor = layout.ShowFavorites ?
        new Color(116, 89, 40) : new Color(48, 67, 103);

    private void RebuildRows(string[] terms)
    {
        resetTarget = null;
        rowsRefreshNeeded = false;
        pageColor = !layout.ShowFavorites && selected != null && selectedPanel == null
            ? ConfigPresentation.PageColor(selected.Config) ?? Color.Transparent : Color.Transparent;
        configBackdrop.BackgroundColor = pageColor * BackgroundOpacity;
        if (!layout.ShowFavorites && selected != null && selectedPanel != null &&
            ConfigAccess.CanEdit(selected.Config) && ReadOnlyPanelRegistry.ForConfig(selected.Config).Contains(selectedPanel))
        {
            selectedTitle = ConfigLocalization.PlainDisplay(selectedPanel.Title);
            title.SetText(RichConfigText.Fit(selectedTitle, ConfigTitleWidth(), 0.8f));
            lastPanelRows = null;
            panelRefreshNeeded = true;
            PollPanel();
            return;
        }
        selectedPanel = null;
        panelRows.Clear();
        lastPanelRows = null;
        entries.Clear();
        var rows = new List<UIElement>();
        RefreshMovementEditors();
        selectedTitle = PageTitle();
        title.SetText(RichConfigText.Fit(selectedTitle, ConfigTitleWidth(), 0.8f));

        if (layout.ShowFavorites)
        {
            foreach (ConfigDescriptor descriptor in ordered)
            {
                if (!ConfigAccess.CanEdit(descriptor.Config))
                    continue;
                var group = descriptor.Entries.Where(entry => IsFavorite(descriptor.Config, entry) && Matches(descriptor.Config, entry, terms)).ToList();
                if (group.Count == 0)
                    continue;
                int before = rows.Count;
                AddGroupedRows(rows, descriptor, group);
                if (rows.Count == before)
                    continue;
                var header = new UIText(RichConfigText.Fit(RichConfigText.Normalize(descriptor.Config.Mod.DisplayName) + " / " +
                    RichConfigText.Normalize(descriptor.Config.DisplayName.Value), Math.Max(0, entries.GetDimensions().Width), 0.75f), 0.75f);
                header.Height.Set(23, 0);
                header.Width.Set(0, 1);
                header.Top.Set(4, 0);
                var groupHeader = new UIElement();
                groupHeader.Width.Set(0, 1);
                groupHeader.Height.Set(27, 0);
                groupHeader.Append(header);
                rows.Insert(before, groupHeader);
            }
        }
        else if (selected != null && ConfigAccess.CanEdit(selected.Config))
        {
            foreach (var extension in ReadOnlyPanelRegistry.ForConfig(selected.Config))
                if (MatchesPanel(selected.Config, extension, terms))
                    rows.Add(PanelButton(ConfigLocalization.PlainDisplay(extension.Title), () =>
                    {
                        FocusInput(null);
                        selectedPanel = extension;
                        rowsRefreshNeeded = true;
                    }));
            AddGroupedRows(rows, selected, selected.Entries.Where(entry => Matches(selected.Config, entry, terms)));
        }

        if (rows.Count > 0)
        {
            entries.AddRange(rows);
            entries.Goto(_ => true);
        }
        SetStatus(rows.Count == 0 ? (layout.ShowFavorites ? "NoFavorites" : "NoMatches") : "Ready");
    }

    private UIAutoScaleTextTextPanel<string> PanelButton(string text, Action action)
    {
        var button = new UIAutoScaleTextTextPanel<string>(text, 0.85f)
        {
            BackgroundColor = new Color(65, 83, 108),
            BorderColor = new Color(190, 155, 75)
        };
        button.SetPadding(3);
        button.Width.Set(0, 1);
        button.Height.Set(30, 0);
        button.OnLeftClick += (_, _) => action();
        return button;
    }

    private void PollPanel()
    {
        if (selectedPanel == null) return;
        if (selected == null || layout.ShowFavorites || !ConfigAccess.CanEdit(selected.Config) ||
            !ReadOnlyPanelRegistry.ForConfig(selected.Config).Contains(selectedPanel))
        {
            selectedPanel = null;
            RebuildRows(SearchTerms());
            return;
        }
        long now = Environment.TickCount64;
        if (!panelRefreshNeeded && now - lastPanelPoll < 100)
            return;
        panelRefreshNeeded = false;
        lastPanelPoll = now;
        if (!ReadOnlyPanelRegistry.TryRead(owner, selectedPanel, out string[][] rows) || rows.Length == 0)
            rows = new[] { new[] { "lmc.status", "", L("PanelUnavailable"), "", "", "Unavailable" } };

        rows = ReadOnlyStatisticsLayout.GroupRows(rows);
        bool rebuild = lastPanelRows == null || lastPanelRows.Length != rows.Length;
        if (!rebuild)
            for (int i = 0; i < rows.Length; i++)
                if (rows[i][0] != lastPanelRows[i][0] || rows[i][1] != lastPanelRows[i][1])
                {
                    rebuild = true;
                    break;
                }

        if (rebuild)
        {
            entries.Clear();
            panelRows.Clear();
            var elements = new List<UIElement>
            {
                PanelButton(L("BackToSettings"), () =>
                {
                    selectedPanel = null;
                    rowsRefreshNeeded = true;
                })
            };
            string group = null;
            bool afterGroup = false;
            foreach (string[] row in rows)
            {
                if (row[1] != group)
                {
                    group = row[1];
                    if (!string.IsNullOrEmpty(group))
                    {
                        elements.Add(ReadOnlyStatisticsLayout.Section(new ReadOnlySection(group), afterGroup));
                    }
                }
                var element = new ReadOnlyPanelRow(this, selected.Config);
                panelRows.Add(element);
                elements.Add(element);
                afterGroup = true;
            }
            entries.AddRange(elements);
            entries.Goto(item => ReferenceEquals(item, elements[0]));
        }
        for (int i = 0; i < rows.Length; i++)
            panelRows[i].SetRow(rows[i]);
        lastPanelRows = rows;
        if (statusKey != "PanelReadOnly")
            SetStatus("PanelReadOnly");
    }

    private void AddGroupedRows(List<UIElement> rows, ConfigDescriptor descriptor, IEnumerable<ConfigEntry> visible)
    {
        string previous = null;
        foreach (ConfigEntry entry in visible)
        {
            int before = rows.Count;
            AddRow(rows, descriptor, entry);
            if (rows.Count == before)
                continue;
            if (!string.IsNullOrWhiteSpace(entry.Section) && entry.Section != previous)
                rows.Insert(before, new ConfigSectionHeader(entry.Section));
            previous = entry.Section;
        }
    }

    private void AddRow(List<UIElement> rows, ConfigDescriptor descriptor, ConfigEntry entry)
    {
        try
        {
            rows.Add(new ConfigRow(this, owner, descriptor, entry, SetStatus));
        }
        catch (Exception ex)
        {
            DebugLog.Event("EditTitle", descriptor.Config.FullName + "/" + entry.Member.Name, "MetadataError");
            owner.Logger.Warn($"Live Mod Config skipped UI row {descriptor.Config.FullName}/{entry.Member.Name}: {ex.GetType().Name}");
        }
    }

    private float ConfigTitleWidth() =>
        Math.Max(0, panel.GetInnerDimensions().Width - (layout.ShowFavorites || selectedPanel != null ? 230 : 350));

    private bool CanRestoreDefaults() =>
        !layout.ShowFavorites && selectedPanel == null && selected != null && selected.Entries.Count > 0 &&
        !refreshNeeded && !rowsRefreshNeeded && ConfigAccess.CanEdit(selected.Config) &&
        MovementEditor(selected.Config)?.Current != false;

    private void UpdateRestoreDefaultsButton()
    {
        bool allowed = CanRestoreDefaults();
        if (resetTarget != null && (!allowed || !ReferenceEquals(resetTarget, selected) ||
            resetRelaxed != AllowUnverifiedCustomEditors || Environment.TickCount64 >= resetDeadline ||
            !Main.hasFocus))
        {
            resetTarget = null;
            if (statusKey == "ConfirmDefaults")
                SetStatus("Ready");
        }

        // Favorites can span multiple configs; do not show a reset action there.
        // Detaching also removes hit testing and tooltip drawing.
        if (layout.ShowFavorites || selectedPanel != null)
        {
            if (resetDefaultsButton.Parent != null)
                resetDefaultsButton.Remove();
            lastResetButtonState = -1;
            return;
        }
        if (resetDefaultsButton.Parent == null)
            panel.Append(resetDefaultsButton);

        int buttonState = !allowed ? 0 : resetTarget != null ? 2 : 1;
        if (buttonState == lastResetButtonState)
            return;
        lastResetButtonState = buttonState;
        resetDefaultsButton.SetText(Fit(L(buttonState == 2 ? "ConfirmDefaultsButton" : "RestoreDefaults"), 108, 0.78f));
        resetDefaultsButton.BackgroundColor = buttonState == 0 ? new Color(42, 48, 60) :
            buttonState == 2 ? new Color(116, 89, 40) : new Color(48, 67, 103);
    }

    private void RestoreDefaultsClick()
    {
        if (!CanRestoreDefaults() || !LiveConfigUISystem.CanInteract(FocusedInput))
            return;

        FocusInput(null);
        bool relaxed = AllowUnverifiedCustomEditors;
        if (!ReferenceEquals(resetTarget, selected) || resetRelaxed != relaxed ||
            Environment.TickCount64 >= resetDeadline)
        {
            resetTarget = selected;
            resetRelaxed = relaxed;
            resetDeadline = Environment.TickCount64 + 5000;
            SetStatus("ConfirmDefaults");
            UpdateRestoreDefaultsButton();
            return;
        }

        resetTarget = null;
        ConfigEditor.TryRestoreDefaults(owner, selected, out string result, relaxed);
        SetStatus(result);
        UpdateRestoreDefaultsButton();
    }

    private void SetStatus(string key)
    {
        statusKey = key;
        status?.SetText(Fit(L(key), Math.Max(0, panel.GetInnerDimensions().Width - 36), 0.75f));
    }

    private UIAutoScaleTextTextPanel<string> ToolButton(string text, float left, float width, Action action)
    {
        UIAutoScaleTextTextPanel<string> button = text is "+" or "-"
            ? new StepButton(text == "+")
            : new UIAutoScaleTextTextPanel<string>(text, 0.75f);
        button.SetPadding(2);
        button.Left.Set(left, 0);
        button.Top.Set(35, 0);
        button.Width.Set(width, 0);
        button.Height.Set(26, 0);
        button.OnLeftClick += (_, _) => action();
        panel.Append(button);
        return button;
    }

    private void UpdateToolbar()
    {
        opacityLabel?.SetText(Fit(L("Opacity") + " " + layout.Opacity + "%", 136, 0.75f));
        lockButton?.SetText(L(layout.Locked ? "Unlock" : "Lock"));
    }

    private void ChangeOpacity(int delta)
    {
        layout.Opacity = Math.Clamp(layout.Opacity + delta, 10, 100);
        ApplyLayout();
        UpdateToolbar();
        layout.Save(owner);
    }

    private Vector2 ViewSize()
    {
        var area = GetDimensions();
        return new Vector2(area.Width > 0 ? area.Width : Main.screenWidth / Main.UIScale,
            area.Height > 0 ? area.Height : Main.screenHeight / Main.UIScale);
    }

    private void ApplyLayout()
    {
        Vector2 view = ViewSize();
        float maxW = Math.Max(1, Math.Min(1800, view.X - 16));
        float maxH = Math.Max(1, Math.Min(1400, view.Y - 16));
        float width = Math.Clamp(layout.Width, Math.Min(480, maxW), maxW);
        float height = Math.Clamp(layout.Height, Math.Min(320, maxH), maxH);
        float x = Math.Clamp(layout.X < 0 ? (view.X - width) / 2 : layout.X, 0, Math.Max(0, view.X - width));
        float y = Math.Clamp(layout.Y < 0 ? (view.Y - height) / 2 : layout.Y, 0, Math.Max(0, view.Y - height));
        panel.BackgroundColor = new Color(23, 34, 56) * BackgroundOpacity;
        if (configBackdrop != null)
            configBackdrop.BackgroundColor = pageColor * BackgroundOpacity;
        if (panel.Left.Pixels == x && panel.Top.Pixels == y &&
            panel.Width.Pixels == width && panel.Height.Pixels == height)
            return;
        panel.Left.Set(x, 0);
        panel.Top.Set(y, 0);
        panel.Width.Set(width, 0);
        panel.Height.Set(height, 0);
        panel.Recalculate();
        if (status != null)
            SetStatus(statusKey);
    }

    private void StartGesture(int kind, Vector2 mouse)
    {
        if (gesture != 0 || layout.Locked || !Main.hasFocus)
            return;
        FocusInput(null);
        gesture = kind;
        gestureMouse = mouse;
        gestureBounds = panel.GetDimensions().ToRectangle();
    }

    private void UpdateGesture(Vector2 mouse)
    {
        Vector2 delta = mouse - gestureMouse;
        if (gesture == 1)
        {
            layout.X = Math.Max(0, gestureBounds.X + delta.X);
            layout.Y = Math.Max(0, gestureBounds.Y + delta.Y);
        }
        else if (gesture == 2)
        {
            layout.X = gestureBounds.X;
            layout.Y = gestureBounds.Y;
            // Keep the top-left fixed whenever possible.
            Vector2 view = ViewSize();
            float maxW = Math.Max(1, Math.Min(1800, view.X - layout.X));
            float maxH = Math.Max(1, Math.Min(1400, view.Y - layout.Y));
            layout.Width = Math.Clamp(gestureBounds.Width + delta.X, Math.Min(480, maxW), maxW);
            layout.Height = Math.Clamp(gestureBounds.Height + delta.Y, Math.Min(320, maxH), maxH);
        }
        ApplyLayout();
    }

    private void FinishGesture(Vector2 mouse)
    {
        if (gesture == 0)
            return;
        if (Main.hasFocus)
            UpdateGesture(mouse);
        EndGesture();
    }

    private void EndGesture()
    {
        if (gesture == 0)
            return;
        gesture = 0;
        layout.X = panel.Left.Pixels;
        layout.Y = panel.Top.Pixels;
        layout.Width = panel.Width.Pixels;
        layout.Height = panel.Height.Pixels;
        layout.Save(owner);
    }

    public override void Update(GameTime gameTime)
    {
        ApplyLayout();
        UpdateSafetyButton();
        RefreshSafetyDiscovery();
        if (refreshNeeded)
            RebuildSearch();
        else if (rowsRefreshNeeded)
            RebuildRows(SearchTerms());
        RefreshMovementEditors();
        UpdateRestoreDefaultsButton();
        if (selectedPanel != null)
            PollPanel();
        if (FocusedInput != null && PlayerInput.ScrollWheelDeltaForUI != 0)
            FocusInput(null);

        // Use the physical mouse button for this overlay-only gesture.
        // Main.mouseLeft may be consumed by vanilla/another UI after input polling.
        bool down = Main.hasFocus && Mouse.GetState().LeftButton == ButtonState.Pressed;
        Vector2 mouse = mousePosition();
        if (down && !mouseWasDown && gesture == 0 && !layout.Locked)
        {
            if (grip.ContainsPoint(mouse))
                StartGesture(2, mouse);
            else if (heading.ContainsPoint(mouse))
                StartGesture(1, mouse);
        }

        if (gesture != 0)
        {
            Main.LocalPlayer.mouseInterface = true;
            PlayerInput.LockVanillaMouseScroll("LiveModConfig/Window");
            if (Main.hasFocus)
                UpdateGesture(mouse);
            if (!down)
                EndGesture();
        }
        mouseWasDown = down;

        if (panel != null && panel.ContainsPoint(mouse))
        {
            Main.LocalPlayer.mouseInterface = true;
            PlayerInput.LockVanillaMouseScroll("LiveModConfig");
        }
        base.Update(gameTime);
        if (title != null && !string.IsNullOrEmpty(selectedTitle))
        {
            float width = ConfigTitleWidth();
            if (width != lastTitleWidth)
            {
                title.SetText(RichConfigText.Fit(selectedTitle, width, 0.8f));
                lastTitleWidth = width;
            }
        }
    }

    // The native trash sprite distinguishes clearing the transient query
    // from closing the window. The parent remains the only click target.
    private sealed class ClearSearchButton : UIAutoScaleTextTextPanel<string>
    {
        internal ClearSearchButton() : base("", 0.85f)
        {
            var icon = new UIImage(TextureAssets.Trash)
            {
                ScaleToFit = true,
                IgnoresMouseInteraction = true,
                HAlign = 0.5f,
                VAlign = 0.5f
            };
            icon.Width.Set(22, 0);
            icon.Height.Set(22, 0);
            Append(icon);
        }

        protected override void DrawSelf(Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch)
        {
            base.DrawSelf(spriteBatch);
            if (IsMouseHovering)
                TooltipText.Show(L("ClearSearch"));
        }
    }

    private sealed class SafetyFilterButton : UIAutoScaleTextTextPanel<string>
    {
        private readonly Func<string> hint;
        private readonly bool showRiskWarning;

        internal SafetyFilterButton(Func<string> hint, bool showRiskWarning = false) : base("", 0.78f)
        {
            this.hint = hint;
            this.showRiskWarning = showRiskWarning;
        }

        protected override void DrawSelf(Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch)
        {
            base.DrawSelf(spriteBatch);
            if (IsMouseHovering)
                TooltipText.Show(hint(), showRiskWarning ? L("RiskWarning") : null);
        }
    }

    private sealed class ConfigButton : UIPanel
    {
        private readonly string fullCaption;
        private readonly Func<bool> selected;
        private readonly int unverifiedCount;
        internal ConfigDescriptor Descriptor { get; }
        private readonly FavoriteMark pin;

        internal ConfigButton(ConfigDescriptor descriptor, Action choose, Func<bool> selected,
            bool allowUnverified, LiveConfigUIState window)
        {
            this.selected = selected;
            Descriptor = descriptor;
            // The descriptor already contains the permission-checked, eligible
            // settings. Count once when rebuilding the list, not while drawing.
            unverifiedCount = allowUnverified
                ? descriptor.Entries.Count(entry => entry.UnverifiedCustomEditor) : 0;
            ConfigLocalization.ConfigCaption(descriptor.Config, out string[] nameLines, out string scope);
            fullCaption = scope;
            Width.Set(0, 1);
            Height.Set(50, 0);
            SetPadding(3);

            // Assets are owned and already loaded by tModLoader. No image
            // decoding, disk access, texture allocation or disposal here.
            Mod mod = descriptor.Config.Mod;
            var asset = mod.SmallModIcon;
            if (asset == null && mod.ModIcon != null &&
                !ReferenceEquals(mod.ModIcon, Mod.PlaceholderModIcon))
                asset = mod.ModIcon;

            float inset = 0;
            if (asset != null)
            {
                var icon = new RoundedIconElement(asset) { VAlign = 0.5f };
                icon.Width.Set(30, 0);
                icon.Height.Set(30, 0);
                icon.Left.Set(2, 0);
                Append(icon);
                inset = 38;
            }

            // Share a gutter vertically with the non-interactive warning.
            float gutter = 24f;
            float captionWidth = 174 - inset - gutter;
            string[] fittedName = RichConfigText.FitTitleLines(nameLines, captionWidth, 0.67f);
            if (nameLines.Length > 1)
                Height.Set(Math.Max(50, 12 + 18 * (fittedName.Length + 1)), 0);
            var caption = new UIAutoScaleTextTextPanel<string>(
                string.Join("\n", fittedName) + "\n" +
                RichConfigText.Fit(scope, captionWidth, 0.67f), 0.67f)
            {
                IgnoresMouseInteraction = true,
                DrawPanel = false
            };
            caption.SetPadding(0);
            caption.Left.Set(inset, 0);
            caption.Width.Set(-inset - gutter, 1f);
            caption.Height.Set(0, 1f);
            Append(caption);
            if (unverifiedCount > 0)
            {
                var mark = new RiskMark { IgnoresMouseInteraction = true, VAlign = 1f };
                mark.Left.Set(-19f, 1f);
                Append(mark);
            }
            pin = new FavoriteMark(() => window.layout.FavoriteMods.Contains(mod.Name),
                () => window.ToggleModFavorite(mod.Name), mod: true)
            {
                HAlign = 1f,
                VAlign = unverifiedCount > 0 ? 0 : 0.5f
            };
            Append(pin);
            OnLeftClick += (evt, _) => { if (evt.Target != pin) choose(); };
        }

        protected override void DrawSelf(Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch)
        {
            BackgroundColor = selected() ? new Color(65, 97, 143) : new Color(48, 67, 103);
            base.DrawSelf(spriteBatch);
            if (IsMouseHovering && !pin.IsMouseHovering)
            {
                if (unverifiedCount > 0)
                    TooltipText.Show(fullCaption + "\n" +
                        Language.GetTextValue("Mods.LiveModConfig.UI.UnverifiedConfigHint", unverifiedCount),
                        L("RiskWarning"), ConfigLocalization.OwnerFooter(Descriptor.Config));
                else
                    TooltipText.Show(fullCaption, footer: ConfigLocalization.OwnerFooter(Descriptor.Config));
            }
        }
    }
}
