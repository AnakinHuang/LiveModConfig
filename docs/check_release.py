#!/usr/bin/env python3
"""Static repository checks only; not a build, profiler or package inspector."""
import argparse
import hashlib
from pathlib import Path
import re
import struct
from normalize_text import localization_issues
from publication_contract import audit_release_version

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
expected_title = "[c/83B9F5:Live Mod] [c/E3C989:Config] [c/83B9F5:模组实时][c/E3C989:配置器]"
require(build.get("displayName") == expected_title, "Bilingual native title and collection suffix colors")
clean_title = re.sub(r"\[c/[0-9A-Fa-f]{6}:([^\]]+)\]", r"\1", build.get("displayName", ""))
require(clean_title == "Live Mod Config 模组实时配置器" and len(clean_title.encode("utf-8")) < 128, "Clean Workshop title and UTF-8 limit")
require(audit_release_version(build, "LiveModConfig", args.final), "Tracked build version / final release target")
require(build.get("side") == "Client", "Expected Client side")
require(build.get("homepage") == "https://github.com/AnakinHuang/LiveModConfig", "Source homepage")
require(not any(build.get(k) for k in ("modReferences", "weakReferences")), "Unexpected dependencies")
for pattern in (".git/*", ".idea/*", ".vs/*", "bin/*", "obj/*", "*.csproj", "*.md", "Properties/*", ".gitignore", "docs/*", ".vscode/*", "*.user", "*.suo", "*.tmod", "*.sln.DotSettings.user", ".DS_Store", "Thumbs.db", "description_workshop.txt"):
    require(pattern in build.get("buildIgnore", "").split(", "), "Missing exclusion " + pattern)
require(".gitattributes" in build.get("buildIgnore", "").split(", "), "Exclude Git attributes")
require((root / ".gitattributes").is_file() and "* text=auto eol=lf" in read(".gitattributes"), "LF checkout policy")
# Native nested HJSON, including multiline tooltips and localized sections.
def keys(lang):
    data = read("Localization/Config/" + lang + "_Mods.LiveModConfig.hjson")
    require(data.endswith("\n"), lang + ": trailing newline")
    require(data.splitlines()[0] == 'DisplayName: "' + expected_title + '"', lang + ": identical bilingual native title")
    stack, result = [], []
    multiline = False
    for line in data.splitlines():
        line = line.strip()
        if line == "'''":
            multiline = not multiline
            continue
        if multiline or not line or line.startswith(("#", "//")):
            continue
        if line == "}":
            require(bool(stack), lang + ": unmatched brace")
            if stack:
                stack.pop()
            continue
        key, sep, value = line.partition(":")
        require(bool(sep), lang + ": key syntax " + key)
        if not sep:
            continue
        if value.strip() == "{":
            stack.append(key)
        else:
            result.append(".".join(stack + [key]))
    require(not stack and not multiline, lang + ": unclosed group/string")
    require(len(set(result)) == len(result), lang + ": unique keys")
    for key in ("UI.SafetyFilterOn", "UI.SafetyFilterOff", "UI.SafetyFilterHint",
                "UI.SafetyFilterLockedHint", "UI.RestoreDefaults", "UI.ConfirmDefaults",
                "UI.ConfirmDefaultsButton", "UI.RestoreDefaultsHint",
                "UI.DefaultsRestored", "UI.ResetInvalidDefault", "UI.RiskWarning"):
        require(key in result, lang + ": missing " + key)
    require("UI.ClearSearch" in result, lang + ": localized search clear hint")
    for section in ("General", "Launcher", "Input", "StatusDisplay", "Diagnostics"):
        require("Configs.LiveModConfigClientConfig.Headers." + section in result,
                lang + ": missing section " + section)
    return result

require(keys("en-US") == keys("zh-Hans"), "Localization keys/order differ")
require({p.relative_to(root).as_posix() for p in (root / "Localization").rglob("*.hjson")} == {"Localization/Config/en-US_Mods.LiveModConfig.hjson", "Localization/Config/zh-Hans_Mods.LiveModConfig.hjson"}, "Exact native localization paths; review and back up obsolete duplicates")
require(root.name == "LiveModConfig", "Source folder must be LiveModConfig")
api = read("LiveModConfig.cs")
require("GetScalarEditorApiVersion" in api and "RegisterScalarEditor" in api, "Scalar API commands")
require("ApiVersion = 1" in read("Common/Discovery/ScalarEditorRegistry.cs"), "Scalar API version")
require("MovementSpeedLimiter" not in read("Common/Discovery/ConfigDiscovery.cs"), "Mod-specific discovery whitelist")
# Safety preference is a native ModConfig field, not a window-layout preference.
safety_config = read("Common/LiveModConfigClientConfig.cs")
require(re.search(r"\[DefaultValue\(true\)\]\s*(?:\[[^\]\r\n]+\]\s*)*public\s+bool\s+SafeMode\s*(?:=\s*true\s*)?;", safety_config) is not None, "Default safe filter")
require("!Settings.SafeMode && ConfigAccess.CanChangeSafetyFilter()" in safety_config, "Effective safe filter policy")
require("TryRestoreDefaults" in read("Common/Editing/ConfigEditor.cs"), "Restore defaults action")
for name, size in (("icon.png", 80), ("icon_small.png", 30), ("icon_workshop.png", 512)):
    require(png_size(name) == (size, size), "Invalid icon " + name)
readme = read("README.md")
require("version-v" + build.get("version", "") + "-" in readme, "README tracked version badge")
if args.final:
    print("NOTE: Actual Workshop publication and installation are verified separately.")
