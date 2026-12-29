#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;
using System;

[InitializeOnLoad]
public static class KOPProjectSetup
{
    static KOPProjectSetup()
    {
        EditorApplication.delayCall += EnsureScene;
    }
    [MenuItem("KING OF PENALTIES/Create Startup Scene")]
    public static void EnsureScene()
    {
        string path="Assets/Scenes/Main.unity";
        if(!File.Exists(path))
        {
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var go=new GameObject("KOP Game Runtime");
            Type gameType = Type.GetType("KOPGame, Assembly-CSharp");
            if (gameType != null)
                go.AddComponent(gameType);
            else
                Debug.LogError("KOPGame type was not found in Assembly-CSharp.");
            EditorSceneManager.SaveScene(scene,path);
        }
        var scenes=new EditorBuildSettingsScene[]{new EditorBuildSettingsScene(path,true)};
        EditorBuildSettings.scenes=scenes;
        PlayerSettings.productName="KING OF PENALTIES";
        PlayerSettings.companyName="Original Studio";
        PlayerSettings.bundleVersion="13.10";
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel23;
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android,"com.originalstudio.kingofpenalties");
        AssetDatabase.SaveAssets();
    }
}
#endif
