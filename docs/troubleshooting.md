# 常见问题

## Unity 打不开工程 / 提示版本不一致

工程是 Unity **2019.3.2f1**。2019.3.x 一般可以直接打开；2020+ 会提示升级资源，点「继续」也能开，但升级不可逆，建议先备份。

## 打开后场景是空的 / 资源丢失

首次打开需要重新导入 `Assets`（约 15 MB）。等进度条走完，再打开 `Assets/Scenes/Loading.unity`。

## 构建报错 `BuildAngryBird` 找不到

确认 `Assets/Editor/BuildAngryBird.cs` 存在，并且是编辑器脚本（在 `Editor` 目录下）。首次打开工程时 Unity 会编译脚本，编译完成后再执行构建。

## 命令行构建返回 110

Unity 没有许可证。打开 Unity Hub 登录账号，在 Preferences → Licenses 里激活一个 Personal 许可证，再执行。

## 构建成功但 exe 打不开

`AngryBird.exe` 需要和 `AngryBird_Data` 目录在一起，不能单独拷走。

## 打包后黑屏 / 没有声音

- 检查 `Build` 目录是否完整（`AngryBird_Data`、`UnityPlayer.dll`、`MonoBleedingEdge`）；
- 声音依赖 `Assets/Music` 里的资源，构建时会一起打进 `_Data`。

## 拖不动小鸟

鼠标必须点在**小鸟的碰撞体**上（`OnMouseDown` 是按物体触发的），点空白处不会拖。

## 猪打不死

猪的血量是 2，碰撞速度在 4–8 之间只扣 1 点血；要再补一下，或者用更快的速度直接撞死。