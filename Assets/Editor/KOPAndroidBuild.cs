#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using System.IO;
using System.Linq;

public static class KOPAndroidBuild
{
    [MenuItem("KING OF PENALTIES/Build Android APK")]
    public static void BuildAPK()
    {
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
        {
            EditorUtility.DisplayDialog("Android module missing", "ثبّت Android Build Support مع SDK/NDK وOpenJDK من Unity Hub ثم أعد فتح المشروع.", "OK");
            return;
        }

        string[] scenes = System.Array.FindAll(EditorBuildSettings.scenes, s => s.enabled).Select(s => s.path).ToArray();
        if (scenes.Length == 0)
        {
            EditorUtility.DisplayDialog("No scenes", "لا يوجد مشهد مضاف إلى Build Settings.", "OK");
            return;
        }

        string folder = Path.GetFullPath("Builds/Android");
        Directory.CreateDirectory(folder);
        string apk = Path.Combine(folder, "KING_OF_PENALTIES_13.10.apk");
        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = apk,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };
        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result == BuildResult.Succeeded)
        {
            EditorUtility.RevealInFinder(apk);
            EditorUtility.DisplayDialog("Build complete", "تم إنشاء APK هنا:\n" + apk, "تمام");
        }
        else
        {
            Debug.LogError("KOP Android build failed: " + report.summary.result + " | " + report.summary.totalErrors + " errors");
            EditorUtility.DisplayDialog("Build failed", "فشل إنشاء APK. افتح Console واقرأ أول خطأ أحمر.", "OK");
        }
    }
}
#endif
