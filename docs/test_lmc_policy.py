"""Compile the actual pure LMC policy (no game or NuGet dependency)."""
from pathlib import Path
import re
import shutil
import subprocess
import tempfile

root = Path(__file__).resolve().parents[1]
dotnet = shutil.which("dotnet")
if not dotnet:
    raise SystemExit("Install .NET SDK 8 or later to run the C# policy tests.")
sdks = subprocess.check_output([dotnet, "--list-sdks"], text=True)
majors = [int(m.group(1)) for m in re.finditer(r"^(\d+)\.", sdks, re.M)]
if not majors or max(majors) < 8:
    raise SystemExit(".NET SDK 8 or later is required.")
with tempfile.TemporaryDirectory(prefix="lmc_policy_tests_") as directory:
    p = Path(directory)
    (p / "Tests.csproj").write_text(
        '<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup>'
        '<OutputType>Exe</OutputType>'
        f'<TargetFramework>net{max(majors)}.0</TargetFramework>'
        '<RestoreIgnoreFailedSources>true</RestoreIgnoreFailedSources>'
        '</PropertyGroup></Project>\n', encoding="utf-8")
    shutil.copyfile(root / "Common/Diagnostics/LmcPolicy.cs", p / "LmcPolicy.cs")
    shutil.copyfile(root / "Common/UI/DeclaredPresentation.cs", p / "DeclaredPresentation.cs")
    shutil.copyfile(root / "Common/UI/ReadOnlyStatisticsLayout.cs", p / "ReadOnlyStatisticsLayout.cs")
    shutil.copyfile(root / "docs/read_only_layout_stubs.cs.txt", p / "LayoutStubs.cs")
    for source in ("Common/Editing/ConfigTransactionPolicy.cs", "Common/Editing/NumericSpec.cs",
                   "Common/Editing/AdditionalValueTypes.cs", "Common/Discovery/ConfigDescriptor.cs",
                   "Common/Discovery/ReadOnlyPayloadPolicy.cs", "Common/UI/TooltipCatalogPage.cs",
                   "Common/UI/ReviewedHudCopies.cs"):
        shutil.copyfile(root / source, p / Path(source).name)
    shutil.copyfile(root / "docs/config_policy_stubs.cs.txt", p / "ConfigStubs.cs")
    shutil.copyfile(root / "docs/lmc_policy_tests.cs.txt", p / "Program.cs")
    subprocess.run([dotnet, "run", "--project", str(p / "Tests.csproj"),
                    "--configuration", "Release"], check=True, cwd=p)