require("MIT License" in read("LICENSE"), "Missing MIT license")
require("## 3.0.0 " in read("CHANGELOG.md"), "Historical release changelog retained")
for name in ("description.txt", "description_workshop.txt", "changelog.txt", "RELEASE_NOTES.md", "docs/review_v3.0.0.md", "docs/development_standard.md"):
    require(bool(read(name).strip()), "Empty " + name)

# Steam Workshop descriptions are limited to 8000 UTF-8 bytes, not characters.
# Account for both the on-disk file and a Windows CRLF copy with a UTF-8 BOM.
workshop_path = root / "description_workshop.txt"
workshop_text = read("description_workshop.txt")
workshop_bytes = max(
    workshop_path.stat().st_size if workshop_path.is_file() else 0,
    len(workshop_text.replace("\n", "\r\n").encode("utf-8")) + 3,
)
require(workshop_bytes < 8000, f"Workshop description must stay below 8000 UTF-8 bytes: {workshop_bytes}")
for p in root.rglob("*.cs"):
    if not any(x in (".git", "bin", "obj") for x in p.relative_to(root).parts):
        require(not re.search(r"^(<<<<<<<|=======|>>>>>>>)", p.read_text(encoding="utf-8-sig"), re.M), "Merge markers " + str(p))
# Shared Unicode standard: reject corruption, not legitimate typography.
for path in root.rglob("*"):
    if not path.is_file() or any(part in {".git", ".idea", ".vs", ".vscode", "bin", "obj", "__pycache__"} for part in path.relative_to(root).parts):
        continue
    if path.suffix in {".cs", ".hjson", ".md", ".txt", ".py", ".json", ".csproj"}:
        data = read(str(path.relative_to(root)))
        require(chr(0xFFFD) not in data and not any(ord(c) < 32 and c not in "\t\n\r" for c in data),
                "Corrupt text/control character: " + str(path.relative_to(root)))
row = read("Common/UI/ConfigRow.cs")
require("RichConfigText.Fit" in row, "Width-safe rich captions")
require(all(token in row for token in ("RowHorizontalPadding = 5f", "RowVerticalPadding = 8f", "TwoBandOpticalTopInset = 2f", "TopBandHeight = 22f", "BandGap = 4f", "LowerBandHeight = 26f", "LowerBandTop = TopBandHeight + BandGap", "float topPadding = RowVerticalPadding + (singleBand ? 0f : TwoBandOpticalTopInset)", "PaddingTop = topPadding", "PaddingBottom = RowVerticalPadding", "Height.Set(topPadding + RowVerticalPadding + (singleBand ? TopBandHeight : LowerBandTop + LowerBandHeight), 0)")), "Balanced editable row layout")
require(row.count("numericInput.Top.Set(LowerBandTop, 0)") == 2 and row.count("numericInput.Height.Set(LowerBandHeight, 0)") == 2 and all(token in row for token in ("slider.Top.Set(LowerBandTop + (LowerBandHeight - 24f) / 2f, 0)", "precisionHint.Top.Set(LowerBandTop + 4f, 0)", "swatch.HAlign = 1f", "swatch.Top.Set(LowerBandTop + (LowerBandHeight - 22f) / 2f, 0)", "swatch.Width.Set(22, 0)", "swatch.Height.Set(22, 0)", "button.Top.Set(LowerBandTop, 0)", "button.Height.Set(LowerBandHeight, 0)")), "Common lower control band")
require("DeclaredPresentation.Extract" in read("Common/UI/ConfigRow.cs"), "Declared risk presentation")
require("numericInput.Width.Set(-28, 1)" in row and "ConfigControlFrame.Draw(spriteBatch, r" in row and "swatch.IgnoresMouseInteraction = true" in row, "Left-aligned input and right-aligned rounded checkbox-size color preview")
require("ConfigManager.GetFieldsAndProperties(config)" in read("Common/Discovery/ConfigDiscovery.cs"), "Native member order")
require("AddGroupedRows" in read("Common/UI/LiveConfigUIState.cs"), "Visible native sections")
theme_config = read("Common/LiveModConfigClientConfig.cs")
require("BackgroundColor(35, 59, 89, 216)" in theme_config and theme_config.count("BackgroundColor(54, 84, 119, 224)") == 10 and theme_config.count("SliderColor(131, 185, 245)") == 2, "Native blue theme")
ui_state = read("Common/UI/LiveConfigUIState.cs")
localization = read("Common/UI/ConfigLocalization.cs")
require("RichConfigText.SplitBilingualTitle(config.Mod.DisplayName)" in localization and "RichConfigText.FitTitleLines" in ui_state and "RichConfigText.Fit(selectedTitle" in ui_state, "Width-safe bilingual rich mod/config title captions")
require(all(token in localization for token in ('config.Mode == ConfigScope.ClientSide ? "ClientScope" : "ServerScope"', 'RichConfigText.Normalize(config.DisplayName.Value)', 'return string.Join("\\n", nameLines) + "\\n" + scope;')), "Shared full caption and localized scope")
require("ConfigLocalization.ConfigCaption(descriptor.Config, out string[] nameLines, out string scope)" in ui_state and "ConfigLocalization.ConfigCaption(config, out _, out string scope);" in row and "configCaption = scope;" in row and "fullCaption = scope;" in ui_state and 'string text = configCaption + "\\n" + label' in row and "TooltipText.Show(text, risk, ConfigLocalization.OwnerFooter(config), providerHeading)" in row, "Shared navigation and editable-row tooltip scope")
require("LiveModConfigClientConfig.Settings.ShowSourceMod" in localization and 'config.Mod.Name == "LiveModConfig"' in localization and "ConfigLocalization.OwnerFooter(config)" in row and "ConfigLocalization.OwnerFooter(Descriptor.Config)" in ui_state and "ownerFooter =" not in row and "ownerFooter =" not in ui_state, "Live optional external ownership footer")
require("footer != lastFooter" in read("Common/UI/TooltipText.cs") and "lines - tailLines" in read("Common/UI/TooltipText.cs") and 'body + "\\n" + tail' in read("Common/UI/TooltipText.cs"), "Ownership footer cache, placement and reserved lines")
require("panel.BackgroundColor = new Color(23, 34, 56) * BackgroundOpacity;" in ui_state and "configBackdrop.BackgroundColor = pageColor * BackgroundOpacity;" in ui_state, "Independent shell and native right pane")
require("BackgroundColor = selected() ? new Color(65, 97, 143) : new Color(48, 67, 103);" in ui_state, "Neutral sidebar backgrounds")
require("if (rows.Count == before)" in ui_state, "No empty section heading")
read_only_section = (root / "Common/UI/ReadOnlySection.cs").read_text(encoding="utf-8")
read_only_row = (root / "Common/UI/ReadOnlyPanelRow.cs").read_text(encoding="utf-8")
require("ReadOnlyStatisticsLayout.Section(new ReadOnlySection(group), afterGroup)" in ui_state and "Height.Set(34, 0);" in read_only_section and "new UIText(\"\", 1f)" in read_only_section and "0.78f" not in read_only_row and "ReadOnlySection.Fit(" in read_only_row and "footer: ConfigLocalization.OwnerFooter(source)" in read_only_row, "Read-only section and native-size statistics presentation")
require("left-click the launcher" in readme and "Right-drag the launcher" in readme and "左键点击背包垃圾桶下方的快捷按钮" in readme and "右键拖动快捷按钮" in readme, "Current bilingual launcher action guidance")
require("docs/assets/hud/README.md" in readme and "historical" in read("docs/assets/hud/README.md").lower(), "Historical launcher illustration provenance linked")
# Both original and current launcher reference compositions are documentation-only.
launcher_refs = {
    "icon_44x86_hud_launcher.png": "5432b1f811c0d3e3a08ea5c31ae047ce7896252d",
    "icon_44x86_hud_launcher_v3.png": "19578a3545604b60d4503cc9ca87b2a43ab2b446",
}
for name, expected_blob in launcher_refs.items():
    rel = "docs/assets/hud/" + name
    require(png_size(rel) == (44, 86) and readme.count(rel) == 1 and ('src="' + name + '"') in read("docs/assets/hud/README.md"), "Launcher comparison reference " + name)
    if (root / rel).is_file():
        raw = (root / rel).read_bytes()
        require(hashlib.sha1(b"blob " + str(len(raw)).encode() + b"\0" + raw).hexdigest() == expected_blob, "Launcher composition bytes " + name)
