# 怎么运行

## 环境

| 项目 | 要求 |
| --- | --- |
| 直接玩 | Windows 10 / 11，64 位 |
| 打开工程 | Unity 2019.3.2f1（2019.3.x 均可，2020+ 会提示升级） |
| 构建 | Unity 编辑器 + Windows Build Support 模块 |

## 直接玩

1. 从 [Release](https://github.com/1053278842/U3D_AngryBird/releases) 下载 `AngryBird-1.0.0.exe`
2. 双击解压到一个文件夹
3. 运行 `AngryBird.exe`

## 用 Unity 打开

1. Unity Hub → `Add` → 选择本仓库根目录
2. 首次打开会重新导入 `Assets`（约 15 MB，1–3 分钟）
3. 打开 `Assets/Scenes/Loading.unity`
4. 点编辑器上方的 `Play`

如果提示 Unity 版本不一致，选「继续」即可；用 2020+ 打开会触发资源升级，建议先用 2019.3.2f1。

## 命令行构建

```powershell
.\build.ps1 -Unity "C:\Program Files\Unity\Hub\Editor\2019.3.2f1\Editor\Unity.exe"
```

脚本实际执行：

```
Unity.exe -batchmode -quit -projectPath . -executeMethod BuildAngryBird.BuildWindows -buildTarget Win64 -logFile build.log
```

产物：`Build\AngryBird.exe`（同目录还有 `AngryBird_Data`）。

## 打包成免安装 exe

构建完成后，把 `Build` 目录打成 7-Zip 自解压包：

1. 安装 7-Zip；
2. 用 `7z.sfx` + 配置 + `Build` 目录的 7z 包，`RunProgram` 填 `AngryBird.exe`；
3. 生成 `AngryBird-1.0.0.exe`。

这一步是可选的，直接压缩 `Build` 目录发给别人也能运行。

## 目录

```
Assets/          工程资源
ProjectSettings/ 工程设置（含 Unity 版本）
Packages/        包依赖
build.ps1        命令行构建脚本
docs/            文档
```