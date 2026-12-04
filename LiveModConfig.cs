using System;
using LiveModConfig.Common.Discovery;
using Terraria.ModLoader;

namespace LiveModConfig;

public sealed class LiveModConfigMod : Mod
{
    public override void Unload() => ScalarEditorRegistry.Clear();

    // Versioned, optional interoperability API. Call during PostSetupContent.
    public override object Call(params object[] args)
    {
        if (args is { Length: 1 } && args[0] is "GetScalarEditorApiVersion")
            return ScalarEditorRegistry.ApiVersion;

        if (args is { Length: 4 } && args[0] is "RegisterScalarEditor" &&
            args[1] is Mod owner && args[2] is Type editor && args[3] is Type value)
            return ScalarEditorRegistry.Register(owner, editor, value);

        return null;
    }
}