require("Still selectable / 仍可选用" in readme and "Default / 默认外观" in readme and "Enable alternate launcher appearance" in readme and "启用备用快捷按钮外观" in readme, "Classic and current appearance guidance")
require("icon_44x86_hud_launcher_v3.png" in read("docs/assets/hud/compose_hud_launcher.py"), "Current launcher reference reproducibility")
require("var clear = new ClearSearchButton();" in ui_state and "new UIImage(TextureAssets.Trash)" in ui_state and 'TooltipText.Show(L("ClearSearch"))' in ui_state and 'clear.OnLeftClick += (_, _) => { FocusInput(null); SetQuery(""); };' in ui_state and 'var dismiss = new UIAutoScaleTextTextPanel<string>("X", 1f);' in ui_state, "Native trash search-clear icon, distinct window close and unchanged clear action")
section = read("Common/UI/ConfigSectionHeader.cs")
require("ChatManager.DrawColorCodedStringWithShadow" in section and "Color.White" in section and "HeaderScale = 0.95f" in section and "RichConfigText.Fit(caption, textWidth, HeaderScale)" in section, "Native rich Section color and font hierarchy")
if args.final:
    for name, size in (("icon_48x48_blue_phaseblade.png", (48, 48)), ("icon_32x32_trash_slot.png", (32, 32)), ("background_52x52_trash_slot.png", (52, 52)), ("background_28x28_panel.png", (28, 28)), ("frame_28x28_panel.png", (28, 28))):
        require(png_size("docs/assets/hud/" + name) == size and name in read("docs/assets/hud/README.md") and name in read("docs/assets/hud/helper_export_native_icons.cs.txt"), "HUD asset/provenance/export reference " + name)
    require(png_size("docs/assets/hud/icon_44x86_hud_launcher.png") == (44, 86) and "docs/assets/hud/README.md" in readme and 'src="icon_44x86_hud_launcher.png"' in read("docs/assets/hud/README.md") and "icon_44x86_hud_launcher.png" in read("docs/assets/hud/compose_hud_launcher.py"), "README composed HUD reference and reproducibility")
    for name in ("icon.png", "icon_workshop.png"):
        require(name in readme, "Missing README icon reference " + name)
    for name in ("docs/releases/v1.0.0.md", "docs/releases/README.md", "docs/api_scalar_editor.md"):
        require(bool(read(name).strip()), "Empty " + name)
