# 实现原理

## 场景与流程

```mermaid
flowchart LR
    A["Loading"] --> B["Game / Level"]
    B --> C["GameManager 初始化<br/>小鸟队列 + 猪列表"]
    C --> D["玩家拖拽小鸟"]
    D --> E["松手发射<br/>SpringJoint2D 断开"]
    E --> F{"碰撞速度判定"}
    F --> G["猪扣血 / 死亡"]
    G --> H{"猪清空?"}
    H -- 是 --> I["胜利面板"]
    H -- 否 --> J{"还有鸟?"}
    J -- 是 --> D
    J -- 否 --> K["失败面板"]
```

## 核心脚本

| 脚本 | 关键实现 |
| --- | --- |
| `Bird.cs` | `OnMouseDown` 设 `isClick` 并把刚体设为 kinematic；`Update` 里把鼠标屏幕坐标转世界坐标，限制在 `MaxDis = 3` 的圆内；`OnMouseUp` 恢复动力学、断开 `SpringJoint2D`、播放拖尾 |
| `Pig.cs` | `OnCollisionEnter2D` 取 `collision.relativeVelocity.magnitude`，> 8 直接死，4–8 扣血并换 `Hurt` 贴图 |
| `GameManager.cs` | 单例；`Birds` 列表控制当前激活哪只鸟；`Pig` 列表统计剩余猪；`NextBird()` 判断胜负并切鸟/显示面板 |
| `Boom.cs` | 爆炸特效，`Destroy(gameObject, 0.59f)` |
| `WinStart.cs` | 胜利动画播完后回调 `GameManager.ShowStart()` |

## 弹弓

- 小鸟挂 `SpringJoint2D`，锚点是弹弓上的 `RightPos`。
- 拖拽时把位置限制在以 `RightPos` 为圆心、半径 3 的圆内。
- `OnMouseUp` 里 `rb.isKinematic = false`，弹簧连接断开，小鸟按弹簧积累的力飞出去。

## 猪的受伤判定

```csharp
if (collision.relativeVelocity.magnitude > MaxSpeed) Die();
else if (m < MaxSpeed && m > MinSpeed) { PigBlood--; if (PigBlood == 0) Die(); }
```

- `MaxSpeed = 8`、`MinSpeed = 4`，`PigBlood = 2`。
- 建筑倒塌时猪被砸中的相对速度通常落在 4–8，所以要砸两次。

## 资源

| 目录 | 内容 |
| --- | --- |
| `Assets/Image` | 小鸟、绿猪、木头、石头、UI 图集（`BIRDS_1.png`、`BLOCKS_1.png`、`MENU.png` 等） |
| `Assets/Prefab` | 小鸟、猪、建筑预制体 |
| `Assets/Animation` | 动画片段 |
| `Assets/Music` | 音效 |
| `Assets/PocketRPG Trails` | 拖尾特效插件（教程附带） |
| `Assets/Standard Assets` | Unity 标准资源 |

## 版本

- `ProjectSettings/ProjectVersion.txt`：`2019.3.2f1`。
- 工程内没有使用 ECS、URP 等 2020+ 特性，按 2019.3 打开即可。