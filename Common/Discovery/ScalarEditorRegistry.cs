using System;
using System.Collections.Generic;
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

    internal static void Clear() => registrations.Clear();

    private static bool IsSupportedScalar(Type type) =>
        type == typeof(bool) || type == typeof(int) || type == typeof(float) ||
        type == typeof(double) || type == typeof(string) || type == typeof(Color) ||
        (type.IsEnum && !type.IsDefined(typeof(FlagsAttribute), false));
}
