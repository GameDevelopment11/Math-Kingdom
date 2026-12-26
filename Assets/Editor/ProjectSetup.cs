using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using System.IO;

[InitializeOnLoad]
public static class ProjectSetup
{
    private const string ScenePath = "Assets/Scenes/Main.unity";
    static ProjectSetup() => EditorApplication.delayCall += EnsureScene;
    [MenuItem("Assignment/Generate Main Scene")]
    public static void EnsureScene()
    {
        var settings = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
        if (settings.Length > 0) { var so = new SerializedObject(settings[0]); var input = so.FindProperty("activeInputHandler"); if (input != null && input.intValue != 2) { input.intValue = 2; so.ApplyModifiedPropertiesWithoutUndo(); } }
        if (File.Exists(ScenePath)) { EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) }; return; }
        Directory.CreateDirectory("Assets/Scenes");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var root = new GameObject("Game Bootstrap");
        root.AddComponent<GameBootstrap>();
        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.Refresh();
        Debug.Log("Main scene created. Open Assets/Scenes/Main.unity and press Play.");
    }
    [MenuItem("Assignment/Recreate Main Scene (if missing or broken)")]
    public static void RecreateScene()
    {
        if (!EditorUtility.DisplayDialog("Recreate Main Scene", "Replace Main with the default game scene?", "Recreate", "Cancel")) return;
        AssetDatabase.DeleteAsset(ScenePath);
        EnsureScene();
    }
    [MenuItem("Assignment/Build WebGL")]
    public static void BuildWeb()
    {
        EnsureScene();
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL)
        {
            Debug.LogError("Switch the build target to WebGL first (File > Build Profiles).");
            return;
        }
        Directory.CreateDirectory("WebGLBuild");
        var report = BuildPipeline.BuildPlayer(new[] { ScenePath }, "WebGLBuild",
            BuildTarget.WebGL, BuildOptions.None);
        Debug.Log("WebGL build result: " + report.summary.result);
    }
}
