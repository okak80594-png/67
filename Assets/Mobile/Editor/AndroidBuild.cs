using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class AndroidBuild
{
    [MenuItem("Android Port/Build APK")]
    public static void Build()
    {
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.larp.round3");
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64 | AndroidArchitecture.ARMv7;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        EditorUserBuildSettings.buildAppBundle = false;
        Directory.CreateDirectory("Build");
        var report = BuildPipeline.BuildPlayer(
            EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
            "Build/28Round3.apk", BuildTarget.Android, BuildOptions.None);
        if (report.summary.result == BuildResult.Succeeded) EditorUtility.RevealInFinder("Build/28Round3.apk");
        else Debug.LogError("APK build failed, see Console.");
    }
}
