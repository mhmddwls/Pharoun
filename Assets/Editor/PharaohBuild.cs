
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using System.IO;

public static class PharaohBuild
{
    public static void BuildAndroid()
    {
        try
        {
            EditorUserBuildSettings.SwitchActiveBuildTarget(
                BuildTargetGroup.Android,
                BuildTarget.Android
            );

            string scenePath = AutoCreateMainScene.CreateMainScene();

            Directory.CreateDirectory("build/Android");

            EditorUserBuildSettings.buildAppBundle = false;

            BuildPlayerOptions options = new BuildPlayerOptions();

            options.scenes = new[] { scenePath };
            options.locationPathName =
                "build/Android/Pharaoh.apk";
            options.target = BuildTarget.Android;
            options.options = BuildOptions.None;

            BuildReport report = BuildPipeline.BuildPlayer(options);

            if (report.summary.result == BuildResult.Succeeded)
            {
                Debug.Log("PHARAOH APK BUILD SUCCESS!");
                EditorApplication.Exit(0);
            }
            else
            {
                Debug.LogError("PHARAOH APK BUILD FAILED!");
                EditorApplication.Exit(1);
            }
        }
        catch (System.Exception e)
        {
            Debug.LogException(e);
            EditorApplication.Exit(1);
        }
    }
}
