using System;
using System.IO;
using System.Collections.Generic;
using Newtonsoft.Json;
using Terraria;
using Terraria.ModLoader;

namespace LiveModConfig.Common.UI;

// UI preferences only; independent from other mods' ModConfig instances.
internal sealed class WindowLayout
{
    public float X = -1;
    public float Y = -1;
    public float Width = 620;
    public float Height = 500;
    public int Opacity = 75;
    public bool Locked;
    public string SelectedConfig = "";
    public bool ShowFavorites;
    public bool ModListCollapsed;
    public HashSet<string> FavoriteMods = new(StringComparer.Ordinal);
    public HashSet<string> Favorites = new(StringComparer.Ordinal);

    private static string PathName => Path.Combine(Main.SavePath, "LiveModConfig", "layout.json");

    internal static WindowLayout Load(Mod owner)
    {
        try
        {
            if (File.Exists(PathName))
            {
                var result = JsonConvert.DeserializeObject<WindowLayout>(File.ReadAllText(PathName));
                if (result != null)
                {
                    result.Width = float.IsFinite(result.Width) ? Math.Clamp(result.Width, 480, 1800) : 620;
                    result.Height = float.IsFinite(result.Height) ? Math.Clamp(result.Height, 320, 1400) : 500;
                    result.X = float.IsFinite(result.X) ? Math.Clamp(result.X, -1, 10000) : -1;
                    result.Y = float.IsFinite(result.Y) ? Math.Clamp(result.Y, -1, 10000) : -1;
                    result.Opacity = Math.Clamp(result.Opacity, 10, 100);
                    result.SelectedConfig ??= "";
                    result.Favorites = new HashSet<string>(result.Favorites ?? new HashSet<string>(), StringComparer.Ordinal);
                    result.FavoriteMods = new HashSet<string>(result.FavoriteMods ?? new HashSet<string>(), StringComparer.Ordinal);
                    return result;
                }
            }
        }
        catch (Exception ex)
        {
            owner.Logger.Warn($"Live Mod Config layout read failed: {ex.GetType().Name}");
        }
        return new WindowLayout();
    }

    internal void Save(Mod owner)
    {
        string temp = PathName + ".tmp";
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(PathName));
            string json = JsonConvert.SerializeObject(this, Formatting.Indented);
            if (File.Exists(PathName) && File.ReadAllText(PathName) == json)
                return;
            File.WriteAllText(temp, json);
            File.Move(temp, PathName, true);
        }
        catch (Exception ex)
        {
            owner.Logger.Warn($"Live Mod Config layout save failed: {ex.GetType().Name}");
            try { if (File.Exists(temp)) File.Delete(temp); } catch { }
        }
    }

    internal void Reset()
    {
        X = Y = -1;
        Width = 620;
        Height = 500;
        Opacity = 75;
        Locked = false;
        ModListCollapsed = false;
        // Preserve selected configuration and favorites. Safety mode lives in ModConfig.
    }
}