# Final collection artwork: preserve the exact uploaded bytes.
for collection_rel, collection_blob in {
    "docs/assets/collection/background/background.png": "984b71913edd36f2567ed11124e8cf6656c88a98",
    "docs/assets/collection/cover/cover.png": "a7f6c9463ff68c0a121d745eb8e744fb499f734d",
    "docs/assets/collection/collection_title_divider.png": "85881916656f6e208a80ec0cefaaf9405f365e3d",
    "docs/assets/collection/collection_title_en.png": "96ccfb63cfe1419f55942970327a79bf1f0eec54",
    "docs/assets/collection/collection_title_slogan.png": "01dbab02583cb94d5efb922e879eb37d4af6b74d",
    "docs/assets/collection/collection_title_zh.png": "6c55c4ae0a6b4c24b79f84c0673df5f03264d46c",
}.items():
    collection_path = root / collection_rel
    collection_raw = collection_path.read_bytes() if collection_path.is_file() else b""
    require(hashlib.sha1(b"blob " + str(len(collection_raw)).encode() + b"\0" + collection_raw).hexdigest() == collection_blob, "Collection artwork bytes: " + collection_rel)
require(not (root / "assets/collection").exists() and not (root / "screenshots").exists(), "Collection/screenshot paths under docs")
# Selected publication screenshots follow the v4.2.0 Workshop gallery.
expected = {
    "screenshot_map_portrait_v420_en.png": "eea130434f563cb126b3dbd79ad96864f163ad826f313193a907743355bfdafd",
    "screenshot_map_portrait_v420_zh.png": "e31fc9d874ba6a590353abc2f0cf6e501feae5015a7309a9d622bd6bb4100dc8",
    "screenshot_launcher_en.png": "3a6e27f512d2944d8428fb431be9d7215423b52beaa8636ad5d5ba031faa7307",
    "screenshot_launcher_zh.png": "9f04a9968d96edfae9ca84b7f907efb31ed532368294842c65da440a3fa5a03a",
    "screenshot_read_only_panel_en.png": "8534aed424719b5305372910c42c7b0e3d0247f4acdac6cbc0ee6f0f9fb68380",
    "screenshot_read_only_panel_zh.png": "15bac4e0684fe71816d994b185a084cb6e0b9d2bfc5dc5c0a15ae74b68321ca3",
}
seen = {}
positions = []
for name, expected_digest in expected.items():
    rel = "docs/screenshots/" + name
    require(png_size(rel) is not None and readme.count(rel) == 1, "Missing or repeated screenshot/reference " + rel)
    if rel in readme:
        positions.append(readme.index(rel))
    if (root / rel).is_file():
        digest = hashlib.sha256((root / rel).read_bytes()).hexdigest()
        require(digest == expected_digest, "Selected screenshot bytes differ: " + rel)
        if digest in seen:
            require(False, "Duplicate screenshot; verify and replace: " + seen[digest] + " / " + name)
        seen[digest] = name
require(positions == sorted(positions) and len(positions) == len(expected), "Selected screenshot order (EN then ZH)")
# Shared file naming; framework/culture/version exceptions are intentional.
for path in (root / "docs").rglob("*"):
    if not path.is_file() or "__pycache__" in path.parts:
        continue
    require("-" not in path.name, "Nonstandard hyphenated documentation/resource name: " + str(path.relative_to(root)))
    if path.suffix.lower() in {".png", ".jpg", ".jpeg", ".webp", ".gif"}:
        require(re.fullmatch(r"[a-z][a-z0-9]*(?:_[a-z0-9]+)*\.[a-z0-9]+", path.name) is not None,
                "Nonstandard visual asset name: " + str(path.relative_to(root)))
        require(re.search(r"_\d+_(?:en|zh)(?:_|\.)", path.name) is None,
                "Image sequence must follow language: " + str(path.relative_to(root)))
for path in root.iterdir():
    if path.is_file() and path.suffix in {".md", ".txt", ".py", ".png"}:
        require("-" not in path.name, "Nonstandard hyphenated root file: " + path.name)
standard_bytes = (root / "docs/development_standard.md").read_bytes()
standard_hash = hashlib.sha1(b"blob " + str(len(standard_bytes)).encode() + b"\0" + standard_bytes).hexdigest()
require("HeaderTopInset = 4f" in section and "Height.Set(29 + HeaderTopInset, 0)" in section and "area.Y + HeaderTopInset + 12" in section and "area.Y + HeaderTopInset + 3" in section, "Uniform Section inset for icon and text")
require("CreateContentTopInset" not in ui_state and "groupHeader.Height.Set(27, 0)" in ui_state and "groupHeader.Append(header)" in ui_state and "header.Top.Set(4, 0)" in ui_state, "No extra list-start inset; balanced favorites headings")
launcher = read("Common/UI/LauncherUIState.cs")
for axis in ("X", "Y"):
    require(re.search(r"\[DefaultValue\(-1\)\]\s*\[Range\(-1, 100\)\](?:\s*\[[^\]\r\n]+\])*\s*public int Launcher" + axis + r"\s*=\s*-1;", theme_config) is not None, "Automatic launcher coordinate " + axis)
    require("settings.AnchorLauncherToInventory || settings.Launcher" + axis + " < 0" in launcher, "Automatic launcher reference " + axis)
require("InventoryAnchor(settings.AnchorLauncherToInventory)" in launcher and "if (followInventory &&" in launcher and "else if (followInventory &&" in launcher, "Independent launcher reference")
# V-D-r1: optional self-editing, with the same permission and refresh boundaries.
require(re.search(r"\[DefaultValue\(false\)\]\s*\[BackgroundColor\([^\n]+\)\]\s*public bool ShowOwnSettings;", theme_config) is not None, "Own settings opt-in")
require("LmcPolicy.IncludeOwner" in read("Common/Discovery/ConfigDiscovery.cs") and "LmcPolicy.CanEditOwnMember" in read("Common/Discovery/ConfigDiscovery.cs") and "LmcPolicy.IncludeOwner" in read("Common/Editing/ConfigAccess.cs") and "LmcPolicy.SameDiscoveryContext" in ui_state, "Self editing permission and deferred discovery")
require("[BackgroundColor(116, 46, 53)]\n    public bool ShowOwnSettings;" in theme_config and "LmcPolicy.OwnerOrder" in ui_state and "nameof(LiveModConfigClientConfig.ShowOwnSettings)" in read("Common/Discovery/ConfigDiscovery.cs"), "Own page pinned, native-only visibility switch")
for lang, heading in (("en-US", "［Take your own risk］"), ("zh-Hans", "［风险自负］")):
    own_loc = read("Localization/Config/" + lang + "_Mods.LiveModConfig.hjson").split("ShowOwnSettings: {", 1)[1].split("\n\t\t}", 1)[0]
    require("[c/FF9696:" in own_loc and "[c/FF6E6E:" + heading + "]" in own_loc, lang + ": own settings risk styling")
