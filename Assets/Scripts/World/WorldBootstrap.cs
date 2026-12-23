
using UnityEngine;

public class WorldBootstrap : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Init()
    {
        if (FindObjectOfType<WorldBootstrap>() == null)
        {
            new GameObject("WorldBootstrap")
                .AddComponent<WorldBootstrap>();
        }
    }

    Material Mat(Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");

        if (shader == null)
            shader = Shader.Find("Universal Render Pipeline/Unlit");

        if (shader == null)
            shader = Shader.Find("Standard");

        if (shader == null)
            shader = Shader.Find("Unlit/Color");

        if (shader == null)
        {
            Debug.LogError("No compatible shader found!");
            return null;
        }

        Material material = new Material(shader);
        material.color = color;

        return material;
    }

    GameObject Prim(
        PrimitiveType type,
        string objectName,
        Vector3 position,
        Vector3 scale,
        Color color)
    {
        GameObject obj = GameObject.CreatePrimitive(type);

        obj.name = objectName;
        obj.transform.position = position;
        obj.transform.localScale = scale;

        Renderer renderer = obj.GetComponent<Renderer>();

        if (renderer != null)
        {
            Material material = Mat(color);

            if (material != null)
                renderer.material = material;
        }

        return obj;
    }

    void Start()
    {
        CreateGameSystems();
        BuildWorld();
        CreatePlayer();
        CreateArtifacts();
        CreateEnemy();
    }

    void CreateGameSystems()
    {
        if (FindObjectOfType<GameManager>() == null)
            new GameObject("GameManager")
                .AddComponent<GameManager>();

        if (FindObjectOfType<QuestManager>() == null)
            new GameObject("QuestManager")
                .AddComponent<QuestManager>();

        if (FindObjectOfType<SimpleHUD>() == null)
            new GameObject("HUD")
                .AddComponent<SimpleHUD>();

        if (FindObjectOfType<WeaponTouchUI>() == null)
            new GameObject("WeaponTouchUI")
                .AddComponent<WeaponTouchUI>();

        if (FindObjectOfType<QuestUI>() == null)
            new GameObject("QuestUI")
                .AddComponent<QuestUI>();
    }

    void BuildWorld()
    {
        // Desert
        Prim(
            PrimitiveType.Cube,
            "Desert",
            new Vector3(0, -0.6f, 0),
            new Vector3(180, 1, 180),
            new Color(0.76f, 0.62f, 0.38f)
        );

        // Nile River
        Prim(
            PrimitiveType.Cube,
            "Nile",
            new Vector3(0, -0.02f, 35),
            new Vector3(18, 0.12f, 180),
            new Color(0.1f, 0.4f, 0.7f)
        );

        // Pyramids
        Pyramid(
            "Great Pyramid",
            new Vector3(-25, 0, 15),
            18
        );

        Pyramid(
            "Second Pyramid",
            new Vector3(-48, 0, 32),
            13
        );

        // Ancient Temple
        Prim(
            PrimitiveType.Cube,
            "Ancient Temple",
            new Vector3(25, 2, 5),
            new Vector3(22, 5, 16),
            new Color(0.72f, 0.58f, 0.4f)
        );

        // Sun Light
        GameObject sun = new GameObject("Sun");

        Light light = sun.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.2f;

        sun.transform.rotation =
            Quaternion.Euler(50, -30, 0);
    }

    void CreatePlayer()
    {
        GameObject player = new GameObject("Player");

        player.transform.position =
            new Vector3(0, 1, -10);

        player.AddComponent<PlayerSetup>();

        // Player Visual
        GameObject visual = Prim(
            PrimitiveType.Capsule,
            "PlayerVisual",
            player.transform.position,
            new Vector3(0.65f, 1, 0.65f),
            new Color(0.2f, 0.3f, 0.2f)
        );

        Collider visualCollider =
            visual.GetComponent<Collider>();

        if (visualCollider != null)
            Destroy(visualCollider);

        visual.transform.SetParent(player.transform);
        visual.transform.localPosition = Vector3.zero;

        // Main Camera
        GameObject cameraObject =
            new GameObject("Main Camera");

        Camera camera =
            cameraObject.AddComponent<Camera>();

        camera.tag = "MainCamera";

        cameraObject.transform.SetParent(player.transform);

        cameraObject.transform.localPosition =
            new Vector3(0, 2.5f, -5);

        CameraLook look =
            cameraObject.AddComponent<CameraLook>();

        look.player = player.transform;
    }

    void CreateArtifacts()
    {
        for (int i = 0; i < 5; i++)
        {
            GameObject artifact = Prim(
                PrimitiveType.Sphere,
                "Ancient Artifact " + i,
                new Vector3(5 + i * 4, 1, 5),
                Vector3.one * 0.8f,
                new Color(0.95f, 0.65f, 0.05f)
            );

            Collider artifactCollider =
                artifact.GetComponent<Collider>();

            if (artifactCollider != null)
                artifactCollider.isTrigger = true;

            Rigidbody body =
                artifact.AddComponent<Rigidbody>();

            body.isKinematic = true;

            Artifact data =
                artifact.AddComponent<Artifact>();

            data.artifactName =
                "Ancient Artifact " + (i + 1);
        }
    }

    void CreateEnemy()
    {
        GameObject enemy = Prim(
            PrimitiveType.Capsule,
            "Desert Guardian",
            new Vector3(10, 1, 14),
            Vector3.one,
            new Color(0.5f, 0.1f, 0.08f)
        );

        enemy.AddComponent<Enemy>();
    }

    void Pyramid(
        string objectName,
        Vector3 position,
        float height)
    {
        GameObject pyramid = Prim(
            PrimitiveType.Cube,
            objectName + " Placeholder",
            position + Vector3.up * height * 0.25f,
            new Vector3(height, height * 0.5f, height),
            new Color(0.78f, 0.67f, 0.48f)
        );

        pyramid.transform.rotation =
            Quaternion.Euler(0, 45, 0);
    }
}
