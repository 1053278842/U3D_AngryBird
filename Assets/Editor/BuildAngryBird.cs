using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// 命令行构建：Unity.exe -batchmode -quit -projectPath . -executeMethod BuildAngryBird.BuildWindows
/// 产物在 Build/AngryBird.exe。
/// </summary>
public static class BuildAngryBird
{
    [MenuItem("Build/Windows x64")]
    public static void BuildWindows()
    {
        string[] scenes =
        {
            "Assets/Scenes/Loading.unity",
            "Assets/Scenes/Game.unity",
            "Assets/Scenes/Level.unity"
        };

        Directory.CreateDirectory("Build");

        var options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = "Build/AngryBird.exe",
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        Debug.Log("Build result: " + report.summary.result + ", size: " + report.summary.totalSize);

        if (report.summary.result != BuildResult.Succeeded)
        {
            EditorApplication.Exit(1);
        }
    }
}