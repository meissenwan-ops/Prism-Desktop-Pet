# Building Prism · 构建 Prism

[English](#english) · [简体中文](#简体中文) · [Rights / 版权](RIGHTS.md) · [Changes / 更新记录](CHANGELOG.md)

## English

Use the source archive for a particular release, or check out its tag. Start in the repository root with Python 3.10+ (replace `python` with `python3` if needed). The build uses the Python standard library. No previous releases, private developer paths or adoption records are required.

| Goal | Command | Result |
| --- | --- | --- |
| Run offline | `python tools/build.py web` | Open `build/Prism.html`. The archive is in `dist/`. |
| Try the hosted layout locally | `python tools/build.py site` then `python -m http.server 8000 --bind 127.0.0.1 --directory docs` | Visit [English](http://127.0.0.1:8000/?lang=en) or [简体中文](http://127.0.0.1:8000/?lang=zh). |
| Windows | `python tools/build.py windows` | On Windows with .NET Framework 4.8 and its WPF compiler, open `build/Prism.exe`. |
| Linux preview | `python tools/build.py linux` | Extract the tarball. Run `./Prism` inside the Prism directory with Python 3, PyGObject, GTK 3 and WebKitGTK 4.1. |
| macOS preview | `python tools/build.py macos` | Use Zig 0.14.1 on PATH or set `ZIG` to its executable. Builds a universal app with no Developer ID signature or Apple notarization. |
| Everything | `python tools/build.py all` | On Windows with Zig and .NET, produces four archives in `dist/` and refreshes the Pages entry point. |

### Where to look

- [Web](src/web) contains the adoption template, language and input logic, texture loading and canvas rendering. [Linux](src/linux) and [macOS](src/macos) host the self-contained web build. The preview images live in [previews](src/web/previews). The two [animation sheets](docs/animation) are served directly online and embedded for offline builds.
- [Windows](src/windows) is a separate WPF implementation. Start with `Gift.cs` and `Prism.cs`. `SpinInput.cs` handles rotation and `EyeTracking.cs` animates the gaze. The build compiles all 51 PNG resources and the icon.
- [Download page](docs/download) is maintained separately. Edit the game in `src/web` and regenerate `docs/index.html` with the site command. [Guides](guides) ship in every archive.
- The [rights notice](RIGHTS.md) applies to the published code and artwork.

### Tests and releases

Run `python tools/windows.py --verify` on Windows to exercise the app with isolated profiles. For browser tests, first build `site web`, then install Node.js and the test-only dependencies below. Set `CHROME` to an installed Chrome executable if preferred. The desktop bridge tests simulate the host and do not confirm Mac or Linux window behavior on hardware.

```sh
python tools/build.py site web
npm install --no-save --package-lock=false playwright-core@1.66.1
npx playwright-core install chromium webkit
node tests/web/startup.cjs
node tests/web/startup.cjs wk
node tests/web/languages.cjs
node tests/web/languages.cjs wk
node tests/web/colors.cjs
node tests/web/colors.cjs wk
```

The main poses use 576 × 624 frames. Blue Pom uses 384 × 416 rotation frames. Brief action sequences still use the compact sprite sheets. The color tests cover independent adjustments, explicit confirmation and legacy profiles.

For each public update, increment `VERSION`, the Windows and Mac version metadata, the guides, both READMEs and the download page. Rebuild and test before tagging the release commit with a fresh `vMAJOR.MINOR.PATCH` tag. Attach the four packages and publish their SHA-256 values in the release notes. Keep older tags and downloads intact.

## 简体中文

下载对应版本的源码，解压后在根目录运行命令。需要 Python 3.10 或更高版本，打包只用 Python 标准库。上表列出了各平台命令。第一次研究时建议先运行 `python tools/build.py web`，打开 `build/Prism.html` 即可体验。在线版运行 `python tools/build.py site`，再按上表启动本地服务。

- [网页版](src/web)包含领养界面、语言切换、交互和绘制逻辑。[Linux](src/linux) 和 [macOS](src/macos) 窗口复用网页版。六张小图先显示，随后加载常用姿态（576 × 624）、毛球转身（384 × 416）及短动作的[图集](docs/animation)。离线版把图集打包进同一个 HTML。
- [Windows 版](src/windows)使用 .NET Framework 4.8 和 WPF。从 `Gift.cs` 和 `Prism.cs` 开始阅读，旋转看 `SpinInput.cs`，视线追踪看 `EyeTracking.cs`。用 `python tools/windows.py --verify` 可在独立的测试目录中验证领养和互动。
- macOS 通用包需要 Zig 0.14.1，可放到 PATH 或将 `ZIG` 指向可执行文件。Linux 桌面运行需要 Python 3、PyGObject、GTK 3 和 WebKitGTK 4.1。两个桌面版均为预览版，仍需真机验证。
- 浏览器测试按上方命令运行，覆盖慢网、加载失败、重试、双语界面、触屏、变身和模拟桌面窗口通信。下载页单独维护在 [docs/download](docs/download)，修改游戏请编辑 [src/web](src/web) 后重新构建。
- 每次正式更新都递增版本号，独立提交并创建新标签和发布页，保留旧版本。构建产物在 `dist/`，校验值见发布说明。

公开资料供阅读和研究，详见[版权说明](RIGHTS.md)。
