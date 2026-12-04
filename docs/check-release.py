"""Static repository checks; run with Python 3 from any directory.

Not a tML build, HJSON parser, package inspector, or runtime test.
"""
from pathlib import Path
import re

root = Path(__file__).resolve().parents[1]
def read(path):
    return (root / path).read_text(encoding="utf-8")
def require(condition, message):
    if not condition:
        raise SystemExit("FAIL: " + message)
    print("OK: " + message)

build = dict(line.split(" = ", 1) for line in read("build.txt").splitlines() if " = " in line)
require(re.fullmatch(r"\d+\.\d+\.\d+", build.get("version", "")), "version format")
require(build.get("side") == "Client", "client-only metadata")
require(not any(build.get(key) for key in ("modReferences", "weakReferences")), "no external mod dependencies")
require(build.get("homepage") == "https://github.com/AnakinHuang/LiveModConfig", "source homepage")
require("MIT License" in read("LICENSE"), "MIT license")
require("## " + build["version"] + " " in read("CHANGELOG.md"), "version in changelog")
require("v" + build["version"] in read("README.md"), "version in README")
for pattern in ("docs/*", "*.csproj", "Properties/*", "bin/*", "obj/*", "*.tmod", ".git/*"):
    require(pattern in build["buildIgnore"].split(", "), "build exclusion " + pattern)

def keys(lang):
    path = "Localization/Config/" + lang + "_Mods.LiveModConfig.hjson"
    data = read(path)
    require(data.endswith("\n"), lang + " trailing newline")
    require(not re.search(r"^ +\w", data, re.M), lang + " tabs, not spaces")
    # This repository uses ordinary one-line values and two top-level groups.
    # Do not generalize this check to arbitrary HJSON syntax.
    group = ""
    result = []
    for line in data.splitlines():
        if not line.strip():
            continue
        if line == "}":
            group = ""
            continue
        key, sep, value = line.strip().partition(":")
        require(bool(sep), lang + " key syntax: " + key)
        if value.strip() == "{":
            group = key + "."
        else:
            result.append(group + key)
    require(len(set(result)) == len(result), lang + " unique keys")
    return result

require(keys("en-US") == keys("zh-Hans"), "matching localization keys and order")
for p in root.rglob("*.cs"):
    if any(part in {"bin", "obj", ".git"} for part in p.relative_to(root).parts):
        continue
    require(not re.search(r"^(<<<<<<<|=======|>>>>>>>)", p.read_text(encoding="utf-8"), re.M), "no merge markers: " + str(p.relative_to(root)))
print("Static checks passed; compile and runtime gates remain separate.")
