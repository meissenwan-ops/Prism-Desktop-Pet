**English**　·　[简体中文](README.zh-CN.md)

<p align="center"><a href="https://meissenwan-ops.github.io/Prism-Desktop-Pet/download/?lang=en"><img src="docs/download/banner-en.png" width="100%" alt="Prism · A fluffy desktop whale"></a></p>

<p align="center">
  <a href="https://github.com/meissenwan-ops/Prism-Desktop-Pet/releases/latest/download/Prism-Windows.zip"><img width="166" alt="Download for Windows" src="docs/download/windows-en.png"></a>
  <a href="https://github.com/meissenwan-ops/Prism-Desktop-Pet/releases/latest/download/Prism-macOS-Universal.zip"><img width="166" alt="Download the macOS preview" src="docs/download/mac-en.png"></a>
  <a href="https://github.com/meissenwan-ops/Prism-Desktop-Pet/releases/latest/download/Prism-Linux.tar.gz"><img width="166" alt="Download the Linux preview" src="docs/download/linux-en.png"></a>
  <a href="https://meissenwan-ops.github.io/Prism-Desktop-Pet/?lang=en"><img width="166" alt="Try Prism online" src="docs/download/web-en.png"></a>
</p>

<p align="center"><a href="https://meissenwan-ops.github.io/Prism-Desktop-Pet/download/?lang=en"><b>Choose your platform</b></a>　·　<a href="https://meissenwan-ops.github.io/Prism-Desktop-Pet/download/Prism-demo-en.mp4">13-second demo</a>　·　<a href="https://github.com/meissenwan-ops/Prism-Desktop-Pet/releases/latest/download/Prism-Web.zip">Offline web edition</a>　·　<a href="https://github.com/meissenwan-ops/Prism-Desktop-Pet/issues/1">Feedback</a></p>

**Prism** is a little desktop whale that follows your cursor with its eyes. Drag it across the screen to leave a trail of bubbles, or triple-click to meet two sleepy dragons and a tiny ball of fluff in a knitted hat.

**[v1.10.0](https://github.com/meissenwan-ops/Prism-Desktop-Pet/releases/tag/v1.10.0)**　Tune each whale color separately and review all three before you lock them in. **Only Blue Pom turns 360°.** Right-drag sideways or press and hold on a touchscreen to find its little bunny tail.

[Browse the source](src) · [Build and test](BUILDING.md) · [Changelog](CHANGELOG.md) · [Rights](RIGHTS.md)

Choose English or Simplified Chinese during adoption. To switch later, right-click Prism or open **•••** in the browser. Your name, colors and current form stay the same.

## Get started

[Try Prism in your browser](https://meissenwan-ops.github.io/Prism-Desktop-Pet/?lang=en) on a phone, tablet or computer. No account required. For a floating companion and scheduled greetings, choose a desktop build.

- **[Windows 10 and 11](https://github.com/meissenwan-ops/Prism-Desktop-Pet/releases/latest/download/Prism-Windows.zip)** · Unzip and open `Prism.exe`. Requires .NET Framework 4.8. Tested locally on Windows.
- **[macOS 12+ preview](https://github.com/meissenwan-ops/Prism-Desktop-Pet/releases/latest/download/Prism-macOS-Universal.zip)** · Unzip and open `Prism.app` on Apple silicon or Intel. This build has no Developer ID signature or Apple notarization. If macOS blocks it, try the browser edition.
- **[Linux preview](https://github.com/meissenwan-ops/Prism-Desktop-Pet/releases/latest/download/Prism-Linux.tar.gz)** · Extract the archive and run `./Prism` in the Prism folder. Requires Python 3, PyGObject, GTK 3 and WebKitGTK 4.1. X11 or XWayland is recommended.
- **[Offline browser edition](https://github.com/meissenwan-ops/Prism-Desktop-Pet/releases/latest/download/Prism-Web.zip)** · Unzip and open `Prism.html`. This edition stays in the browser tab and has no scheduled messages.

The Mac and Linux desktop windows still need testing on those systems. Each archive includes an English guide and a Chinese guide.

## One pet, four forms

<div align="center">
  <img src="media/spring.png" width="27%" alt="Spring Tide"><img src="media/blue.png" width="27%" alt="Deep Blue"><img src="media/pink.png" width="27%" alt="Blossom Pink">
  <p>Spring Tide　·　Deep Blue　·　Blossom Pink</p>
  <img src="media/frost.png" width="27%" alt="White dragon boy"><img src="media/snow.png" width="27%" alt="White dragon girl"><img src="media/pom.png" width="27%" alt="Blue Pom">
  <p>White dragon boy　·　White dragon girl　·　Blue Pom</p>
</div>

**Adopt your whale.** Select Spring Tide, Deep Blue and Blossom Pink in turn. The slider and
Reset affect only the selected look. The last one you pick becomes the
starting look each time you open Prism.

Enter a name (1–12 characters) and review the name and all three colors.
Go back to make changes, or tick the box and choose Confirm and lock.
You can switch among the saved colors at any time. Each local record
can be confirmed only once. Existing pets keep their name and colors.
Records do not sync across devices.

| Try this | What happens |
| --- | --- |
| Tap once, twice or three times | Wave, jump or change form. Triple-tap again to cycle back to the whale. |
| Scroll over the whale or tap **Color** | Switch colors. Spring Tide changes gradually while your whale rests. |
| Drag to the top of the screen | Release to bounce. Hold for one second before releasing to hover. |
| Right-drag or Shift-drag Blue Pom | Turn the toy through 360°. On touchscreens, hold and drag sideways or tap **Spin**. |
| Let a dragon rest | Watch it fall asleep and blow bubbles. Tap to wake it. After 90 seconds of inactivity, Prism returns to whale form. |

## While you work

Keep the desktop app running to receive a Spanish greeting at **9:30 AM** local time. Hover over Prism or the speech bubble for a translation in your chosen language. At **5:45 PM** on weekdays, Prism offers a little encouragement. Messages fade automatically.

<details>
<summary><b>Where does Prism save my choices?</b></summary>

Your adoption stays on this device, in the desktop profile or the current browser. Profiles do not sync across devices or editions. Clearing browser data, switching browsers or moving an offline file may require a new adoption.

</details>

<details>
<summary><b>Which file should I download?</b></summary>

Choose the archive for your operating system above. Starting with v1.9.1, the “Source code” archives include the application source, assets and build tools. Use the named Prism packages to run the desktop app. To update, quit the older app before starting the new one.

</details>

## Study the source

Explore [Windows](src/windows), [the browser game](src/web), [macOS](src/macos) and [Linux](src/linux). Run `python tools/build.py web` and open `build/Prism.html` to try it locally. [Build instructions](BUILDING.md) · [Tests](tests)

Meissen has made the source and artwork available for study. All rights reserved. [Read the permissions notice](RIGHTS.md).

## Tell Meissen what Prism should learn next

[Suggest a feature](https://github.com/meissenwan-ops/Prism-Desktop-Pet/issues/1) or give an idea you like a 👍. The creator periodically adds features requested in the feedback thread. English and Chinese are both welcome.

[Report a bug](https://github.com/meissenwan-ops/Prism-Desktop-Pet/issues/new?template=bug-en.yml) · [Release history](https://github.com/meissenwan-ops/Prism-Desktop-Pet/releases)

Downloading is public. Commenting requires a GitHub account. Please hide personal information in screenshots.
