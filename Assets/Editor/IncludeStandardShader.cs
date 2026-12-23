
using UnityEngine;
using UnityEditor;

[InitializeOnLoad]
public static class IncludeStandardShader
{
    static IncludeStandardShader()
    {
        EditorApplication.delayCall += EnsureShader;
    }

    static void EnsureShader()
    {
        Shader standard = Shader.Find("Standard");

        if (standard == null)
        {
            Debug.LogError("Standard shader not found!");
            return;
        }

        Object[] assets =
            AssetDatabase.LoadAllAssetsAtPath(
                "ProjectSettings/GraphicsSettings.asset"
            );

        if (assets == null || assets.Length == 0)
        {
            Debug.LogError("GraphicsSettings not found!");
            return;
        }

        SerializedObject settings =
            new SerializedObject(assets[0]);

        SerializedProperty shaders =
            settings.FindProperty("m_AlwaysIncludedShaders");

        if (shaders == null)
        {
            Debug.LogError("Shader list not found!");
            return;
        }

        for (int i = 0; i < shaders.arraySize; i++)
        {
            if (shaders.GetArrayElementAtIndex(i)
                .objectReferenceValue == standard)
                return;
        }

        int index = shaders.arraySize;
        shaders.InsertArrayElementAtIndex(index);
        shaders.GetArrayElementAtIndex(index)
            .objectReferenceValue = standard;

        settings.ApplyModifiedProperties();
        AssetDatabase.SaveAssets();

        Debug.Log("Standard shader added successfully!");
    }
}
