<!-- bd2-pc-2.40.16-personal-port -->
# BD2ModManager｜棕色尘埃2独立PC端 2.40.16 适配与模组崩溃修复分享

由 **ZedDing6 个人适配维护与整合发布**，面向《棕色尘埃2》**Windows x64 独立 PC 客户端 2.40.16**。

这次整理了本机已经使用的 BD2ModManager、BepInEx、Configuration Manager，以及个人迁移适配的 BrownDustX 核心插件，并分享一类 `Broken Mod` 弹窗的定位和恢复方法。原项目及社区作者的署名和许可证继续保留。

## 下载与版本

请到本仓库 **[Releases](https://github.com/ZedDing6/BD2ModManager/releases)** 下载 `BD2ModManager-BD2-2.40.16-personal-full.zip`，解压到自己的工具目录。

| 组件 | 本包版本 | 本次维护范围 |
| --- | --- | --- |
| 游戏 | **2.40.16** | 独立 PC 客户端，已核对的客户端目录标识为 `BrownDust2_10000003` |
| BD2ModManager | **4.4.1** | 整合原有管理器程序，未重新开发管理器主体 |
| BepInEx | **5.4.22.0 x64** | 加载框架，保留上游包 |
| Configuration Manager | **18.2** | 游戏内配置界面，保留上游包 |
| BrownDustX | **2.40.16.1** | 个人迁移适配的核心功能版本 |

“完整包”指包含本次基础模组管理与加载所需组件。游戏本体、玩家模组素材、账号配置、日志以及可选资源预览器不在包内。管理器的在线素材、预览工具等可选项目仍按其上游流程安装。

## 个人适配完成的内容

- 根据当前游戏程序集，修正普通立绘、特殊立绘和约会 Spine 资源加载类型、方法以及异步回调引用。
- 修正相关背景、加载画面、图集包装类型及 Harmony 补丁入口。
- 同步插件程序集版本、BepInPlugin 声明、Windows 文件版本以及 `version.txt`，避免管理器仍读取旧版本号。
- 为初始化绑定及补丁安装补充诊断日志，保留原有模组格式、配置及校验逻辑。
- 定位并处理 3 款模组的 JSON / SKEL / 图集不匹配问题，同时修复模组暂存目录和游戏同步目录，避免再次同步后复发。

## 安装

1. 退出游戏。解压完整包，运行 `Manager/BD2ModManager.exe`，选择包含 `BrownDust II.exe` 的游戏目录。
2. 打开管理器的“模组加载器”，依次导入 `packages/` 中的 **BepInEx → BrownDustX → Configuration Manager** 三个 ZIP。也可以将各包内的 `BepInEx` 等运行文件合并到同一游戏根目录；覆盖前自行保留旧版插件。
3. 把自己的模组放入管理器的模组暂存目录，启用后同步，正常启动游戏。
4. 检查 `BepInEx/LogOutput.log` 中的 BrownDustX `2.40.16.1`、`mod discovery started` 及 `standing, special and dating Spine hooks installed`，并打开实际模组确认画面。

已有配置和模组的用户可以只更新 `packages/BrownDustX-2.40.16.1.zip`。不要导入其他玩家的路径配置来覆盖自己的设置。

## Broken Mod：部分模组触发读取错误的处理

遇到 `Error reading skeleton JSON`、`Error reading attachment` 或 `Region not found in atlas` 时，先看日志中的文件和附件名称。此类错误可能发生在模组素材组合上，插件版本号正确仍然需要排查。

本次发现的 3 个案例：

| 模组 | 骨骼文件标识 |
| --- | --- |
| 艾玛「校园女王」立绘 | `char101302` |
| 黎维塔「享乐主义者」约会 | `illust_dating14` |
| 威廉明娜「银雪凝光女王」技能 | `cutscene_char067604` |

这三包同时包含 JSON 和 SKEL。BrownDustX 会优先选 JSON，而相应 JSON 引用了当前图集中不存在的资源；同包 SKEL 可以通过当前游戏的 Spine 解析器。本次将已确认不匹配的 JSON 重命名为 `.json.bdx-disabled` 备份，让模组使用同包 SKEL。**模组贴图未修改，也未将整个模组禁用。** 原 JSON 中独有的动作或几何修改不一定包含在 SKEL 中，需要确认最终外观是否符合自己的预期。

`tools/Repair-KnownMods.ps1` 可按已验证文件的 SHA256 检查并处理上述案例。先关闭游戏和管理器：

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\tools\Repair-KnownMods.ps1 -GameRoot "你的游戏目录" -ModsRoot "你的模组暂存目录" -CheckOnly
```

核对输出后，去掉 `-CheckOnly` 执行；添加 `-Rollback` 可还原。只匹配已验证的文件组合，不会把所有 JSON 一律移除。其他版本的模组需要单独核验，不能套用此方法强行替换。

## 验证范围和已知限制

- 核心静态检查覆盖 1,100 个方法、525 处游戏引用、12 处 Harmony 声明，未发现失效引用。
- 本机游戏日志确认模组发现已启动，普通、特殊和约会三个 Spine 入口已安装；用户已反馈基础模组加载可用。
- 批量检查了 668 份“骨骼＋图集”组合。582 份为当时的加载器选择，定位到 3 款模组在源目录和游戏目录中的 6 处选择错误，已应用备份切换并核对文件哈希。
- 解析器检查不等同于全部角色、皮肤、动画与 GPU 渲染实测。上述 3 款模组的每个动作和最终外观未逐项完成验收。
- **25 个未验收的附加补丁暂时停用**，包括部分装备、大厅增强及小游戏功能；`GearExport`、`SelectiveTitleCall`、`SpecialContent` 三个附加插件也暂未启用。详情见 [兼容性记录](docs/COMPATIBILITY.md)。
- 本次仅对所核对的 2.40.16 独立 PC 客户端做适配。后续游戏更新可能重新混淆类型和方法，需要重新核对。

## 源码与归属

- [BD2ModManager 原项目](https://github.com/bruhnn/BD2ModManager) 与 [LLsetnow 社区维护分支](https://github.com/LLsetnow/BD2ModManager)。管理器遵循上游 GPL-3.0，完整包及 Release 提供对应上游源码和许可证。
- [BrownDustX 分发与迁移工具](https://github.com/LLsetnow/BrownDustPlugin/tree/main/plugins/BrownDustX)，原作者 **lynesth / BrownDustX 社区**。本仓库提供个人适配工具及修改记录；BrownDustX 主体的完整原始源码不在本仓库中。
- [BepInEx](https://github.com/BepInEx/BepInEx) 与 [Configuration Manager](https://github.com/BepInEx/BepInEx.ConfigurationManager) 按各自许可证和上游归属保留。

本仓库的个人维护工作不代表原作者官方发行。各组件和第三方资源的权利、许可证分别保留，见 [第三方说明](THIRD_PARTY_NOTICES.md)。
