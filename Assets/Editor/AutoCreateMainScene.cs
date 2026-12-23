
#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class AutoCreateMainScene
{
    static AutoCreateMainScene()
    {
        EditorApplication.delayCall += CreateMainScene;
    }

    private static void CreateMainScene()
    {
        const string folder = "Assets/Scenes";
        const string scenePath = "Assets/Scenes/Main.unity";

        if (File.Exists(scenePath))
            return;

        Directory.CreateDirectory(folder);

        Scene scene = EditorSceneManager.NewScene(
            NewSceneSetup.DefaultGameObjects,
            NewSceneMode.Single
        );

        GameObject world = new GameObject("WorldBootstrap");
        world.AddComponent<WorldBootstrap>();

        EditorSceneManager.SaveScene(scene, scenePath);
        AssetDatabase.Refresh();

        Debug.Log("Pharoun Main Scene Created!");
    }
}
#endif