# V-B/C: aggregate discovery, truthful HUD and native action consumer.
stats = read("Common/Diagnostics/LmcStatistics.cs")
policy = read("Common/Diagnostics/LmcPolicy.cs")
status = read("Common/Status/LiveConfigStatusSystem.cs")
status_buff = read("Common/Status/LiveConfigStatusBuff.cs")
ui_system = read("Common/Systems/LiveConfigUISystem.cs")
require(all(token in api for token in ("GetStatisticsApiVersion", "GetStatisticsRowsV1", "GetHudApiVersion", "GetHudSurfaceIdsV1", "GetHudStateV1")), "Common V1 contracts")
require(stats.count('Row("') == 24 and "InvalidateDiscovery()" in stats and "RecordDiscovery" in stats and "ModLoader.Mods.Count" in stats and "ReadOnlyPanelRegistry.Count" in stats, "24 aggregate rows, scoped discovery and registration facts")
require("LmcPolicy.KeepPage" in read("Common/Discovery/ConfigDiscovery.cs") and "metadataErrors++" in read("Common/Discovery/ConfigDiscovery.cs"), "Generic duplicate-only navigation and discovery errors")
require(all(token in ui_system for token in ("windowCommitted = true", "launcherCommitted = true", "LmcPolicy.HudState", "ConsumeStatusToggle()", "RequestStatusToggle()")), "Committed HUD observations and deferred native action")
require(all(token in status for token in ("GetStatusBuffNativeActionApiVersion", "RegisterStatusBuffNativeActionV1", "UnregisterStatusBuffV1", "LmcPolicy.DecideStatus", "Player.MaxBuffs", "drawObservation=not-instrumented")) and "PublishStatusBuffRowsV1" not in status and "IsStatusBuffPanelOpenV1" not in status, "Optional native action registration without panel polling")
require("public override bool RightClick" in status_buff and "return false;" in status_buff and "RequestStatusToggle" in status_buff and "override bool PreDraw" not in status_buff and "override void PostDraw" not in status_buff, "Native status right-click and inherited draw")
require("UseLegacyLauncherIcon" in launcher and "icon.SetImage" in launcher and "icon.Width.Set(30, 0)" in launcher and "ItemID.BluePhaseblade" in launcher, "Small icon default and legacy appearance")
require(png_size("Common/Status/LiveConfigStatusBuff.png") == (30, 30) and (root / "Common/Status/LiveConfigStatusBuff.png").read_bytes() == (root / "icon_small.png").read_bytes(), "Exact small icon copy")
require((root / "docs/test_lmc_policy.py").is_file() and "Unexpected LMC policy cases" in read("docs/lmc_policy_tests.cs.txt"), "Independent LMC policy fixtures")
for lang in ("en-US", "zh-Hans"):
    loc = read("Localization/Config/" + lang + "_Mods.LiveModConfig.hjson")
    require(all(token in loc for token in ("UseLegacyLauncherIcon:", "ShowStatusBuff:", "ShowOwnSettings:", "LiveConfigStatusBuff:", "MetadataErrors:", "Statistics:", "States:")), lang + ": LMC status and statistics localization")
