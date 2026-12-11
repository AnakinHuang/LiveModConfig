"""Rebuild documentation-only native HUD references. Optional Pillow; no runtime dependency."""
from pathlib import Path
from PIL import Image, ImageChops

root = Path(__file__).resolve().parent


def load(name):
    return Image.open(root / name).convert("RGBA")


def nine_slice(image, size=36, corner=12):
    result = Image.new("RGBA", (size, size))
    source = [0, corner, image.width - corner, image.width]
    target = [0, corner, size - corner, size]
    for row in range(3):
        for column in range(3):
            tile = image.crop((source[column], source[row], source[column + 1], source[row + 1]))
            tile = tile.resize((target[column + 1] - target[column], target[row + 1] - target[row]), Image.Resampling.NEAREST)
            result.paste(tile, (target[column], target[row]))
    return result


def tinted(image, color):
    return ImageChops.multiply(image, Image.new("RGBA", image.size, color))


slot = load("background_52x52_trash_slot.png").resize((44, 44), Image.Resampling.NEAREST)
trash = load("icon_32x32_trash_slot.png").resize((27, 27), Image.Resampling.NEAREST)
slot.alpha_composite(trash, ((44 - 27) // 2, (44 - 27) // 2))
button = tinted(nine_slice(load("background_28x28_panel.png")), (23, 34, 56, 220))
button.alpha_composite(tinted(nine_slice(load("frame_28x28_panel.png")), (190, 155, 75, 255)))
blade = load("icon_48x48_blue_phaseblade.png").resize((32, 32), Image.Resampling.NEAREST)


def compose(icon, offset):
    panel = button.copy()
    panel.alpha_composite(icon, offset)
    result = Image.new("RGBA", (44, 86))
    result.alpha_composite(slot, (0, 0))
    result.alpha_composite(panel, (4, 50))
    return result


classic = compose(blade, (2, 2))
classic_path = root / "icon_44x86_hud_launcher.png"
# Retain the historical artifact bytes if its original pixels are reproduced.
if classic_path.exists():
    if classic.tobytes() != load(classic_path.name).tobytes():
        raise ValueError("Historical launcher pixels differ; review source textures before replacing")
else:
    classic.save(classic_path)

# Use the actual root small icon, not an enlarged/redrawn replacement.
small = Image.open(root.parents[2] / "icon_small.png").convert("RGBA")
if small.size != (30, 30):
    raise ValueError("Expected the original 30x30 LMC small icon")
current = compose(small, (3, 3))
current.save(root / "icon_44x86_hud_launcher_v3.png")
