using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
#if MATHKINGDOM_FUSION
using Fusion;
#endif

// The SDK is installed through Photon, not bundled or downloaded by this script.
// These commands set up the source code and its generated network prefab.
public sealed class MathKingdomFusionSetup : IPreprocessBuildWithReport
{
    private const string Symbol = "MATHKINGDOM_FUSION";
    private const string PrefabPath = "Assets/Resources/MathKingdom/RacePeer.prefab";
    public int callbackOrder => 0;

    [MenuItem("Assignment/Enable Photon Multiplayer")]
    public static void Enable()
    {
        bool installed = AppDomain.CurrentDomain.GetAssemblies()
            .Any(a => a.GetType("Fusion.NetworkRunner", false) != null);
        if (!installed)
        {
            EditorUtility.DisplayDialog("Photon SDK not installed",
                "Download Photon Fusion 2, import its .unitypackage, then try this command again.", "OK");
            return;
        }
        AddDefine(NamedBuildTarget.Standalone);
        AddDefine(NamedBuildTarget.WebGL);
        PlayerSettings.runInBackground = true;
        AssetDatabase.SaveAssets();
        Debug.Log("Photon multiplayer enabled for Standalone and WebGL. Wait for compilation, " +
                  "then choose Assignment > Prepare Race Prefab.");
    }

    private static void AddDefine(NamedBuildTarget target)
    {
        string definitions = PlayerSettings.GetScriptingDefineSymbols(target);
        string[] values = definitions.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
        if (!values.Contains(Symbol))
            PlayerSettings.SetScriptingDefineSymbols(target, string.Join(";", values.Append(Symbol)));
    }

#if MATHKINGDOM_FUSION
    [MenuItem("Assignment/Prepare Race Prefab")]
    public static void Prepare()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(PrefabPath));
        AssetDatabase.Refresh();
        var existing = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        if (existing != null && existing.GetComponent<NetworkObject>() != null &&
            existing.GetComponent<MathKingdomRacePeer>() != null)
        {
            Debug.Log("Race prefab already exists. Rebuild the Fusion object table before the first test.");
            return;
        }
        GameObject generator = new GameObject("RacePeer");
        try
        {
            generator.AddComponent<NetworkObject>();
            generator.AddComponent<MathKingdomRacePeer>();
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(generator, PrefabPath);
            if (prefab == null) throw new InvalidOperationException("Unable to create race prefab.");
            AssetDatabase.SaveAssets();
            AssetDatabase.ImportAsset(PrefabPath, ImportAssetOptions.ForceUpdate);
            Debug.Log("Race prefab created at " + PrefabPath +
                ". Open Tools > Fusion > NetworkProjectConfig and click Rebuild Object Table.");
        }
        finally { UnityEngine.Object.DestroyImmediate(generator); }
    }
#endif

    public void OnPreprocessBuild(BuildReport report)
    {
#if !MATHKINGDOM_FUSION
        throw new BuildFailedException("Multiplayer branch: import Photon Fusion 2 and use " +
            "Assignment > Enable Photon Multiplayer before building.");
#else
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        if (prefab == null || prefab.GetComponent<NetworkObject>() == null ||
            prefab.GetComponent<MathKingdomRacePeer>() == null)
            throw new BuildFailedException("Run Assignment > Prepare Race Prefab before building.");
#endif
    }
}
