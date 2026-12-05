# Native HUD documentation assets

These three PNG files are unchanged copies from [Terraria 1.4.0.1 texture pack template](https://github.com/agentcobra/terraria-texturepack-template/tree/06dfa3551dd015ff20ba2a12a45138d182424061/Content/Images). Each source and destination Git blob SHA was checked equal. The game artwork belongs to Re-Logic and is not claimed under this mod's MIT code license. These small reference images are for documentation only; docs/* is excluded from the mod package. They are not screenshots or generated replacements. The current target Stable textures have not been independently compared pixel-for-pixel.

| PNG | Native identifier | Source dimensions |
|---|---|---|
| icon_48x48_blue_phaseblade.png | TextureAssets.Item[ItemID.BluePhaseblade], Item_198 | 48 x 48 |
| icon_32x32_trash_slot.png | TextureAssets.Trash, not ItemID.TrashCan | 32 x 32 |
| background_52x52_trash_slot.png | TextureAssets.InventoryBack7 | 52 x 52 |

The live launcher uses a native UIPanel and UIImage with BluePhaseblade; the trash slot uses InventoryBack7 and Trash. These are the individual source textures, not a composite or a resource-pack-aware screenshot. README can reference the PNG paths directly.

## Optional exact export from the installed target build

Disable resource packs if you want the installed game's default textures rather than their replacements. From the LMC repository root, copy the temporary development command:

```powershell
Copy-Item docs/assets/helper_export_native_icons.cs.txt Common/ExportNativeIcons.cs
```

Build + Reload, enter a world, and type `/lmcexportnativeicons` in game chat. The helper writes PNGs from the loaded native textures into a separate NativeIconExport directory under Main.SavePath. Compare the output, then copy it over the three files in docs/assets and update this provenance note with the actual target build. Remove Common/ExportNativeIcons.cs before the final build; it is not a production feature. No screenshot or AI artwork is involved. The export helper has not been compiled in the connector environment.