require(standard_hash == "0aa6fa5a704fdcb9840795c4a5de8414f63c8694", "Canonical five-mod standard blob")
# Shared owned UI icon renderer; other native item sprites remain unchanged.
rounded_raw = (root / "Common/UI/RoundedIconGeometry.cs").read_bytes()
require(hashlib.sha1(b"blob " + str(len(rounded_raw)).encode() + b"\0" + rounded_raw).hexdigest() == "b51802a587a97bd3bd576927d7fc5a72fcd07aaf", "Shared rounded icon RoundedIconGeometry.cs blob")
rounded_raw = (root / "Common/UI/RoundedIcon.cs").read_bytes()
require(hashlib.sha1(b"blob " + str(len(rounded_raw)).encode() + b"\0" + rounded_raw).hexdigest() == "8a7eefa1d4d0cde286b3da78fa39c757a064b4f5", "Shared rounded icon RoundedIcon.cs blob")
rounded_raw = (root / "docs/rounded_icon_tests.cs.txt").read_bytes()
require(hashlib.sha1(b"blob " + str(len(rounded_raw)).encode() + b"\0" + rounded_raw).hexdigest() == "a3c36ebe50608b5ff85efd5986c8bde43731909b", "Shared rounded icon rounded_icon_tests.cs.txt blob")
rounded_raw = (root / "docs/test_rounded_icons.py").read_bytes()
require(hashlib.sha1(b"blob " + str(len(rounded_raw)).encode() + b"\0" + rounded_raw).hexdigest() == "808127ae3e04f479e83b1b2fad5f70e0b2309d47", "Shared rounded icon test_rounded_icons.py blob")
require("new RoundedIconElement(asset)" in ui_state and "icon.Width.Set(30, 0)" in ui_state and "icon.Height.Set(30, 0)" in ui_state and "mod.SmallModIcon" in ui_state and "Mod.PlaceholderModIcon" in ui_state and "new UIImage(TextureAssets.Trash)" in ui_state, "Rounded mod list icons with unchanged native search clear and real asset fallback")
require("lockButton.Left.Set(-216, 1)" in ui_state and "resetLayout.Left.Set(-108, 1)" in ui_state and "new Rectangle(thumbX, y - 9, thumbWidth, 18), Color.Black" in row and "new Rectangle(thumbX + 1, y - 8, thumbWidth - 2, 16), Color.White" in row, "Right toolbar and black outlined white slider thumb")
require("RegisterTooltipCatalog" in api and "RegisterTooltipCatalog" in read("Common/Discovery/ScalarEditorRegistry.cs") and "catalogs.Clear()" in read("Common/Discovery/ScalarEditorRegistry.cs") and "tooltipCatalog?.Update" in row and "tooltipCatalog.Text" in row and "Keys.PageUp" in read("Common/UI/TooltipCatalogPager.cs"), "Bounded metadata-only hover catalog paging")
require("RegisterTextPalette" in api and "RegisterTextPalette" in read("Common/Discovery/ScalarEditorRegistry.cs") and "RefreshPalette()" in row and "ScalarEditorRegistry.TextPalette(config.Mod, config, entry.Member.Name)" in row and "numericInput.HAlign = 0" in row and "ConfigControlFrame.Draw" in row and "PaletteCaption" in read("Common/UI/NumericInput.cs") and "Size = 22, Border = 2" in read("Common/UI/ConfigControlFrame.cs"), "Scoped linked text palette and shared rounded control styling")
require(row.count("numericInput.HAlign = 0;") == 2 and row.count("numericInput.Left.Set(0, 0);") == 2 and "numericInput.Width.Set(-28, 1)" in row and "swatch.HAlign = 1f" in row and "HAlign = 0.5f," in read("Common/UI/NumericInput.cs") and "leftAligned" not in row and "leftAligned" not in read("Common/UI/NumericInput.cs"), "Left outer editor and right swatch with centered input text")
require("TooltipCatalogPage.Decorate" in read("Common/UI/TooltipCatalogPager.cs") and "GetPublishIdLocal" in read("Common/UI/TooltipCatalogPager.cs") and "mod.DisplayName" in read("Common/UI/TooltipCatalogPager.cs") and "page.Render(display)" in read("Common/UI/TooltipCatalogPager.cs"), "Identity-separated local rich catalog captions")
require('3854015368UL => "EquipmentVanitySwitch"' in read("Common/UI/TooltipCatalogPager.cs"), "Published EVS rich-text local alias")
# Shared canonical localization lint (read-only, never rewrite translations).
for loc in sorted((root / "Localization").rglob("*.hjson")):
    for issue in localization_issues(loc.read_bytes()):
        require(False, f"{loc.relative_to(root)}: {issue}")
# Shared config order and provider value presentation.
ordered_config = read("Common/LiveModConfigClientConfig.cs")
require(ordered_config.rfind('[Header("StatusDisplay")]') < ordered_config.rfind('[Header("Diagnostics")]') and ordered_config.rfind('[Header("Diagnostics")]') == ordered_config.rfind("[Header(") and ordered_config.index("public bool DebugMode") > ordered_config.index("public bool ShowStatusBuff"), "Shared final status and diagnostics sections")
for lang in ("en-US", "zh-Hans"):
    loc = read("Localization/Config/" + lang + "_Mods.LiveModConfig.hjson")
    require('Diagnostics: "[i:3123]' in loc and 'StatusDisplay: "[i:395]' in loc and 'General: "[i:509]' in loc, lang + ": shared icons")
value_palette_raw = (root / "Common/UI/SeriesValueColor.cs").read_bytes()
require(hashlib.sha1(b"blob " + str(len(value_palette_raw)).encode() + b"\0" + value_palette_raw).hexdigest() == "15711ae3236ea37cd24b91aebbc68494b785f4c8", "Shared provider value palette")
require("SeriesValueColor.ForOwner(source.Mod.Name, new Color(179, 231, 213))" in read("Common/UI/ReadOnlyPanelRow.cs"), "Read-only values use selected provider palette")

debug_log = read("Common/Systems/DebugLog.cs")
require(all(t in debug_log for t in ("[LMC][DIAGNOSTICS][EVENT] event=", "[LMC][DIAGNOSTICS][SCAN]", "now - time < 3000", "FileLimit = 256", "LogText(target)")), "Bounded metadata-only LMC debug file evidence")
require("ShowSourceMod = true" in read("Common/LiveModConfigClientConfig.cs") and "LmcStatistics.StatusSummary()" in read("Common/UI/LauncherUIState.cs") and "LmcStatistics.StatusSummary()" in status_buff and "Mod.DisplayName" not in status_buff, "Shared launcher/status summary and no self footer")
require("internal const int SeriesTooltipContract = 1;" in read("Common/Status/LiveConfigStatusBuff.cs"), "Reviewed local tooltip presentation capability")
# Ten baseline ordinary rows (including ShowSourceMod), plus the welcome preference.
require("public bool ShowWelcomeMessage = true;" in theme_config, "Default local welcome")
require("GetServerConfigGuestEditV1" in read("Common/Editing/ConfigAccess.cs") and "RestrictServerConfigChanges" in read("Common/Editing/ConfigAccess.cs") and "ConfigAccess.CanEditMember" in read("Common/Discovery/ConfigDiscovery.cs"), "Explicit series capability and member protection")
require('[c/E3C989:{L("Greeting")}]' in read("Common/WelcomePlayer.cs"), "Collection-gold welcome greeting")
# F.2 layout and declaration contracts. Static checks, not target rendering evidence.
layout_raw = (root / "Common/UI/ReadOnlyStatisticsLayout.cs").read_bytes()
require(hashlib.sha1(b"blob " + str(len(layout_raw)).encode() + b"\0" + layout_raw).hexdigest() == "9586acd2173d971f04027d0778a1c613cfc50ef6", "Shared full statistics layout")
require("ReadOnlyStatisticsLayout.GroupRows(rows)" in ui_state and "ReadOnlyStatisticsLayout.Section" in ui_state and
        "Height.Set(64, 0)" in read_only_row and "SetPadding(5)" in read_only_row and
        "ReadOnlyStatisticsLayout.Band(value, 27, 27)" in read_only_row and
        "ReadOnlyStatisticsLayout.Band(heading, 4, 26)" in read_only_section,
        "Full read-only bands and grouping")
