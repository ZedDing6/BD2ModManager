# 兼容性记录

目标：独立 PC 客户端 2.40.16，BrownDustX 2.40.16.1。

核心适配已完成静态检查，并在本机日志中确认模组发现与三个 Spine 入口已安装。3 款模组的错误 JSON 已备份切换到同包可解析的 SKEL；各个动作和外观仍需按实际素材验收。

## 本版暂停的附加功能

- 补丁：BrownDustX.HarmonyPatches.AchievementStats
- 补丁：BrownDustX.HarmonyPatches.FiendHunterCharOrdering
- 补丁：BrownDustX.HarmonyPatches.GachaUIInfos
- 补丁：BrownDustX.HarmonyPatches.GearAutoLock
- 补丁：BrownDustX.HarmonyPatches.GearPopup
- 补丁：BrownDustX.HarmonyPatches.GearQuickFilter
- 补丁：BrownDustX.HarmonyPatches.GearQuickSwitchArrows
- 补丁：BrownDustX.HarmonyPatches.IllustViewerTweaks
- 补丁：BrownDustX.HarmonyPatches.LobbyAnimations
- 补丁：BrownDustX.HarmonyPatches.LobbyBGM
- 补丁：BrownDustX.HarmonyPatches.LobbySubtitles
- 补丁：BrownDustX.HarmonyPatches.FatedGuestHintsAlways
- 补丁：BrownDustX.HarmonyPatches.LobbyDecorationsLimit
- 补丁：BrownDustX.HarmonyPatches.MinimapTweaks
- 补丁：BrownDustX.HarmonyPatches.OriginalGameBugFixes
- 补丁：BrownDustX.HarmonyPatches.ResolutionChanges
- 补丁：BrownDustX.Plugins.SelectiveTitleCall
- 补丁：BrownDustX.HarmonyPatches.ShowDamagePreviewEvenIfKO
- 补丁：BrownDustX.HarmonyPatches.ShowEquipmentRank
- 补丁：BrownDustX.HarmonyPatches.ShowRefinementScore
- 补丁：BrownDustX.HarmonyPatches.Minigame_SlapSlapPop
- 补丁：BrownDustX.HarmonyPatches.TalentBikeRemoveSound
- 补丁：BrownDustX.HarmonyPatches.TextColorQoL
- 补丁：BrownDustX.HarmonyPatches.VolumeProfilesTweaks
- 补丁：BrownDustX.Plugins.SpecialContent
- 插件：BrownDustX.Plugins.GearExport
- 插件：BrownDustX.Plugins.SelectiveTitleCall
- 插件：BrownDustX.Plugins.SpecialContent

未将这些功能描述为已完成全面适配。它们的旧代码仍存在于 DLL 内，但本版不主动加载相应补丁或插件入口。

## 验证记录

- 核心：1,100 个方法、525 处游戏引用、12 处 Harmony 声明，静态错误 0。
- 素材：668 份骨骼/图集组合，582 份属于当时的实际选择；发现 3 款模组的 6 处选择错误。
- 6 处已处理文件的原始 JSON 备份、SKEL 与图集哈希复核通过。
- 未对全部模组执行完整画面、交互与动画验收。
