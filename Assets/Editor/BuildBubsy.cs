using UnityEditor;
using UnityEngine;

public class BuildBubsy
{
    [MenuItem("Build/Build macOS")]
    public static void Build()
    {
        string[] scenes = {
            "Assets/Scenes/MainMenu.unity",
            "Assets/Scenes/bubsyland.unity"
        };
        string outputPath = "/tmp/Bubsy3d.app";
        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = outputPath,
            target = BuildTarget.StandaloneOSX,
            options = BuildOptions.None
        };
        UnityEditor.BuildPipeline.BuildPlayer(options);
    }
}
