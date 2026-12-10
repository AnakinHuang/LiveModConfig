# Native HUD documentation assets

The five source PNG files are unchanged copies from [Terraria 1.4.0.1 texture pack template](https://github.com/agentcobra/terraria-texturepack-template/tree/06dfa3551dd015ff20ba2a12a45138d182424061/Content/Images). Each source and destination Git blob SHA was checked equal. The game artwork belongs to Re-Logic and is not claimed under this mod's MIT code license. These small reference images are for documentation only; docs/* is excluded from the mod package. They are not screenshots or generated replacements. The current target Stable textures have not been independently compared pixel-for-pixel.

| PNG | Native identifier | Source dimensions |
|---|---|---|
| icon_48x48_blue_phaseblade.png | TextureAssets.Item[ItemID.BluePhaseblade], Item_198 | 48 x 48 |
| icon_32x32_trash_slot.png | TextureAssets.Trash, not ItemID.TrashCan | 32 x 32 |
| background_52x52_trash_slot.png | TextureAssets.InventoryBack7 | 52 x 52 |
| background_28x28_panel.png | Images/UI/PanelBackground | 28 x 28 |
| frame_28x28_panel.png | Images/UI/PanelBorder | 28 x 28 |

The historical launcher used a native UIPanel and UIImage with BluePhaseblade; the trash slot uses InventoryBack7 and Trash. The accepted v4.1.0 core defaults to the series 30px icon in its 36px launcher hitbox; BluePhaseblade is the optional alternate appearance. See the [current real screenshot gallery](../../README.md#screenshots). The composition below illustrates the historical appearance only, not the current default.

<img src="icon_44x86_hud_launcher.png" width="44" height="86" alt="Historical offline blue phaseblade launcher reference">

👈 <strong>Click / 点击</strong> — historical reference caption; current interactions are left-click to toggle and right-drag to reposition.

The five individual source PNGs remain unchanged. `icon_44x86_hud_launcher.png` is a separate offline reference composition, not a resource-pack-aware screenshot. It uses the 52x52 slot scaled to 44x44 (0.85 default anchor scale, rounded to whole pixels), the 32x32 trash sprite scaled to 27x27 and centered, a 6-pixel gap, and a centered 36x36 UIPanel-style launcher with 12-pixel nine-slice corners, 2-pixel padding, a 32x32 blue phaseblade and actual normal-state colors (background RGBA 23,34,56,220; border RGB 190,155,75). Only the native white panel masks receive those runtime tints; original textures are unmodified. Nearest-neighbor scaling and alpha composition are used throughout. Recreate the composition from the five local textures with `python docs/assets/compose_hud_launcher.py` (Pillow required only for this optional documentation task). The runtime mod has no new dependency.

## Optional exact export from the installed target build

Disable resource packs if you want the installed game's default textures rather than their replacements. From the LMC repository root, copy the temporary development command:

```powershell
Copy-Item docs/assets/helper_export_native_icons.cs.txt Common/ExportNativeIcons.cs
```

Build + Reload, enter a world, and type `/lmcexportnativeicons` in game chat. The helper writes PNGs from the loaded native textures into a separate NativeIconExport directory under Main.SavePath. Compare the output, then copy the five exported source PNGs over their corresponding files in docs/assets and update this provenance note with the actual target build, then rerun the optional composition script. Remove Common/ExportNativeIcons.cs before the final build; it is not a production feature. No screenshot or AI artwork is involved. The export helper has not been compiled in the connector environment.
