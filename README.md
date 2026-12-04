# U3D_AngryBird

**拉弹弓、打绿猪：跟着教程复刻的愤怒的小鸟，四个场景。**

Unity 2019.3.2f1 的 2D 工程，按住小鸟往后拖、松手发射，撞掉所有绿猪过关。素材来自教程，代码是自己跟着敲的。

![游戏画面](docs/images/gameplay.png)

## 这是什么

一个横版弹弓射击小游戏：左边是弹弓和小鸟，右边是木头和石头搭的猪窝，绿猪躲在里面。

拉弹弓 → 松手 → 小鸟飞出去撞建筑 → 猪被砸中掉血 / 建筑倒塌，全部绿猪清掉就过关，鸟用完还没清完就失败。

## 能干什么

- **直接玩**：Release 里有 Windows 免安装包，解压双击 `AngryBird.exe`。
- **改关卡**：`Assets/Scenes` 下四个场景（Loading / Game / Level / BladeMaster 示例），用 Unity 打开即可编辑。
- **看实现**：弹弓用 `SpringJoint2D`，拖拽用鼠标世界坐标换算，猪的受伤按碰撞相对速度阈值判定。
- **换素材**：`Assets/Image` 里有小鸟、绿猪、木头、石头的精灵图，都是教程素材。

## Quick Start

**直接玩**

1. 从 [Release](https://github.com/1053278842/U3D_AngryBird/releases) 下载 `AngryBird-1.0.0.exe`
2. 解压后运行 `AngryBird.exe`

**用 Unity 打开**

1. 安装 Unity **2019.3.2f1**（其他 2019.3+ 版本会提示升级）
2. Unity Hub → Add → 选择本仓库目录
3. 打开 `Assets/Scenes/Loading.unity`，点 Play

**命令行构建 Windows x64**

```powershell
.\build.ps1 -Unity "C:\Program Files\Unity\Hub\Editor\2019.3.2f1\Editor\Unity.exe"
```

产物在 `Build\AngryBird.exe`。

## 怎么玩

| 操作 | 说明 |
| --- | --- |
| 鼠标按住小鸟 | 抓住小鸟 |
| 往后拖动 | 拉弹弓，最远 3 个单位 |
| 松开鼠标 | 发射 |
| 打掉全部绿猪 | 过关 |
| 小鸟用完还有猪 | 失败，可重开 |

## 工程结构

```
Assets/
├── Scenes/            # Loading、Game、Level
├── ScriptS/           # Bird、Pig、GameManager、Boom、WinStart
├── Image/             # 小鸟、绿猪、木头、石头、UI 精灵
├── Prefab/            # 小鸟、猪、建筑预制体
├── Animation/         # 动画
├── Music/             # 音效
├── PocketRPG Trails/  # 拖尾特效（教程附带）
└── Standard Assets/   # Unity 标准资源
ProjectSettings/
Packages/
```

核心脚本：

| 脚本 | 作用 |
| --- | --- |
| `Bird.cs` | 拖拽、限制拉伸距离、松手发射、拖尾 |
| `Pig.cs` | 按碰撞速度扣血/死亡 |
| `GameManager.cs` | 小鸟队列、猪的数量、胜负面板 |
| `Boom.cs` | 爆炸特效，0.59 秒后销毁 |

## 文档

- [怎么运行](docs/getting-started.md)：Unity 版本、打开工程、构建
- [玩法说明](docs/usage.md)：弹弓、猪的血量、胜负
- [实现原理](docs/architecture.md)：场景、脚本、物理参数
- [常见问题](docs/troubleshooting.md)：版本升级、缺包、构建失败
- [整理记录](docs/changes.md)：相对原始工程的改动

## 说明

- 工程来自教程（麦口 / siki 等），美术素材版权归原作者，仓库仅作学习记录。
- 原始工程带 427 MB 的 `Library/` 缓存，已剔除；`Assets` 实际只有约 15 MB。
- 仓库只保留源码和工程文件，构建产物在 Release。