"""Build the Windows desktop app and optionally run its isolated test harness."""
from pathlib import Path
import os
import subprocess
import sys
import tempfile

root = Path(__file__).resolve().parents[1]
src = root / "src/windows"
build = root / "build"
build.mkdir(exist_ok=True)
verify = "--verify" in sys.argv
out = Path(tempfile.mkdtemp(dir=build, prefix="test-")) if verify else build
dotnet = Path(os.environ["WINDIR"]) / "Microsoft.NET"
framework = next(dotnet / f / "v4.0.30319" for f in ("Framework64", "Framework")
                 if (dotnet / f / "v4.0.30319/csc.exe").is_file())
assets = sorted((src / "assets").glob("*.png"))
if len(assets) != 51:
    raise ValueError("Expected 51 PNG resources")
exe = out / "Prism.exe"
args = [framework / "csc.exe", "/nologo", "/target:winexe", "/optimize+", "/codepage:65001",
        f"/out:{exe}", f"/win32icon:{src / 'assets/prism.ico'}",
        "/reference:System.Security.dll", "/reference:System.Windows.Forms.dll",
        "/reference:System.Drawing.dll", f"/reference:{framework / 'System.Xaml.dll'}"]
args += [f"/reference:{framework / 'WPF' / name}.dll"
         for name in ("PresentationCore", "PresentationFramework", "WindowsBase")]
args += [f"/resource:{asset},{asset.stem}" for asset in assets]
args += sorted(src.glob("*.cs"))
if verify:
    args += ["/define:CHECK", *sorted((root / "tests/windows").glob("*.cs"))]
subprocess.run(args, check=True)
if verify:
    subprocess.run([exe, "--verify"], check=True, timeout=120)
    print("Windows tests passed")
