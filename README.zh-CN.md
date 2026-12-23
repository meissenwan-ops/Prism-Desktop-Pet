[English](README.md)　·　**简体中文**

<p align="center"><a href="https://meissenwan-ops.github.io/Prism-Desktop-Pet/download/?lang=zh"><img src="docs/download/banner.png" width="100%" alt="Prism 小鲸鱼 · 三种配色，四种形态 · 打开下载页"></a></p>

<p align="center">
  <a href="https://github.com/meissenwan-ops/Prism-Desktop-Pet/releases/latest/download/Prism-Windows.zip"><img width="166" alt="下载 Windows 版" src="docs/download/windows.png"></a>
  <a href="https://github.com/meissenwan-ops/Prism-Desktop-Pet/releases/latest/download/Prism-macOS-Universal.zip"><img width="166" alt="下载 macOS 预览版" src="docs/download/mac.png"></a>
  <a href="https://github.com/meissenwan-ops/Prism-Desktop-Pet/releases/latest/download/Prism-Linux.tar.gz"><img width="166" alt="下载 Linux 预览版" src="docs/download/linux.png"></a>
  <a href="https://meissenwan-ops.github.io/Prism-Desktop-Pet/?lang=zh"><img width="166" alt="在线试玩" src="docs/download/web.png"></a>
</p>

<p align="center"><a href="https://meissenwan-ops.github.io/Prism-Desktop-Pet/download/?lang=zh"><b>按设备选择下载</b></a>　·　<a href="https://github.com/meissenwan-ops/Prism-Desktop-Pet/releases/latest/download/Prism-Web.zip">网页离线包</a>　·　<a href="https://github.com/meissenwan-ops/Prism-Desktop-Pet/issues/1">给作者留言</a></p>

**[v1.10.0](https://github.com/meissenwan-ops/Prism-Desktop-Pet/releases/tag/v1.10.0)**　三套配色可以分别微调，核对名字和颜色后再一次锁定。**只有蓝帽毛球能转 360°**，按住右键或用手指长按，左右拖动找找它的兔尾巴。

[阅读源码](src) · [构建和测试](BUILDING.md#简体中文) · [更新记录](CHANGELOG.md) · [版权说明](RIGHTS.md)

**中英文切换**　领养时在右上角切换语言。领养后，右键点击桌宠或打开网页的「•••」菜单。切换语言会保留名字、三套配色和当前形态。[看 13 秒演示](https://meissenwan-ops.github.io/Prism-Desktop-Pet/download/Prism-demo.mp4) · [版本记录](https://github.com/meissenwan-ops/Prism-Desktop-Pet/releases)

**Prism 小鲸鱼** 会追着光标看，拖动时留下一串泡泡。每天 09:30 它用西语问早。到了工作日 17:45，它会探头说「快下班了，加油！」

Windows 版已在本机验证。Mac 和 Linux 为预览版，尚未真机验证。Mac 版未经 Apple 开发者签名和公证。

<details>
<summary><b>安装步骤与系统要求</b></summary>

- **Windows 10 / 11**　解压后双击 `Prism.exe`，需要 .NET Framework 4.8。
- **macOS 12 及以上**　Apple 芯片和 Intel 共用一个包。解压后打开 `Prism.app`。若系统拦截，可直接在线试玩。
- **Linux**　在解压出的 Prism 文件夹运行 `./Prism`，需要 Python 3、PyGObject、GTK 3 和 WebKitGTK 4.1。建议使用 X11 或 XWayland，部分桌面环境可能限制移动和置顶。
- **手机、平板和电脑浏览器**　点「在线试玩」，或解压网页离线包后打开 `Prism.html`。仅在页面内互动，无跨应用悬浮和定时问候。

</details>

<details>
<summary><b>关于领养和换色</b></summary>

依次点选春水流光、深蓝毛绒和浅樱粉。滑杆和重置只影响当前选中的一款。最后选中的配色是每次打开时的初始配色。

取一个 1 至 12 个字符的名字，核对名字和三套配色。可以返回修改。勾选核对框，再点「确认并锁定」。

同一份领养记录只能确认一次。之后可以随时切换三套配色，不能再调色或改名。旧记录保留原来的名字和颜色。

领养记录保存在当前设备或浏览器，不跨平台同步。清除网站数据、更换浏览器或文件位置可能需要重新领养。

</details>

## 一只鲸鱼，四种形态

<div align="center">
  <img src="media/spring.png" width="29%" alt="春水流光"><img src="media/blue.png" width="29%" alt="深蓝毛绒"><img src="media/pink.png" width="29%" alt="浅樱粉">
  <p>春水流光　·　深蓝毛绒　·　浅樱粉</p>
  <img src="media/frost.png" width="29%" alt="长发小龙男"><img src="media/snow.png" width="29%" alt="小龙女"><img src="media/pom.png" width="29%" alt="蓝帽毛球">
  <p>长发小龙男　·　小龙女　·　蓝帽毛球</p>
</div>

- **换外衣**　把光标移到鲸鱼上滚动滚轮。春水流光的绒毛会慢慢变色，做动作不会换掉你挑的外衣。
- **打招呼与变身**　轻点一下打招呼，双击让它跳起来。快速连点三下，鲸鱼就会变成小龙男。继续三击，依次遇见小龙女、蓝帽毛球，再回到鲸鱼。
- **找尾巴**　按右键左右拖动蓝帽毛球，或者按住 Shift 用左键拖动。松手三秒后，它会慢慢转回正面。触屏上可以长按后左右拖，也可以点「转一圈」。
- **搬家**　拖到屏幕顶端就松手，它会掉下来弹几下。停满一秒再松手，它会悬在那里。右键菜单可以调整大小、切换置顶或退出。
- **陪你工作**　小白龙会跟着光标看，困了就趴下吐泡泡，轻点就能叫醒。桌面版每天 09:30 用西语问早，悬停可看中文，周一至周五 17:45 给你打气。问候按当地时间显示，记得让程序保持运行。

## 你想让它学会什么？

欢迎在 [Prism 留言板](https://github.com/meissenwan-ops/Prism-Desktop-Pet/issues/1) 留下想法，也可以给喜欢的建议点个 👍。**作者会参考大家的留言，不定期把大家想要的功能加进新版本。**

下载无需登录。留言需要 GitHub 账号。遇到故障时可以 [单独报告问题](https://github.com/meissenwan-ops/Prism-Desktop-Pet/issues/new?template=bug.yml)，请写明系统和操作步骤，截图里记得遮住个人信息。

## 研究源码

从 v1.9.1 起，GitHub 每个新版的 Source code 压缩包包含应用源码、运行素材和构建工具。可以从 [Windows](src/windows)、[网页](src/web)、[macOS](src/macos)、[Linux](src/linux) 分别阅读。运行 `python tools/build.py web`，再打开 `build/Prism.html` 即可体验网页版。[构建指南](BUILDING.md#简体中文) · [测试](tests)

源代码和角色素材公开供阅读、研究。作者保留版权，暂未额外授权。[查看版权说明](RIGHTS.md)