require(ordered_config.index("public bool ShowStatusBuff") < ordered_config.index("public bool ShowSourceMod") <
        ordered_config.index("public bool SafeMode") < ordered_config.index("public bool DebugMode") and
        '[Header("Appearance")]' not in ordered_config and '[Header("Safety")]' not in ordered_config,
        "Status display includes ownership and safety; no empty sections")
semantic = read("Common/UI/DeclaredPresentation.cs")
require(all(t in semantic for t in ("FF6E6E", "F0A66E", "7DDC9B", "DeclaredPresentationKind.Risk",
        "DeclaredPresentationKind.Performance", "DeclaredPresentationKind.Maintained")) and
        "entry.UnverifiedCustomEditor || declared.Kind == DeclaredPresentationKind.Risk" in row and
        "declared.Heading" in row and "providerHeading" in read("Common/UI/TooltipText.cs"),
        "Independent source semantics and consumer risk")
require("LmcPolicy.OwnerOrder(c.Config.Mod.Name)" in ui_state and all(
        ('"' + owner + '" => ' + str(index)) in policy for index, owner in enumerate(
            ("LiveModConfig", "SummonBuffManager", "MovementSpeedLimiter", "ProjectileEffectOpacity", "EquipmentVanitySwitch"))),
        "Series priority only in sidebar ordering")
require("Report(" not in debug_log and "[LMC][DIAGNOSTICS][STATE]" in debug_log and
        "DebugLog.ObserveToggle()" in ui_system, "Log-only automatic diagnostics; explicit failure notice retained")
require("WelcomeDelayTicks = 30" in read("Common/WelcomePlayer.cs") and
        "[c/AAAAAA:- v{Mod.Version}]" in read("Common/WelcomePlayer.cs") and
        "PlayerDisconnect()" in read("Common/WelcomePlayer.cs"), "Deferred welcome lifecycle")

# F.4 native transaction and consumer contracts (runtime acceptance remains separate).
editor = read("Common/Editing/ConfigEditor.cs")
require(all(t in editor for t in ("GeneratePopulatedClone", "SaveChanges", "ConfigTransactionPolicy.ApplyTargets",
        "CaptureChanges(config, pending", "ConfigTransactionPolicy.Observed", "ClearSeriesPermissionCache")),
        "Native clone, complete default target validation and observed request")
require("Main.ingameOptionsWindow" in ui_system and "LmcPolicy.CanInteract" in ui_system and
        "CanInteract(state.FocusedInput)" in row, "Shared modal and owned-input context")
require("discoveredCulture" in ui_state and "lastCulture" in read("Common/UI/TooltipCatalogPager.cs"),
        "Language-aware presentation caches")
require("ReadOnlyPayloadPolicy.TryCopy" in read("Common/Discovery/ReadOnlyPanelRegistry.cs"),
        "Validated copied V1 payload")

typed_raw = (root / "Common/UI/StatisticsRows.cs").read_bytes()
require(hashlib.sha1(b"blob " + str(len(typed_raw)).encode() + b"\0" + typed_raw).hexdigest() == "ad5ac30f1b7da341b78a1c86550a9796f988ac37", "Shared V2 statistics source")
require(all(t in api for t in ("GetStatisticsApiVersionV2", "GetStatisticsRowsV2", "GetReadOnlyPanelApiVersionV2", "RegisterReadOnlyPanelV2")), "Additive V2 statistics and panel")
require("StatisticsRows.TryCopy" in read("Common/Discovery/ReadOnlyPanelRegistry.cs") and "StatisticsRows.Hex" in read_only_row, "Typed validation and palette")
require(theme_config.count("[CustomModConfigItem(typeof(IntegerPrecisionElement))]") == 2 and "ScalarEditorRegistry.Register(this, typeof(IntegerPrecisionElement), typeof(int))" in api, "Own native precision and scalar compatibility")
require(all(token in row for token in ("NumericStepWidth = 22f", "NumericStepReserve = 48f", "numericInput.Left.Set(-NumericStepReserve, 0)", "button.Height.Set(TopBandHeight, 0)", "slider.Left.Set(0, 0)", "slider.Width.Set(0, 1)")), "Upper-band numeric input and step controls")
for rel, digest in (("Common/UI/NativeIntegerPrecision.cs", "4d823604dc55adc60d6ba30d98954f41e90ebfd1"), ("Common/UI/IntegerPrecisionPolicy.cs", "d1b97fc832b3c71988073bd78a862f760766ff43"), ("Common/UI/NativePrecisionLabel.cs", "dbf18e2f02b432643682bf3c832f4f0651710c9b")):
    raw = (root / rel).read_bytes()
    require(hashlib.sha1(b"blob " + str(len(raw)).encode() + b"\0" + raw).hexdigest() == digest, "Shared native precision " + rel)
