
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

[InitializeOnLoad]
public static class AutoCreateMainScene
{
    static AutoCreateMainScene()
    {
        EditorApplication.delayCall += CreateMainScene;
    }

    static void CreateMainScene()
    {
        string folder = "Assets/Scenes";
        string path = folder + "/Main.unity";

        if (!Directory.Exists(folder))
            Directory.CreateDirectory(folder);

        if (!File.Exists(path))
        {
            Scene scene = EditorSceneManager.NewScene(
                NewSceneSetup.EmptyScene,
                NewSceneMode.Single
            );

            GameObject cameraObject = new GameObject("Main Camera");
            Camera camera = cameraObject.AddComponent<Camera>();
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0, 5, -10);
            cameraObject.transform.LookAt(Vector3.zero);

            GameObject lightObject = new GameObject("Directional Light");
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;

            EditorSceneManager.SaveScene(scene, path);
        }

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(path, true)
        };

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("Main scene created and added to Build Settings.");
    }
}
