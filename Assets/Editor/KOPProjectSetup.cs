#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using System.IO;

[InitializeOnLoad]
public static class KOPProjectSetup
{
    const string ScenePath = "Assets/Scenes/Main.unity";
    const string GameScriptPath = "Assets/Scripts/KOPGame.cs";

    static KOPProjectSetup()
    {
        EditorApplication.delayCall += EnsureStartupScene;
    }

    [MenuItem("KING OF PENALTIES/Repair Startup Scene")]
    public static void EnsureStartupScene()
    {
        if (!File.Exists(ScenePath))
        {
            Directory.CreateDirectory("Assets/Scenes");
            var created = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorSceneManager.SaveScene(created, ScenePath);
            AssetDatabase.Refresh();
        }

        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        var root = GameObject.Find("KOP Game Runtime");
        if (root == null) root = new GameObject("KOP Game Runtime");

        var script = AssetDatabase.LoadAssetAtPath<MonoScript>(GameScriptPath);
        Type gameType = script != null ? script.GetClass() : null;
        if (gameType == null)
        {
            Debug.LogError("KOP startup repair: KOPGame.cs did not compile or its class could not be loaded.");
        }
        else if (root.GetComponent(gameType) == null)
        {
            root.AddComponent(gameType);
            Debug.Log("KOP startup repair: KOPGame was attached to the startup scene.");
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.Refresh();

        // Rebuild the scene list from the actual asset path so Unity writes its real GUID.
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        PlayerSettings.productName = "KING OF PENALTIES";
        PlayerSettings.companyName = "Original Studio";
        PlayerSettings.bundleVersion = "13.11";
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel23;
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.originalstudio.kingofpenalties");
        AssetDatabase.SaveAssets();
    }
}
#endif
