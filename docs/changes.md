# 整理记录

## 原始状态

`E:\AngryBird\AngryBird` 是一个 Unity 2019.3.2f1 工程，打开过、带完整缓存：

| 目录 | 大小 |
| --- | --- |
| `Assets` | 15.4 MB |
| `Library` | 427.7 MB |
| `obj` / `Logs` / `.vs` | 约 0.5 MB |
| 合计 | 443.7 MB |

没有 README、没有文档、没有 Release，也没有构建产物。

## 这次做的

| 改动 | 说明 |
| --- | --- |
| 剔除缓存 | 删除 `Library/`、`Temp/`、`obj/`、`.vs/`、`Logs/`，只保留 `Assets`、`ProjectSettings`、`Packages`，仓库约 15.6 MB |
| `.gitignore` | 忽略 Unity 生成目录和构建产物 |
| `Assets/Editor/BuildAngryBird.cs` | 新增命令行构建入口，`Build/Windows x64` 菜单和 batchmode 都能用 |
| `build.ps1` | 调 Unity batchmode 构建 Windows x64 |
| `README.md` | 落地页：定位、菜单图、玩法、Quick Start、工程结构 |
| `docs/` | 运行、玩法、实现原理、常见问题、本记录 |

## 构建说明

- 工程里 `Loading.unity` 和 `Level.unity` 都是**空场景**（只有相机和光照，10 KB），实际关卡只有 `Game.unity` 一个。
- 原工程没有场景切换脚本，所以游戏是单关卡；构建时把 `Game.unity` 放在第一个，避免启动后停在空白的 Loading 场景。

## 没有改的部分

- 四个场景、所有脚本、预制体、素材全部保持原样。
- 没有改玩法数值（`MaxDis = 3`、`PigBlood = 2`、`MaxSpeed = 8`、`MinSpeed = 4`）。
- 没有升级 Unity 版本，`ProjectVersion.txt` 仍是 `2019.3.2f1`。

## 待办

- 构建 Windows x64 并发布 Release（需要本机 Unity 激活许可证）。
- 录制游戏 GIF 作为 README 首图。