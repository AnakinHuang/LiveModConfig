using System;
using System.Linq;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader.UI;

namespace LiveModConfig.Common.UI;

// Wrap only the overlay's own tooltip text. Keep the native tooltip renderer,
// placement, opacity setting and input behavior; no global UI hook.
internal static class TooltipText
{
    internal static void Show(string text, string warning = null)
    {
        if (string.IsNullOrEmpty(text) && string.IsNullOrEmpty(warning))
            return;

        text ??= "";
        string WithWarning(string body) => string.IsNullOrEmpty(warning) ? body :
            "[c/FF6E6E:" + warning + "]\n" + body;

        var font = FontAssets.MouseText.Value;
        float scale = Math.Max(0.1f, Main.UIScale);
        int width = Math.Clamp((int)(Main.screenWidth / scale) - 100, 100, 480);
        float lineHeight = Math.Max(20f, font.MeasureString("Ag").Y + 4f);
        int maxLines = Math.Clamp((int)((Main.screenHeight / scale - 100) / lineHeight), 2, 24);
        if (!string.IsNullOrEmpty(warning))
            maxLines = Math.Max(1, maxLines - 1);

        // Most hints fit already. Wrap only the long ones, using tML's
        // existing font-aware word wrapping and preserving explicit breaks.
        var size = font.MeasureString(text);
        if (size.X <= width && size.Y <= maxLines * lineHeight)
        {
            UICommon.TooltipMouseText(WithWarning(text));
            return;
        }

        string[] wrapped = Utils.WordwrapString(text, font, width, maxLines + 1, out _);
        string[] lines = wrapped.Where(line => line != null)
            .Select(line => line.TrimEnd('\r', '\n')).ToArray();
        if (lines.Length > maxLines)
            lines[maxLines - 1] = "...";
        UICommon.TooltipMouseText(WithWarning(string.Join("\n", lines.Take(maxLines))));
    }
}
