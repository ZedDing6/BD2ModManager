# 本地重建 BrownDustX 核心适配版

需要 Windows、.NET Framework C# 编译器、Python 3、目标游戏/BepInEx，以及上游原始 `BrownDustX-2.40.15.1.zip`。游戏程序集和原始模组内容不随本仓库发布。

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\tools\Build-BrownDustX.ps1 -GameRoot "你的游戏目录" -SourceZip "原始BrownDustX-2.40.15.1.zip路径"
```

工具先核对游戏及基线包哈希，再从基线 DLL 迁移引用、安装目标和版本信息，最后以目标游戏程序集执行核心静态验证。构建结果放入 `build/`，不会自动安装或启动游戏。

`PortCore.cs` 的入口映射同时以函数签名和资源路径作检查；不通过时停止。它只保留本次已适配的核心补丁，不是通用混淆名破解器。

`ValidateCore.cs` 校验核心方法引用、Harmony 声明、初始化包装和原始校验逻辑。它不能替代游戏内实际加载、逐角色动画与 GPU 显示验证。重新构建时 MVID 会变化，DLL 哈希可能与发布文件不同。
