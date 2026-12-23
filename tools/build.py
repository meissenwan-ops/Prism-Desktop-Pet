"""Build Prism from this checkout. Outputs stay under build/ and dist/."""
from pathlib import Path
import argparse
import base64
import hashlib
import io
import os
import plistlib
import subprocess
import sys
import tarfile
import zipfile

root = Path(__file__).resolve().parents[1]
src = root / "src"
build = root / "build"
dist = root / "dist"
version = (root / "VERSION").read_text().strip()


def read(path):
    return path.read_text(encoding="utf8")


def web(online=False):
    template = read(src / "web/index.html")
    code = "\n".join(read(src / "web" / file) for file in ("prism.js", "render.js"))
    html = template.replace("/*GAME*/", code)

    def inline(path):
        return "data:image/webp;base64," + base64.b64encode(path.read_bytes()).decode()

    for name in ("spring", "blue", "pink", "frost", "snow", "pom"):
        html = html.replace("__" + name.upper() + "__", inline(src / "web/previews" / (name + ".webp")))
    if online:
        html = html.replace("img-src data:", "img-src 'self' data:")
    for token, name in [("__SPRITES__", "poses"), ("__TURN__", "turn2"), ("__DETAIL__", "detail")]:
        path = Path("animation") / (name + ".webp")
        source = path.as_posix() if online else inline(root / "docs" / path)
        html = html.replace(token, source)
    output = root / "docs/index.html" if online else build / "Prism.html"
    output.write_bytes(html.encode())
    return html.encode()


def guides(platform):
    for language, filename in [("en", "README.txt"), ("zh-CN", "使用说明.txt")]:
        text = read(root / "guides" / f"{platform}.{language}.md")
        if not text.startswith(f"Prism {version}\n"):
            raise ValueError("Guide and VERSION are inconsistent")
        yield filename, text.encode("utf-8-sig"), 0o644


def archive(platform, entries):
    entries += list(guides(platform))
    if platform == "Linux":
        package = dist / "Prism-Linux.tar.gz"
        with tarfile.open(package, "w:gz") as bundle:
            for name, data, mode in entries:
                info = tarfile.TarInfo("Prism/" + name)
                info.size, info.mode = len(data), mode
                bundle.addfile(info, io.BytesIO(data))
    else:
        package = dist / f"Prism-{platform}.zip"
        with zipfile.ZipFile(package, "w") as bundle:
            for name, data, mode in entries:
                info = zipfile.ZipInfo(name)
                info.create_system = 3
                info.external_attr = (mode | 0o100000) << 16
                bundle.writestr(info, data, compress_type=zipfile.ZIP_DEFLATED, compresslevel=7)
    print(hashlib.sha256(package.read_bytes()).hexdigest(), package.name, sep="  ")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("targets", nargs="+", choices=["site", "web", "windows", "macos", "linux", "all"])
    targets = set(parser.parse_args().targets)
    build.mkdir(exist_ok=True)
    dist.mkdir(exist_ok=True)
    if "all" in targets:
        targets = {"site", "web", "windows", "macos", "linux"}
    if "site" in targets:
        web(online=True)
    if targets - {"windows", "site"}:
        html = web()
    if "web" in targets:
        archive("Web", [("Prism.html", html, 0o644)])
    if "linux" in targets:
        compile(read(src / "linux/Prism.py"), "Prism", "exec")
        archive("Linux", [
            ("Prism", (src / "linux/Prism.py").read_bytes(), 0o755),
            ("index.html", html, 0o644),
            ("icon.png", (src / "linux/icon.png").read_bytes(), 0o644)])
    if "macos" in targets:
        subprocess.run([sys.executable, root / "tools/mac.py"], check=True)
        info = (src / "macos/Info.plist").read_bytes()
        if plistlib.loads(info)["CFBundleShortVersionString"] != version:
            raise ValueError("Info.plist and VERSION are inconsistent")
        prefix = "Prism.app/Contents/"
        archive("macOS-Universal", [
            (prefix + "Info.plist", info, 0o644),
            (prefix + "MacOS/Prism", (build / "mac/Prism").read_bytes(), 0o755),
            (prefix + "Resources/index.html", html, 0o644),
            (prefix + "Resources/Prism.icns", (src / "macos/Prism.icns").read_bytes(), 0o644)])
    if "windows" in targets:
        if f'AssemblyVersion("{version}.0")' not in read(src / "windows/Info.cs"):
            raise ValueError("Assembly version and VERSION are inconsistent")
        subprocess.run([sys.executable, root / "tools/windows.py"], check=True)
        archive("Windows", [("Prism.exe", (build / "Prism.exe").read_bytes(), 0o755)])


if __name__ == "__main__":
    main()
