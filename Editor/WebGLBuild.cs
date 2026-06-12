using UnityEditor;
using UnityEngine;
using System.IO;

public class WebGLBuild {
    public static void BuildWebGLFromCommandLine() {
        string[] scenes = { "Assets/Scenes/Menu.unity" };
        string buildPath = "Builds/WebGL";
        string logPath = "build_log.txt";

        BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions {
            scenes = scenes,
            locationPathName = buildPath,
            target = BuildTarget.WebGL,
            options = BuildOptions.None
        };

        var report = BuildPipeline.BuildPlayer(buildPlayerOptions);

        string message = "";

        if (report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded) {
            message = "Build WebGL completada correctamente en: " + buildPath;
        } else {
            message = "Build falló con resultado: " + report.summary.result;
        }

        File.WriteAllText(logPath, message);
    }
}
