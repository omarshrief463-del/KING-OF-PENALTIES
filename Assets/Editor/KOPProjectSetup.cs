#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

[InitializeOnLoad]
public sealed class KOPProjectSetup : IPreprocessBuildWithReport
{
    private const string ScenePath = "Assets/Scenes/Main.unity";
    public int callbackOrder => 0;

    static KOPProjectSetup()
    {
        EditorApplication.delayCall += RepairProjectSettings;
    }

    [MenuItem("KING OF PENALTIES/Repair Startup Scene and Android Settings")]
    public static void RepairProjectSettings()
    {
        if (!File.Exists(ScenePath))
        {
            Debug.LogError("KOP: Startup scene is missing: " + ScenePath);
            return;
        }
        // The scene stores the KOPGame script by GUID. Avoid a direct KOPGame type
        // dependency in the Editor assembly; this prevents stale editor compile references.
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        ApplyAndroidSettings();
        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        Debug.Log("KOP 13.12: Startup scene and Android settings prepared.");
    }

    private static void ApplyAndroidSettings()
    {
        PlayerSettings.productName = "KING OF PENALTIES";
        PlayerSettings.companyName = "Original Studio";
        PlayerSettings.bundleVersion = "13.12";
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.originalstudio.kingofpenalties");
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel23;
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel35;
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
    }

    public void OnPreprocessBuild(BuildReport report)
    {
        if (report.summary.platform == BuildTarget.Android)
        {
            ApplyAndroidSettings();
            Debug.Log("KOP 13.12: Enforced Android target API 35 before build.");
        }
    }
}
#endif
