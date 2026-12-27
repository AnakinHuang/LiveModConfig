<div align="center">

<img src="icon.png" width="80" height="80" alt="Live Mod Config icon">

<h1 align="center"><picture><source media="(prefers-color-scheme: dark)" srcset="docs/assets/live_mod_config/title/dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/assets/live_mod_config/title/light.svg"><img src="docs/assets/live_mod_config/title/light.svg" width="486" alt="Live Mod Config 模组实时配置器"></picture></h1>

<picture><source media="(prefers-color-scheme: dark)" srcset="docs/assets/live_mod_config/slogan/dark.svg"><source media="(prefers-color-scheme: light)" srcset="docs/assets/live_mod_config/slogan/light.svg"><img src="docs/assets/live_mod_config/slogan/light.svg" alt="Your mods. Your control."></picture>

**你的模组，由你掌控。**  
*Fine-tune without interruption.*

![Source version](https://img.shields.io/badge/version-v5.1.2-83B9F5) ![tModLoader](https://img.shields.io/badge/tModLoader-1.4.4-blue) [![Code: MIT](https://img.shields.io/badge/Code-MIT-yellow.svg)](LICENSE)

<img src="icon_workshop.png" width="360" alt="Live Mod Config artwork">

[🎮 Steam Workshop / 创意工坊](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) / [📦 Releases / 正式版本](https://github.com/AnakinHuang/LiveModConfig/releases) / [💬 Issues / 问题反馈](https://github.com/AnakinHuang/LiveModConfig/issues) / [🧩 Collection / 合集](https://steamcommunity.com/sharedfiles/filedetails/?id=3850056975)

[English](#english) / [简体中文](#simplified-chinese) / [HUD launcher / 快捷按钮](#hud-launcher) / [Screenshots / 游戏截图](#screenshots) / [🧩 Compatibility / 模组兼容](docs/compatibility.md) / [🎨 Artwork / 美术设计](docs/artwork.md)

</div>

<a id="english"></a>
<a name="why-this-mod"></a>

## 🌐 English

### 💡 Why I made this mod

I'd close Mod Configuration, take three steps and realize the slider needed one more nudge. LMC keeps the controls beside the action. Leave the window open and try the change on the spot.

The star beside a mod pins all its pages. The star beside a setting puts just that control in Favorites, alongside settings from other mods.

### ✨ Features

Search by short name, such as PZ or MSL. Try SBM DAYBREAK, then hover the whitelist setting to see its page. The MSL title identifies the preset being edited.

- **Live settings** - LMC lists settings you can change while you play. The window doesn't pause the game. Use checkboxes, sliders, exact numbers, step buttons, menus, single-line text or RGB/RGBA hex colors.
- **Search and favorites** - Search mod names, config pages, settings and tooltips with multiple keywords. Star settings from different mods to keep them together. Star a mod to pin all its pages at the top. The arrow next to search hides or shows the list.
- **Familiar controls** - Where supported, LMC keeps the mod's section headings, formatted text, item icons, page and row themes and slider colors. Long tooltips wrap. You can show the source mod, and risk warnings appear separately.
- **Safe mode** - On by default. Only single players and Host & Play hosts can turn it off. To restore defaults for a config, confirm within five seconds.
- **Window and shortcuts** - The launcher appears in your inventory by default. You can keep it visible, hide it or switch to the original blue phaseblade. Use the Status Buff or a hotkey as well. Move, resize, lock or reset the window. Background opacity ranges from 10% to 100% and starts at 75%.
- **Optional integrations** - View 24 LMC stats and read-only panels from other mods. LMC supports V1 and V2 stats, including V2 value states. With [SBM](https://steamcommunity.com/sharedfiles/filedetails/?id=3854022157) installed, right-clicking LMC's Status Buff still opens the editor.
- **Preferences** - Tooltips are bilingual, and you can turn on the welcome guide. Layout and favorites stay on your device. Local diagnostic logs have a size limit and start off.

### 🛠️ For mod developers

You can test ordinary config values in a running world without writing an adapter. LMC finds supported settings automatically. tModLoader still handles saving, reload checks and permissions.

For optional integrations, use `ModLoader.TryGetMod` to check for LMC and request the documented `Mod.Call` API version at the appropriate point in the mod lifecycle. You don't need a hard or weak reference. Register compatible scalar editors, text palettes, tooltip catalogs or read-only panels. LMC draws the UI. Your mod supplies the data, validates changes and handles their effects. Registering an editor only declares compatibility. It won't run your original editor or bypass Safe mode, config validation or server permissions.

See the [scalar editor API](docs/api_scalar_editor.md), [read-only panel API](docs/api_read_only_panel_v1.md), [Statistics V2 contract](docs/api_statistics_v2.md) and [HUD & Statistics V1](docs/api_public_v1.md). Panels and stats still support V1. V2 adds typed value states. Allow your mod to run if LMC is absent or the requested API version is unavailable.

- **Linked controls** - LMC respects the switches that enable AQoL multipliers and slot limits. [EVS](https://steamcommunity.com/sharedfiles/filedetails/?id=3854015368) can also toggle several appearance settings at once with Safe mode on.

### 🎮 Getting started

**Try it with [OTC](https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669)** - Keep a minion on screen while you move its opacity slider. Save that slider to Favorites so you can bring it back mid-fight.

Once in a world, left-click the launcher below the inventory trash slot, press the grave/tilde key or right-click the Status Buff to toggle LMC. You can rebind the key in Controls. Right-drag the launcher to move it. Automatic placement remembers your manual position. Change when the button appears in Local Settings. The buff takes one slot, waits if the bar is full and gives no bonuses.

Pick a page on the left. Search or star a setting, drag a slider, use the step buttons or click a value to type. In the **LMC overlay**, Enter submits text. Esc or a click outside the field cancels the edit. By default, Esc leaves the window open. The trash icon clears the search. Input fields in each mod's own config menu may save differently.

Choose **Restore defaults**, then **Confirm reset** within five seconds. This resets supported values on the current config page, including those hidden by search. Other configs, unsupported lists and settings that need a reload are left alone. Favorites and read-only panels have no reset button. Drag the title bar to move the window or the grip to resize it. Resetting the layout preserves favorites. The layout, favorites and last page are stored locally in `<tModLoader SavePath>/LiveModConfig/layout.json`. Safe mode is saved in Local Settings.

To see LMC's local settings in the list, turn on **Show own settings** in tModLoader's Mod Configuration. It's off by default. Star LMC if you want it above your other favorites.

### 🛠️ Stability & Compatibility

| Setting type | Supported control |
| --- | --- |
| Boolean | Checkbox |
| int / float / double with explicit finite Range | Slider, precise input and step buttons |
| Wide numeric range (over 10,000 increments) | Precise input and step buttons |
| Ordinary enum / OptionStrings | Declared choices |
| Single-line string | Text input (new values up to 4096 UTF-16 code units) |
| Plain Color | RGB/RGBA hex input and swatch |

Six-digit RGB keeps the current alpha. Eight-digit RGBA changes it where allowed. ColorNoAlpha always preserves it. If the mod hasn't specified a step, LMC uses 1 for int and 0.01 for float or double. The live list omits settings with reload requirements or custom reload checks, read-only or ignored fields, complex collections, nested objects, flags enums and specialized HSL colors. Safe mode hides unregistered custom scalar editors. Turning it off may skip the editor's checks. Permissions and reload checks still apply. Guests always use Safe mode.

Only you need LMC. Each mod you edit still has its own installation requirements. In single-player or as the Host & Play host, you can request changes to supported server settings. Guests can only request changes to [MSL](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589), [SBM](https://steamcommunity.com/sharedfiles/filedetails/?id=3854022157) and [EVS](https://steamcommunity.com/sharedfiles/filedetails/?id=3854015368) server settings that the owner has opened to them. They can't change the protection switch. The server decides whether to accept each request. LMC doesn't grant remote admin access on dedicated servers.

LMC limits how often it saves local slider changes. For remote server settings, it sends the value when you release the slider. Check the server reply to confirm a change, even if the slider already shows the value you chose. Other mods may delay or reject edits or trigger additional changes. Sensitive text stays visible. Read-only panels show data supplied by other mods. A missing value means the data is unavailable. LMC uses no custom packets and requires no other mods. Compatibility and performance depend on your setup.

<a id="simplified-chinese"></a>
<a name="中文介绍"></a>

## 🇨🇳 简体中文

**你的模组，由你掌控。**  
*不中断游戏，自由微调。*

### 💡 开发初衷

关掉模组配置，走两步，发现滑块还得往回拉一点。我想调到顺手再关窗口，所以做了 LMC。窗口开着也能继续玩，改完就能试。

模组名旁边的星标用来置顶整组页面。只常改其中一项，就点那一行的星标，和其他模组的设置放在同一个收藏页。

### ✨ 主要功能

支持 PZ、MSL 等简称。试试搜索 SBM DAYBREAK，悬停白名单设置即可查看对应页。MSL 页面标题会标出正在编辑的预设。

- **实时配置** - 打开窗口不会暂停游戏。LMC 会列出已加载模组中能实时修改的设置。可以勾选、拖滑块、点加减按钮、从列表选择，或直接输入数字、单行文本和 RGB/RGBA 十六进制颜色。
- **搜索与收藏** - 可以用多个关键词搜索模组名、配置页、设置名和提示文字。给常用设置点星标，就能把不同模组的设置放在一起。点模组旁的星标可置顶整组配置页。点搜索框旁的箭头可以收起或展开列表。
- **熟悉的界面** - 尽量保留各模组原来的分区、富文本、物品图标、页面和设置行的配色、滑块颜色。长提示会自动换行，风险提示单独显示，还可以选择是否显示所属模组。
- **安全模式** - 默认开启，只有单人玩家和 Host & Play 房主可以关闭。恢复当前配置的默认值时，需要在五秒内再次确认。
- **窗口与快捷操作** - 快捷按钮默认在背包里，可以常驻、隐藏或换回经典蓝色光剑。也可以用状态 Buff 或快捷键开关窗口。窗口能拖动、缩放、锁定和重置。背景不透明度可调至 10-100%，默认 75%。
- **可选联动** - 可以查看 LMC 的 24 项统计和其他模组提供的只读面板。统计兼容 V1 和 V2，支持 V2 的数值状态。装了 [SBM](https://steamcommunity.com/sharedfiles/filedetails/?id=3854022157)，右键 LMC 的状态 Buff 仍会打开实时配置。
- **偏好设置** - 悬停提示支持中英文，欢迎指南可选。收藏和窗口布局保存在本地。诊断日志默认关闭，记录量有上限。

### 🛠️ 面向模组开发者

做模组时，想进世界试几个参数，通常不用专门写适配。LMC 会自动列出能实时修改的设置。保存、重载检查和权限判断仍由 tModLoader 处理。

如需联动，用 `ModLoader.TryGetMod` 检查玩家是否装了 LMC，再按文档规定的时机协商 `Mod.Call` API 版本。无需添加强引用或弱引用。可以注册兼容的自定义标量控件、文字调色板、提示目录或只读面板。LMC 负责显示界面，你的模组负责提供数据、验证修改和处理后续效果。注册控件只声明兼容性，不会执行原控件，也不会绕过安全模式、配置验证或服务端权限。

详见[标量控件协议](docs/api_scalar_editor.md)、[只读面板协议](docs/api_read_only_panel_v1.md)、[统计 V2 契约](docs/api_statistics_v2.md)和 [HUD 与统计 V1](docs/api_public_v1.md)。面板和统计仍兼容 V1，V2 增加了带类型的数值状态。未安装 LMC 或版本不匹配时，你的模组也应能独立运行。

- **系列联动** - 倍率和栏位上限仍要先打开对应的开关才能调整。开启安全模式也能批量切换 [EVS](https://steamcommunity.com/sharedfiles/filedetails/?id=3854015368) 的外观设置。

### 🎮 使用方式

**搭配 [OTC](https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669) 试试** - 召一只随从，边看画面边拉不透明度滑块。把这一项加进收藏，下次打 Boss 时就不用翻配置页了。

进入世界后，左键点击背包垃圾桶下方的快捷按钮、按反引号键，或右键状态 Buff，都能开关窗口。快捷键可在控制设置里修改。右键拖动快捷按钮可以调整位置，自动定位会保留上次手动摆放的位置。按钮何时显示可以在本地设置里选。状态 Buff 占一格，满栏时等待空位，不加属性。

在左侧选配置页，可以搜索设置、点星标收藏、拖滑块、点加减按钮，或点数值直接输入。在 **LMC 实时窗口**里按回车提交，按 Esc 或点输入框外面取消本次编辑。默认按 Esc 会保留窗口。垃圾桶图标用来清空搜索。各模组自己配置页里的输入框可能有不同的保存方式。

点「恢复默认值」后，五秒内点「确认恢复」。本页支持重置的设置都会恢复默认值，搜索时隐藏的也一样。其他配置、不支持的列表和需要重载的设置保持原样。收藏页和只读面板没有重置按钮。拖标题栏移动窗口，拖边角调整大小。重置布局会保留收藏。布局、收藏和上次打开的页面保存在本地 `<tModLoader SavePath>/LiveModConfig/layout.json`，安全模式单独保存在本地设置里。

想在列表里看到 LMC 自己的设置，先到游戏自带的模组配置里打开「显示实时配置器自身设置」。这项默认关闭。想让它排在其他收藏的模组前面，再给 LMC 点个星标。

### 🛠️ 稳定性与兼容性

| 设置类型 | 支持的控件 |
| --- | --- |
| 布尔值 | 复选框 |
| 声明有限 Range 的 int / float / double | 滑块、精确输入及加减按钮 |
| 超宽数值范围（超过 10,000 个步进） | 精确输入及加减按钮 |
| 普通枚举 / OptionStrings | 声明的选项 |
| 单行字符串 | 文本输入（新值最多 4096 个 UTF-16 代码单元） |
| 普通 Color | RGB/RGBA 十六进制输入及色块 |

六位 RGB 会保留原来的 Alpha，八位 RGBA 在允许时可以改 Alpha。ColorNoAlpha 始终保留原值。步长按模组设置，未指定时 int 每次调 1，float 和 double 每次调 0.01。实时列表会跳过需要重载或自行判断重载的设置、只读或被忽略的字段、复杂集合、嵌套对象、Flags 枚举和特殊 HSL 颜色。安全模式会隐藏未注册的自定义标量控件。关闭后可能跳过控件自身的检查，权限和重载要求仍然有效。普通联机玩家始终使用安全模式。

只需自己安装 LMC，其他模组仍按各自要求安装。单人玩家和 Host & Play 房主可以申请修改支持实时调整的服务端设置。普通联机玩家只能申请修改 [MSL](https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589)、[SBM](https://steamcommunity.com/sharedfiles/filedetails/?id=3854022157) 和 [EVS](https://steamcommunity.com/sharedfiles/filedetails/?id=3854015368) 明确开放的服务端设置，不能改保护开关。是否生效以服务端回复为准。LMC 不提供专用服务器的远程管理员权限。

单人和客户端设置的滑块在拖动时会限制保存频率。远程服务端设置在松开滑块时才提交。即使本地已经显示新数值，也请看服务端回复，确认修改是否获准。其他模组可能推迟或拒绝修改，也可能触发其他变化。敏感文本不会自动打码。只读面板显示模组提供的数据，暂时读不到的数值不能当成零。LMC 不使用自定义数据包，无需其他前置模组。兼容性和性能取决于实际安装的模组。

<a id="hud-launcher"></a>

## 🎮 HUD launcher - classic to current / HUD 快捷按钮 / 从经典到新版

<div align="center">

<table>
<tr><th>Classic Blue Phaseblade<br>经典蓝色光剑</th><th></th><th>Current LMC icon<br>新版 LMC 图标</th></tr>
<tr><td align="center"><img src="docs/assets/hud/icon_44x86_hud_launcher.png" width="44" height="86" alt="Classic blue phaseblade launcher below the native inventory trash slot"></td><td align="center"><strong>-></strong></td><td align="center"><img src="docs/assets/hud/icon_44x86_hud_launcher_v3.png" width="44" height="86" alt="Current LMC icon launcher below the same native inventory trash slot"></td></tr>
<tr><td align="center">Still selectable / 仍可选用</td><td></td><td align="center">Default / 默认外观</td></tr>
</table>

👈 <strong>Left-click / 左键点击</strong> - Toggle live config / 打开或关闭实时配置  
<strong>Right-drag / 右键拖动</strong> - Reposition / 调整位置

</div>

Prefer the original blue phaseblade? In Local Settings -> Launcher, select **Enable alternate launcher appearance**. The button stays in the same place and works the same way. The series icon is the default.

喜欢原来的蓝色光剑？到本地设置 -> 快捷按钮，勾选 **启用备用快捷按钮外观** 即可。默认外观是系列图标，换图标不会改变按钮位置和用法。

*Each 44 x 86 px example uses game textures. Only the button icon changes. See [asset provenance and reproduction](docs/assets/hud/README.md) and the [in-game gallery](#screenshots). / 两张示意图均由游戏纹理合成，尺寸为 44 x 86 像素，只有按钮图标不同。上方链接提供素材说明和实机截图。*

<a id="screenshots"></a>

## 📸 Screenshots / 游戏截图

<div align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="docs/screenshots/v5/update/dark.svg">
    <source media="(prefers-color-scheme: light)" srcset="docs/screenshots/v5/update/light.svg">
    <img src="docs/screenshots/v5/update/light.svg" width="756" alt="HUGE UPDATE! / 重大更新！ v5.1.2">
  </picture>
</div>

Leave the window open, try a setting and pin the ones you keep coming back to. Collapse the list for more slider space.

开着窗口边玩边调，把常改的几项放进同一个收藏页。收起左栏，滑块就有更多空间。

[**All v5 screenshots / 完整图册**](docs/screenshots/README.md) / [Earlier versions / 历史截图](docs/screenshots/v4/README.md)

### Edit while you play / 边玩边调

| English | 简体中文 |
| --- | --- |
| <img src="docs/screenshots/v5/screenshot_live_editing_en.png" width="420" alt="Edit while you play"> | <img src="docs/screenshots/v5/screenshot_live_editing_zh.png" width="420" alt="边玩边调"> |

### Favorites across mods / 跨模组收藏

| English | 简体中文 |
| --- | --- |
| <img src="docs/screenshots/v5/screenshot_setting_favorites_en.png" width="420" alt="Favorites across mods"> | <img src="docs/screenshots/v5/screenshot_setting_favorites_zh.png" width="420" alt="跨模组收藏"> |

### Collapse the mod list / 收起模组列表

| English | 简体中文 |
| --- | --- |
| <img src="docs/screenshots/v5/screenshot_collapsed_list_en.png" width="420" alt="Collapse the mod list"> | <img src="docs/screenshots/v5/screenshot_collapsed_list_zh.png" width="420" alt="收起模组列表"> |

## 📦 Installation / 安装

- 🎮 [Steam Workshop / 创意工坊](https://steamcommunity.com/sharedfiles/filedetails/?id=3850561384) - Subscribe, then enable the mod in tModLoader. / 订阅后，在 tModLoader 中启用模组。
- 📦 [GitHub Releases / 正式版本](https://github.com/AnakinHuang/LiveModConfig/releases) - Download the matching `.tmod` file and put it in your Mods folder. / 下载对应版本的 `.tmod` 文件，放入 Mods 文件夹。
- 🛠️ Source / 源码 - Put the source in `ModSources/LiveModConfig` and keep `tModLoader.targets`. In tModLoader, choose Workshop -> Develop Mods -> Build + Reload. / 将源码放入 `ModSources/LiveModConfig`，保留 `tModLoader.targets`，然后在创意工坊的模组开发页面构建并重载。
- Multiplayer / 联机 - Only you need to install LMC. / 只需在自己的客户端安装 LMC。

## 📋 Changelog & documentation / 更新日志与文档

[CHANGELOG.md](CHANGELOG.md) / [Release notes / 发行说明](RELEASE_NOTES.md) / [Development Standard / 开发规范](docs/development_standard.md) / [Historical releases / 历史版本](docs/releases/README.md)

[Scalar editor API / 标量控件协议](docs/api_scalar_editor.md) / [Read-only Panel API / 只读面板协议](docs/api_read_only_panel_v1.md) / [Statistics V2 / 统计协议](docs/api_statistics_v2.md) / [HUD & Statistics V1](docs/api_public_v1.md) / [HUD artwork / HUD 示意图与资源来源](docs/assets/hud/README.md) / [Screenshot index / 截图索引](docs/screenshots/README.md)

## 🧩 Anakin's QoL Collection / 同系列模组

<div align="center">

<a href="https://steamcommunity.com/sharedfiles/filedetails/?id=3850056975"><picture><source media="(prefers-reduced-motion: reduce)" srcset="docs/assets/collection/background.png"><img src="docs/assets/collection/background.gif" width="720" alt="Anakin's QoL Collection artwork / 模组合集美术"></picture></a>

**Your game. Your control. / 你的游戏，由你掌控。**

*Five QoL tools and an optional set of endgame gear. Each mod works on its own.*<br>
*五款实用工具，一套可选的毕业装备。六个模组都能独立使用。*

[🎮 View the collection / 查看合集](https://steamcommunity.com/sharedfiles/filedetails/?id=3850056975)

[📚 Compare all six / 六款模组与安装要求](docs/collection.md)

</div>

<ul>
  <li>
    <img src="docs/assets/movement_speed_limiter/icon/small.png" width="30" height="30" alt="MovementSpeedLimiter icon">
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset="docs/assets/movement_speed_limiter/title/dark.svg">
      <source media="(prefers-color-scheme: light)" srcset="docs/assets/movement_speed_limiter/title/light.svg">
      <img src="docs/assets/movement_speed_limiter/title/light.svg" width="316" alt="Movement Speed Limiter 移动速度限制器">
    </picture>
    - <a href="https://steamcommunity.com/sharedfiles/filedetails/?id=3849511589">🎮 Workshop</a> / <a href="https://github.com/AnakinHuang/MovementSpeedLimiter">💻 GitHub</a>
  </li>
  <li>
    <img src="docs/assets/opacity_transparency_controller/icon/small.png" width="30" height="30" alt="OpacityTransparencyController icon">
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset="docs/assets/opacity_transparency_controller/title/dark.svg">
      <source media="(prefers-color-scheme: light)" srcset="docs/assets/opacity_transparency_controller/title/light.svg">
      <img src="docs/assets/opacity_transparency_controller/title/light.svg" width="376" alt="Opacity &amp; Transparency Controller 透明度控制器">
    </picture>
    - <a href="https://steamcommunity.com/sharedfiles/filedetails/?id=3850014669">🎮 Workshop</a> / <a href="https://github.com/AnakinHuang/OpacityTransparencyController">💻 GitHub</a>
  </li>
  <li>
    <img src="docs/assets/summon_buff_manager/icon/small.png" width="30" height="30" alt="SummonBuffManager icon">
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset="docs/assets/summon_buff_manager/title/dark.svg">
      <source media="(prefers-color-scheme: light)" srcset="docs/assets/summon_buff_manager/title/light.svg">
      <img src="docs/assets/summon_buff_manager/title/light.svg" width="331" alt="Summon &amp; Buff Manager 召唤与Buff管理器">
    </picture>
    - <a href="https://steamcommunity.com/sharedfiles/filedetails/?id=3854022157">🎮 Workshop</a> / <a href="https://github.com/AnakinHuang/SummonBuffManager">💻 GitHub</a>
  </li>
  <li>
    <img src="docs/assets/equipment_vanity_switch/icon/small.png" width="30" height="30" alt="EquipmentVanitySwitch icon">
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset="docs/assets/equipment_vanity_switch/title/dark.svg">
      <source media="(prefers-color-scheme: light)" srcset="docs/assets/equipment_vanity_switch/title/light.svg">
      <img src="docs/assets/equipment_vanity_switch/title/light.svg" width="349" alt="Equipment &amp; Vanity Switch 装备与时装切换器">
    </picture>
    - <a href="https://steamcommunity.com/sharedfiles/filedetails/?id=3854015368">🎮 Workshop</a> / <a href="https://github.com/AnakinHuang/EquipmentVanitySwitch">💻 GitHub</a>
  </li>
  <li>
    <picture><source media="(prefers-reduced-motion: reduce)" srcset="docs/assets/project_zenith/icon/small.png"><img src="docs/assets/project_zenith/icon/small.gif" width="30" height="30" alt="Project Zenith icon"></picture>
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset="docs/assets/project_zenith/title/dark.svg">
      <source media="(prefers-color-scheme: light)" srcset="docs/assets/project_zenith/title/light.svg">
      <img src="docs/assets/project_zenith/title/light.svg" width="182" alt="Project Zenith 天顶计划">
    </picture>
    - <a href="https://steamcommunity.com/sharedfiles/filedetails/?id=3860534726">🎮 Workshop</a> / <a href="https://github.com/AnakinHuang/ProjectZenith">💻 GitHub</a> / <a href="https://github.com/AnakinHuang/ProjectZenith/blob/main/docs/actions.md">🎬 Gameplay / 实录</a>
    <br>Optional endgame gear, combat abilities and reforging / 可选毕业装备、战斗能力与重铸
  </li>
</ul>

## 🌐 Translations & Patches / 汉化与补丁

<ul>
  <li>
    <img src="https://raw.githubusercontent.com/AnakinHuang/StarsAboveCNUltra/main/icon_small.png" width="30" height="30" alt="StarsAboveCNUltra icon">
    <picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/AnakinHuang/StarsAboveCNUltra/main/docs/assets/stars_above_cn_ultra/title/zh/dark.svg"><source media="(prefers-color-scheme: light)" srcset="https://raw.githubusercontent.com/AnakinHuang/StarsAboveCNUltra/main/docs/assets/stars_above_cn_ultra/title/zh/light.svg"><img src="https://raw.githubusercontent.com/AnakinHuang/StarsAboveCNUltra/main/docs/assets/stars_above_cn_ultra/title/zh/light.svg" width="186" alt="星海苍穹 &#183; 个人深度汉化"></picture>
    <picture><source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/AnakinHuang/StarsAboveCNUltra/main/docs/assets/stars_above_cn_ultra/title/en/dark.svg"><source media="(prefers-color-scheme: light)" srcset="https://raw.githubusercontent.com/AnakinHuang/StarsAboveCNUltra/main/docs/assets/stars_above_cn_ultra/title/en/light.svg"><img src="https://raw.githubusercontent.com/AnakinHuang/StarsAboveCNUltra/main/docs/assets/stars_above_cn_ultra/title/en/light.svg" width="299" alt="The Stars Above &#183; Unofficial CN Ultra"></picture>
    <a href="https://steamcommunity.com/sharedfiles/filedetails/?id=3863511478">🎮&nbsp;Workshop</a>&nbsp;/&nbsp;<a href="https://github.com/AnakinHuang/StarsAboveCNUltra">💻&nbsp;GitHub</a>
    <br>Client-side Simplified Chinese translation for <a href="https://steamcommunity.com/sharedfiles/filedetails/?id=2563862309">The Stars Above</a> / 需启用原模组，汉化只需安装在客户端。
  </li>
</ul>

## 💬 Feedback & credits / 反馈与致谢

[GitHub Issues](https://github.com/AnakinHuang/LiveModConfig/issues). Thanks to the tModLoader community, [Quick Mod Config](https://github.com/Valks-Terraria-Mods/QuickModConfig) for conceptual inspiration and [Quality of Terraria](https://github.com/487666123/ImproveGame) for native UI interaction patterns. I wrote the controls independently. They include no third-party source. / 感谢 tModLoader 社区、Quick Mod Config 带来的概念启发及 Quality of Terraria 的原生 UI 交互参考；控件独立实现，未复制第三方源码。

## 📜 License / 授权说明

**MIT Code + Reserved Artwork + Reserved Branding.**

[MIT License / 源码许可](LICENSE) / [Artwork & Branding Rights / 美术与品牌授权](ARTWORK_LICENSE.md) / [Third-party notices / 第三方声明](THIRD_PARTY_NOTICES.md)

Code and technical docs remain open under MIT. Original artwork and official visual identity have separate permissions. Gameplay screenshots, videos, guides and ordinary development forks are welcome; valid prior grants remain intact.

源码和技术文档继续采用 MIT，原创美术和官方视觉标识单独授权。欢迎分享截图、视频、攻略及正常开发 Fork，已有有效授权不变。

---

<div align="center">

**Made for players who want to fine-tune Terraria without interrupting the game.**

献给每一位希望不中断游戏、自由调整泰拉瑞亚体验的玩家。

</div>