require("LauncherVisibility = LauncherVisibilityMode.InventoryOnly" in theme_config and
        "legacyShow == false ? LauncherVisibilityMode.Hidden" in theme_config and
        "public bool SafeMode = true;" in theme_config and "public bool ShowStatusBuff = true;" in theme_config and
        "public int LauncherX = -1;" in theme_config and "public int LauncherY = -1;" in theme_config,
        "Launcher migration and explicit default initialization")
require("!config.AnchorLauncherToInventory" in read("Common/UI/IntegerPrecisionElement.cs"), "Automatic launcher anchor guards manual coordinates")
require("SeriesConfigControls.IsVisibilityBatch(config, member)" in read("Common/Discovery/ConfigDiscovery.cs") and
        "SeriesConfigControls.CanAdjust(config, current.Member)" in editor and
        "SeriesConfigControls.NextBatchChoice" in row and "RefreshDependency();" in row,
        "Scoped series linked controls, native transaction recheck and editor state")
from native_section_contract import audit_native_sections
contract_raw = (root / "docs/native_section_contract.py").read_bytes()
require(hashlib.sha1(b"blob " + str(len(contract_raw)).encode() + b"\0" + contract_raw).hexdigest() == "47d67acd677d7478562d829e75b70b7d373bc0b3", "Canonical native section contract")
errors.extend(audit_native_sections(root, "LiveModConfig"))
require("ReadOnlyPayloadPolicy.ValueHoverLine(ReadOnlySection.SafeCaption(formatted), ValueHex())" in read_only_row, "Read-only hover omits empty color tags")
# Icon v3 publication assets: exact original bytes, including sibling documentation copies.
for rel, expected_blob in {
    "docs/assets/movement_speed_limiter/icon.png": "fc3133c99785fbc09cc1e164ff7826844c9aff05",
    "docs/assets/movement_speed_limiter/icon_small.png": "87a215f8d0781dd99eef5dbc27250c72716d397b",
    "docs/assets/movement_speed_limiter/icon_workshop.png": "74176d7a3d01ede25ad8dfd7ad5a13b4d3868dbc",
    "icon.png": "371a340efd5995f6f1715fc8d349f78df4699382",
    "icon_small.png": "cb0f0dc2215988b149c98e4f996fcb32f44d4fc0",
    "icon_workshop.png": "8573f86510be9bd3ca427550fc6fb708b7c23d8b",
    "docs/assets/opacity_transparency_controller/icon.png": "3613e2ae7b4fe15b61da60f0538aa2076c7bab26",
    "docs/assets/opacity_transparency_controller/icon_small.png": "da56d539b27cfe9b07a02875729d9b69dbe62650",
    "docs/assets/opacity_transparency_controller/icon_workshop.png": "819311cb3375849589a8f591b3c2461fc76f880c",
    "docs/assets/equipment_vanity_switch/icon.png": "1652bc577facbf2a39017af6490bd6a8979ad66d",
    "docs/assets/equipment_vanity_switch/icon_small.png": "a95762f29f3867a9940b36cbc308f3c64084a101",
    "docs/assets/equipment_vanity_switch/icon_workshop.png": "36a63fc9c56679ce92b8fcbabefb7c4e1722f8e9",
    "docs/assets/summon_buff_manager/icon.png": "cf14505d16ddf9ed66485766dbd17ef5ea04219b",
    "docs/assets/summon_buff_manager/icon_small.png": "821d0e38ab76febcc034245a780608a2c163059f",
    "docs/assets/summon_buff_manager/icon_workshop.png": "39a2592c209df7d5f9bdde1b9cbdc59c4c1e6169",
    "Common/Status/LiveConfigStatusBuff.png": "cb0f0dc2215988b149c98e4f996fcb32f44d4fc0",
}.items():
    asset = root / rel
    raw = asset.read_bytes() if asset.is_file() else b""
    size = 512 if rel.endswith("icon_workshop.png") else 80 if rel.endswith("/icon.png") or rel == "icon.png" else 30
    require(raw[:8] == b"\x89PNG\r\n\x1a\n" and len(raw) >= 24 and
            int.from_bytes(raw[16:20], "big") == size and int.from_bytes(raw[20:24], "big") == size and
            hashlib.sha1(b"blob " + str(len(raw)).encode() + b"\0" + raw).hexdigest() == expected_blob,
            "Icon v3 exact asset " + rel)
    if rel.startswith("docs/assets/") and rel.endswith("/icon_small.png"):
        require(readme.count(rel) == 1, "Sibling icon reference " + rel)
require(not any((root / "docs").glob("assets_*")) and not (root / "docs/assests").exists(), "Canonical docs/assets paths")
historical_launcher = root / "docs/assets/hud/icon_44x86_hud_launcher_v2.png"
raw = historical_launcher.read_bytes() if historical_launcher.is_file() else b""
require(hashlib.sha1(b"blob " + str(len(raw)).encode() + b"\0" + raw).hexdigest() == "af38adc95a64ddc692bc62862fc8749ac3ca1b4a", "Retain original v2 launcher history")
from publication_contract import audit_publication
publication_raw = (root / "docs/publication_contract.py").read_bytes()
require(hashlib.sha1(b"blob " + str(len(publication_raw)).encode() + b"\0" + publication_raw).hexdigest() == "9c88277f64a21df1ca162aba37542db254d14116", "Canonical publication contract")
errors.extend(audit_publication(root, "LiveModConfig"))
for error in errors:
    print("ERROR:", error)
if errors:
    raise SystemExit(1)
print("Static checks passed; compilation, visual review and package inspection remain separate.")
