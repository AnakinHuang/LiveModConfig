#!/usr/bin/env python3
"""Static repository checks only; not a build, profiler or package inspector."""
import argparse
import hashlib
from pathlib import Path
import re
import struct

parser = argparse.ArgumentParser()
parser.add_argument("--final", action="store_true")
args = parser.parse_args()
root = Path(__file__).resolve().parents[1]
errors = []

def require(ok, message):
    if not ok:
        errors.append(message)

def read(name):
    p = root / name
    require(p.is_file(), "Missing " + name)
    return p.read_text(encoding="utf-8-sig") if p.is_file() else ""

def png_size(name):
    p = root / name
    if not p.is_file():
        return None
    with p.open("rb") as file:
        h = file.read(24)
    if len(h) != 24 or h[:8] != bytes.fromhex("89504e470d0a1a0a") or h[12:16] != b"IHDR":
        return None
    return struct.unpack(">II", h[16:24])

build = dict(line.split(" = ", 1) for line in read("build.txt").splitlines() if " = " in line)
require(build.get("version") == "2.0.1", "Expected v2.0.1")
require(build.get("side") == "Client", "Expected Client side")
require(build.get("homepage") == "https://github.com/AnakinHuang/LiveModConfig", "Source homepage")
require(not any(build.get(k) for k in ("modReferences", "weakReferences")), "Unexpected dependencies")
for pattern in (".git/*", ".idea/*", ".vs/*", "bin/*", "obj/*", "*.csproj", "*.md", "Properties/*", ".gitignore", "docs/*", ".vscode/*", "*.user", "*.suo", "*.tmod", "*.sln.DotSettings.user", ".DS_Store", "Thumbs.db", "description_workshop.txt"):
    require(pattern in build.get("buildIgnore", "").split(", "), "Missing exclusion " + pattern)
# LMC-specific HJSON structure: one-line values and two top-level groups.
def keys(lang):
    data = read("Localization/Config/" + lang + "_Mods.LiveModConfig.hjson")
    require(data.endswith("\n"), lang + ": trailing newline")
    require(not re.search(r"^ +\w", data, re.M), lang + ": tabs, not spaces")
    group = ""
    result = []
    for line in data.splitlines():
        if not line.strip():
            continue
        if line == "}":
            group = ""
            continue
        key, sep, value = line.strip().partition(":")
        require(bool(sep), lang + ": key syntax " + key)
        if value.strip() == "{":
            group = key + "."
        else:
            result.append(group + key)
    require(len(set(result)) == len(result), lang + ": unique keys")
    for key in ("UI.SafetyFilterOn", "UI.SafetyFilterOff", "UI.SafetyFilterHint",
                "UI.SafetyFilterLockedHint", "UI.RestoreDefaults", "UI.ConfirmDefaults",
                "UI.ConfirmDefaultsButton", "UI.RestoreDefaultsHint",
                "UI.DefaultsRestored", "UI.ResetInvalidDefault"):
        require(key in result, lang + ": missing " + key)
    return result

require(keys("en-US") == keys("zh-Hans"), "Localization keys/order differ")
api = read("LiveModConfig.cs")
require("GetScalarEditorApiVersion" in api and "RegisterScalarEditor" in api, "Scalar API commands")
require("ApiVersion = 1" in read("Common/Discovery/ScalarEditorRegistry.cs"), "Scalar API version")
require("MovementSpeedLimiter" not in read("Common/Discovery/ConfigDiscovery.cs"), "Mod-specific discovery whitelist")
require("SafeCustomEditors = true" in read("Common/UI/WindowLayout.cs"), "Default safe filter")
require("TryRestoreDefaults" in read("Common/Editing/ConfigEditor.cs"), "Restore defaults action")
for name, size in (("icon.png", 80), ("icon_small.png", 30), ("icon_workshop.png", 512)):
    require(png_size(name) == (size, size), "Invalid icon " + name)
readme = read("README.md")
require("version-2.0.1-" in readme, "README version")
require("MIT License" in read("LICENSE"), "Missing MIT license")
require("## 2.0.1 " in read("CHANGELOG.md"), "Changelog version")
for name in ("description.txt", "description_workshop.txt", "changelog.txt", "RELEASE_NOTES.md", "docs/review-v2.0.1.md"):
    require(bool(read(name).strip()), "Empty " + name)

# Steam Workshop descriptions are limited to 8000 UTF-8 bytes, not characters.
# Account for both the on-disk file and a Windows CRLF copy with a UTF-8 BOM.
workshop_path = root / "description_workshop.txt"
workshop_text = read("description_workshop.txt")
workshop_bytes = max(
    workshop_path.stat().st_size if workshop_path.is_file() else 0,
    len(workshop_text.replace("\n", "\r\n").encode("utf-8")) + 3,
)
require(workshop_bytes <= 8000, f"Workshop description exceeds 8000 UTF-8 bytes: {workshop_bytes}")
for p in root.rglob("*.cs"):
    if not any(x in (".git", "bin", "obj") for x in p.relative_to(root).parts):
        require(not re.search(r"^(<<<<<<<|=======|>>>>>>>)", p.read_text(encoding="utf-8-sig"), re.M), "Merge markers " + str(p))
# Reject replaceable decorative symbols; preserve Chinese text and punctuation.
for path in root.rglob("*"):
    if not path.is_file() or any(part in {".git", ".idea", ".vs", ".vscode", "bin", "obj", "__pycache__"} for part in path.relative_to(root).parts):
        continue
    if path.suffix in {".cs", ".hjson", ".md", ".txt", ".py", ".json", ".csproj"} or path.name in {".gitignore", "LICENSE"}:
        require(not any(chr(cp) in read(str(path.relative_to(root))) for cp in (0x2013, 0x2014, 0x2192, 0x2190, 0x2194, 0x2212, 0x2026, 0x00B7, 0x00D7, 0x2018, 0x2019, 0x201C, 0x201D)),
                "Replaceable typography: " + str(path.relative_to(root)))
if args.final:
    for name in ("icon.png", "icon_workshop.png"):
        require(name in readme, "Missing README icon reference " + name)
    for name in ("docs/releases/v1.0.0.md", "docs/releases/README.md", "docs/scalar-editor-api.md"):
        require(bool(read(name).strip()), "Empty " + name)
    expected = ["demo_1.png", "demo_2.png", "demo_3_en.png", "demo_3_zh.png", "setting_en_1.png", "setting_en_2.png", "setting_zh_1.png", "setting_zh_2.png"]
    seen = {}
    for name in expected:
        rel = "docs/screenshots/" + name
        require(png_size(rel) is not None and rel in readme, "Missing screenshot/reference " + rel)
        if (root / rel).is_file():
            digest = hashlib.sha256((root / rel).read_bytes()).hexdigest()
            if digest in seen:
                require(False, "Duplicate screenshot; verify and replace: " + seen[digest] + " / " + name)
            seen[digest] = name
for error in errors:
    print("ERROR:", error)
if errors:
    raise SystemExit(1)
print("Static checks passed; compilation, visual review and package inspection remain separate.")
