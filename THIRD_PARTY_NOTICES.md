# 第三方组件与个人维护范围

ZedDing6 个人维护兼容性适配、整合文档及模组故障处理工具。各组件分别保留原作者权利及许可证。

## BD2ModManager

- 原作者及项目：bruhnn，https://github.com/bruhnn/BD2ModManager
- 社区维护参考：https://github.com/LLsetnow/BD2ModManager
- 本包采用原项目 `v4.4.1` Windows portable 发行文件，未修改管理器主体。
- 对应源码提交：`8464a9d3c445f6fc0a24963545b8e9d82695d391`。
- 许可证：GPL-3.0，完整文本在 `licenses/BD2ModManager-GPL-3.0.txt`。对应源码随完整包的 `upstream-sources/` 及本仓库 Release 一起提供。

## BrownDustX 与迁移工具

- 原插件作者：lynesth / BrownDustX 社区。
- 分发与迁移工具参考：https://github.com/LLsetnow/BrownDustPlugin/tree/main/plugins/BrownDustX
- 个人改动：修正 2.40.16 客户端核心引用与补丁目标、补充日志、暂停未验收的附加功能，并同步版本资源。
- 本仓库不声称持有原插件主体或社区素材的原创权，也不以管理器的 GPL 许可证重新许可 BrownDustX、其资源或其他独立组件。原有授权与校验逻辑保留。
- 这里公开的是适配工具及个人维护说明，原插件主体完整源码不包含在本仓库。

## 加载框架与配置插件

- BepInEx：https://github.com/BepInEx/BepInEx ，使用上游 x64 5.4.22.0 包。
- Configuration Manager：https://github.com/BepInEx/BepInEx.ConfigurationManager ，使用上游 BepInEx5 v18.2 包；其许可证及 README 保留在原始压缩包内。
- Harmony、Mono.Cecil、MonoMod、K4os.Compression.LZ4 等依赖由相应上游组件携带，权利归原作者；个人适配不变更这些组件的许可。

## 排除内容

公开包不含游戏本体、游戏程序集、玩家模组图片/骨骼/音频，不含用户配置、日志、账号数据或本机路径。

本地验证或重新构建需要自行提供目标游戏和原始插件包。新增修复工具不包含玩家模组内容，仅记录已确认故障文件的哈希和处理方法。
