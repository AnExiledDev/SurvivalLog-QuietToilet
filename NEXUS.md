Name: Quiet Toilet
Summary: Mutes the toilet sound effects and the voice lines that come with them, so you stop hearing it every time someone goes. Every other sound plays as normal, even ones the game shares with the toilet. Nothing goes into your save, so remove it any time. If a toilet sound gets through, the mod can list it so you can mute it. Needs Exiled's Toolkit.

Description (BBCode):
[center][img]https://sldb.core-directive.com/media/save/1-save-safe.png[/img][/center]

Quiet Toilet mutes the toilet sounds and the voice lines that go with them, so you stop hearing them every time someone uses the toilet. Nothing else gets quieter.

[size=5]Main features[/size]
[list]
[*][b]Toilet sounds muted[/b]: every toilet action plays without its sound effect.[/*]
[*][b]Voice lines muted[/b]: every character's voice lines during a toilet action are muted too.[/*]
[*][b]Nothing else goes quiet[/b]: if the game also uses a toilet sound for another action, the mod leaves that sound alone.[/*]
[*][b]Add your own[/b]: if you still hear a toilet sound, add it in the config and it's muted.[/*]
[/list]
Quiet Toilet only changes what you hear. It adds nothing to your save and does not edit game files. You can remove it at any time.

Works in English and Chinese. On Mod Manager's Mods screen, the settings show in English, Chinese, Korean, Japanese, Russian, French and Spanish. Korean, Japanese, Russian, French and Spanish are machine translations and need Exiled's Toolkit 0.47.0 or later (0.53.1 for Spanish). The game has no French pack, so to get French, pick it in the Toolkit's Language setting.

[size=5]Known issues[/size]
A toilet sound the game also uses for another action still plays, unless you add it in the config. The main toilet sound is already added by default. Turn on [font=Courier New]LogSoundsHeard[/font] in the config and the mod writes every sound it hears to [font=Courier New]BepInEx\quiet-toilet.log[/font], so you can find that sound and add it in the config.

[center][img]https://sldb.core-directive.com/img/mods-banner.jpg[/img]
[size=4][url=https://www.nexusmods.com/survivallog/mods/73]Get Mod Manager[/url] to set up all your mods in game  |  [url=https://sldb.core-directive.com/en/]Open the Survival Log wiki[/url] for items, recipes and maps[/size][/center]

[size=5]Requirements[/size]
[list]
[*]Survival Log 1.2.24806. A game update can break it until the mod is updated.[/*]
[*][url=https://www.nexusmods.com/survivallog/mods/12]BepInEx for Survival Log[/url]. Install it first.[/*]
[*][url=https://www.nexusmods.com/survivallog/mods/61]Exiled's Toolkit[/url] 0.19.0 or newer, which applies settings changed on the Mod Manager's Mods screen without restarting the game. Quiet Toilet does not load without it.[/*]
[*]Optional: [url=https://www.nexusmods.com/survivallog/mods/73]Mod Manager[/url]. With it, you can change every setting in game on its Mods screen and see what each one does, without opening the config file.[/*]
[/list]

[size=5]Installation[/size]
[list=1]
[*]Install [url=https://www.nexusmods.com/survivallog/mods/12]BepInEx[/url] [i](if no other mods were installed before, start the game once so BepInEx finishes setup, then quit)[/i].[/*]
[*]Install Exiled's Toolkit the same way: download its zip and extract it into the game folder.[/*]
[*]Download the zip from the Files tab.[/*]
[*]Extract it into the game folder (the folder with [font=Courier New]SurvivalLog.exe[/font]). The zip holds a BepInEx folder, so the DLL lands in the right place. When asked, merge the folders. The result should be:
[code]C:\Program Files (x86)\Steam\steamapps\common\Survival Log\BepInEx\plugins\QuietToilet.dll[/code][/*]
[/list]

[size=5]Uninstall[/size]
Delete [font=Courier New]QuietToilet.dll[/font] from the [font=Courier New]BepInEx\plugins[/font] folder.

[size=5]Configuration[/size]
To change settings, edit [font=Courier New]BepInEx\config\com.dev.survivallog.quiettoilet.cfg[/font] while the game is closed, or do it in game on the Mod Manager's Mods screen, where changes take effect at once (see [url=https://github.com/AnExiledDev/SurvivalLog-QuietToilet/blob/main/CONFIG.md]CONFIG.md[/url] for every setting).

[size=5]Feedback[/size]
Found a bug or have an idea? Come say hi in the [url=https://discord.gg/pDrQtqbZgb]unofficial modding Discord for Survival Log[/url], or post in this page's Posts tab. For bugs, please include [font=Courier New]BepInEx\LogOutput.log[/font] and [font=Courier New]BepInEx\quiet-toilet.log[/font].
To reach me directly, message [b]exiled.dev[/b] on Discord. You can find me in the [url=https://discord.gg/pDrQtqbZgb]unofficial modding Discord[/url] and the [url=https://discord.gg/MZGg4gQAUe]official Survival Log Discord[/url]. I'm also on X as [url=https://x.com/AnExiledDev]@AnExiledDev[/url]. My mods are on the [url=https://steamcommunity.com/id/AnExiledDev/myworkshopfiles?appid=4164790]Steam Workshop[/url] too.

[size=5]Source and license[/size]
Open source under MIT: [url=https://github.com/AnExiledDev/SurvivalLog-QuietToilet]github.com/AnExiledDev/SurvivalLog-QuietToilet[/url]

[line]
[size=5]简体中文[/size]

Quiet Toilet 会把上厕所的音效和随之而来的角色语音静音，不用每次有人上厕所都听一遍。其他声音不受影响。

[size=5]主要功能[/size]
[list]
[*][b]厕所音效静音[/b]：所有上厕所动作的音效都会被静音。[/*]
[*][b]角色语音静音[/b]：上厕所时所有角色的语音也会被静音。[/*]
[*][b]其他声音照常[/b]：如果游戏把某个厕所音效也用在别的动作上，模组不会静音这个声音。[/*]
[*][b]可自行添加[/b]：如果还能听到厕所的声音，把它加到配置里就会被静音。[/*]
[/list]
Quiet Toilet 只改变你听到的声音，不会往存档里添加任何内容，也不会修改游戏文件，随时可以移除。

支持英文和中文。在 Mod Manager 的「模组」界面，设置支持英文、中文、韩文、日文、俄文、法文和西班牙文。韩文、日文、俄文、法文和西班牙文是机器翻译，需要 Exiled's Toolkit 0.47.0 或更高版本（西班牙文需要 0.53.1）。游戏没有法语翻译包，想用法语请在 Toolkit 的「Language」设置中选择。

[size=5]已知问题[/size]
游戏同时用于其他动作的厕所音效仍会播放，除非你把它加到配置里。上厕所的主要音效默认已经加进去了。在配置中打开 [font=Courier New]LogSoundsHeard[/font] 后，模组会把听到的每个声音写入 [font=Courier New]BepInEx\quiet-toilet.log[/font]，你可以从中找到这个声音并把它加到配置里。

[url=https://www.nexusmods.com/survivallog/mods/73]获取 Mod Manager[/url]，在游戏里设置所有模组。[url=https://sldb.core-directive.com/zh/]打开 Survival Log 维基[/url]，物品、配方、地图一查就有。

[size=5]前置要求[/size]
[list]
[*]Survival Log 1.2.24806。游戏更新后模组可能暂时失效，直到模组更新为止。[/*]
[*][url=https://www.nexusmods.com/survivallog/mods/12]BepInEx for Survival Log[/url]，请先安装。[/*]
[*][url=https://www.nexusmods.com/survivallog/mods/61]Exiled's Toolkit[/url] 0.19.0 或更新版本，用于让在 Mod Manager 的「模组」界面改动的设置无需重启游戏即可生效。没有它，Quiet Toilet 无法加载。[/*]
[*]可选：[url=https://www.nexusmods.com/survivallog/mods/73]Mod Manager[/url]。装了它，可以在游戏里它的「模组」界面修改每项设置，并看到每项的说明，不用打开配置文件。[/*]
[/list]

[size=5]安装[/size]
[list=1]
[*]安装 [url=https://www.nexusmods.com/survivallog/mods/12]BepInEx[/url] [i]（如果之前没有装过其他模组，先启动一次游戏，让 BepInEx 完成初始化，然后退出）[/i]。[/*]
[*]用同样的方式安装 Exiled's Toolkit：下载它的压缩包并解压到游戏目录。[/*]
[*]在「文件」页下载压缩包。[/*]
[*]把压缩包解压到游戏目录（[font=Courier New]SurvivalLog.exe[/font] 所在的文件夹）。压缩包里带有 BepInEx 文件夹，DLL 会自动放到正确位置。如果提示合并文件夹，选择合并。解压后应为：
[code]C:\Program Files (x86)\Steam\steamapps\common\Survival Log\BepInEx\plugins\QuietToilet.dll[/code][/*]
[/list]

[size=5]卸载[/size]
从 [font=Courier New]BepInEx\plugins[/font] 文件夹中删除 [font=Courier New]QuietToilet.dll[/font]。

[size=5]配置[/size]
可以在游戏内 Mod Manager 的「模组」界面修改，改动立即生效；也可以在游戏关闭时编辑 [font=Courier New]BepInEx\config\com.dev.survivallog.quiettoilet.cfg[/font]。配置文件中每项设置都有中文说明，完整说明见 [url=https://github.com/AnExiledDev/SurvivalLog-QuietToilet/blob/main/CONFIG.md]CONFIG.md[/url]（英文）。

[size=5]反馈[/size]
发现 bug 或有好点子？欢迎来 [url=https://discord.gg/pDrQtqbZgb]Survival Log 非官方模组 Discord[/url] 打个招呼，或在本页的「Posts」标签里发帖。报告 bug 时，请附上 [font=Courier New]BepInEx\LogOutput.log[/font] 和 [font=Courier New]BepInEx\quiet-toilet.log[/font]。
想直接联系我，可以在 Discord 上给 [b]exiled.dev[/b] 发消息，我在 [url=https://discord.gg/pDrQtqbZgb]Survival Log 非官方模组 Discord[/url] 和 [url=https://discord.gg/MZGg4gQAUe]Survival Log 官方 Discord[/url] 里。也可以在 X 上找我：[url=https://x.com/AnExiledDev]@AnExiledDev[/url]。我的模组也发布在 [url=https://steamcommunity.com/id/AnExiledDev/myworkshopfiles?appid=4164790]Steam 创意工坊[/url]。

[size=5]源代码与许可[/size]
基于 MIT 许可开源：[url=https://github.com/AnExiledDev/SurvivalLog-QuietToilet]github.com/AnExiledDev/SurvivalLog-QuietToilet[/url]
