# Native HUD documentation assets

The five source PNG files are unchanged copies from [Terraria 1.4.0.1 texture pack template](https://github.com/agentcobra/terraria-texturepack-template/tree/06dfa3551dd015ff20ba2a12a45138d182424061/Content/Images). Each source and destination Git blob SHA was checked equal. The game artwork belongs to Re-Logic and is not claimed under this mod's MIT code license. These small reference images are for documentation only; docs/* is excluded from the mod package. They are not screenshots or generated replacements. The current target Stable textures have not been independently compared pixel-for-pixel.

| PNG | Native identifier | Source dimensions |
|---|---|---|
| icon_48x48_blue_phaseblade.png | TextureAssets.Item[ItemID.BluePhaseblade], Item_198 | 48 x 48 |
| icon_32x32_trash_slot.png | TextureAssets.Trash, not ItemID.TrashCan | 32 x 32 |
| background_52x52_trash_slot.png | TextureAssets.InventoryBack7 | 52 x 52 |
| background_28x28_panel.png | Images/UI/PanelBackground | 28 x 28 |
| frame_28x28_panel.png | Images/UI/PanelBorder | 28 x 28 |

## Classic and current launcher appearances / 经典与新版快捷按钮

The historical launcher used a UIPanel and UIImage with BluePhaseblade. The trash slot uses InventoryBack7 and Trash. Since the v4.1.0 core, the default launcher has used the 30px series icon inside a 36px hitbox. To switch back to the blade, select **Enable alternate launcher appearance** in Local Settings -> Launcher. See the [README comparison](../../../README.md#hud-launcher) and [in-game gallery](../../../README.md#screenshots).

默认按钮用 30 像素的系列图标，点击范围是 36 像素。想换回蓝色光剑，在本地设置 -> 快捷按钮里勾选「启用备用快捷按钮外观」。两种外观的操作相同。

| Classic blue phaseblade / 经典蓝色光剑 | Current series icon / 新版系列图标 |
| :---: | :---: |
| <img src="icon_44x86_hud_launcher.png" width="44" height="86" alt="Classic offline blue phaseblade launcher reference"> | <img src="icon_44x86_hud_launcher_v3.png" width="44" height="86" alt="Current offline series icon launcher reference"> |
| Still selectable / 仍可选用 | Default / 默认外观 |

Both are documentation-only offline reference compositions, not resource-pack-aware screenshots. The five source PNGs and the original classic composite are retained byte-for-byte. Both images use the 52x52 slot scaled to 44x44 (0.85 default anchor scale, rounded to whole pixels), the 32x32 trash sprite scaled to 27x27 and centered, a 6-pixel gap, and a centered 36x36 UIPanel-style launcher with 12-pixel nine-slice corners, 2-pixel padding and actual normal-state colors (background RGBA 23,34,56,220; border RGB 190,155,75). The classic blade is 32x32 at offset (2,2); the current original 30x30 root `icon_small.png` (also the byte-identical Status Buff texture) is centered at (3,3), without resampling. Only the native white panel masks receive the runtime tints; original textures are unmodified. Nearest-neighbor scaling and alpha composition are used. The [v2 composite](icon_44x86_hud_launcher_v2.png) is retained unchanged as historical artwork; the current comparison uses the final Icon v3. Recreate the classic and current v3 compositions with `python docs/assets/hud/compose_hud_launcher.py` (optional Pillow). The script preserves the original classic file if its pixels match; it refuses silent replacement when they differ. No runtime dependency or AI artwork.

## Optional exact export from the installed target build

Disable resource packs if you want the installed game's default textures rather than their replacements. From the LMC repository root, copy the temporary development command:

```powershell
Copy-Item docs/assets/hud/helper_export_native_icons.cs.txt Common/ExportNativeIcons.cs
```

Build + Reload, enter a world, and type `/lmcexportnativeicons` in game chat. The helper writes PNGs from the loaded native textures into a separate NativeIconExport directory under Main.SavePath. Compare the output, then copy the five exported source PNGs over their corresponding files in docs/assets/hud and update this provenance note with the actual target build, then rerun the optional composition script. Remove Common/ExportNativeIcons.cs before the final build; it is not a production feature. No screenshot or AI artwork is involved. The export helper has not been compiled in the connector environment.
