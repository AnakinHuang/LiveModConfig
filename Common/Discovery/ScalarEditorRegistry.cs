using AnakinsQoL.Internal;
using System;
using System.Collections.Generic;
using System.Reflection;
using Terraria.ModLoader.Config;
using Microsoft.Xna.Framework;
using Terraria.ModLoader;
using Terraria.ModLoader.Config.UI;

namespace LiveModConfig.Common.Discovery;

// Registration is a compatibility declaration, not a security boundary or
// proof of editor behavior. Never instantiate or invoke the registered editor.
internal static class ScalarEditorRegistry
{
    internal const int ApiVersion = 1;
    private static readonly HashSet<(Mod Owner, Type Editor, Type Value)> registrations = new();

    internal static bool Register(Mod owner, Type editor, Type value)
    {
        if (owner == null || editor == null || value == null ||
            !ModLoader.TryGetMod(owner.Name, out Mod loaded) || !ReferenceEquals(owner, loaded) ||
            editor.Assembly != owner.Code || editor.IsAbstract || editor.ContainsGenericParameters ||
            !typeof(ConfigElement).IsAssignableFrom(editor) ||
            !IsSupportedScalar(value))
            return false;

        registrations.Add((owner, editor, value));
        return true;
    }

    internal static bool IsRegistered(Mod owner, Type editor, Type value) =>
        editor != null && registrations.Contains((owner, editor, value));

    private static readonly Dictionary<(Mod Owner, Type Config, string Name), PropertyInfo> palettes = new();

    // Optional presentation-only pairing. Resolve only public instance
    // properties on the registering owner's own config, never a callback.
    internal static bool RegisterTextPalette(Mod owner, Type config, string text, string color)
    {
        if (owner == null || config == null || config.Assembly != owner.Code ||
            !typeof(ModConfig).IsAssignableFrom(config) ||
            !ModLoader.TryGetMod(owner.Name, out Mod loaded) || !ReferenceEquals(owner, loaded) ||
            string.IsNullOrEmpty(text) || string.IsNullOrEmpty(color)) return false;
        const BindingFlags flags = BindingFlags.Public | BindingFlags.Instance;
        var name = config.GetProperty(text, flags);
        var palette = config.GetProperty(color, flags);
        if (name?.PropertyType != typeof(string) || palette?.PropertyType != typeof(Color) ||
            name.GetMethod?.IsPublic != true || palette.GetMethod?.IsPublic != true ||
            name.GetIndexParameters().Length != 0 || palette.GetIndexParameters().Length != 0 ||
            name.DeclaringType?.Assembly != owner.Code || palette.DeclaringType?.Assembly != owner.Code) return false;
        palettes[(owner, config, text)] = palette;
        return true;
    }

    internal static PropertyInfo TextPalette(Mod owner, ModConfig config, string name) =>
        palettes.TryGetValue((owner, config.GetType(), name), out var palette) ? palette : null;

    private static readonly Dictionary<(Mod Owner, Type Config, string Name), string[]> catalogs = new();

    // Presentation-only, bounded copied data on an owned public field.
    // No callbacks, reflection reads of values or custom editor execution.
    internal static bool RegisterTooltipCatalog(Mod owner, Type config, string name, string[] items)
    {
        if (owner == null || config == null || config.Assembly != owner.Code ||
            !typeof(ModConfig).IsAssignableFrom(config) ||
            !ModLoader.TryGetMod(owner.Name, out Mod loaded) || !ReferenceEquals(owner, loaded) ||
            string.IsNullOrEmpty(name) || !TooltipCatalogPage.Valid(items)) return false;
        var field = config.GetField(name, BindingFlags.Public | BindingFlags.Instance);
        if (field?.DeclaringType?.Assembly != owner.Code || field.FieldType != typeof(bool)) return false;
        catalogs[(owner, config, name)] = (string[])items.Clone();
        return true;
    }

    internal static string[] TooltipCatalog(Mod owner, ModConfig config, string name) =>
        catalogs.TryGetValue((owner, config.GetType(), name), out var items) ? items : null;

    internal static int ScalarCount => registrations.Count;
    internal static int PaletteCount => palettes.Count;
    internal static int CatalogCount => catalogs.Count;

    internal static void Clear()
    {
        registrations.Clear();
        palettes.Clear();
        catalogs.Clear();
    }

    private static bool IsSupportedScalar(Type type) =>
        type == typeof(bool) || type == typeof(int) || type == typeof(float) ||
        type == typeof(double) || type == typeof(string) || type == typeof(Color) ||
        (type.IsEnum && !type.IsDefined(typeof(FlagsAttribute), false));
}
