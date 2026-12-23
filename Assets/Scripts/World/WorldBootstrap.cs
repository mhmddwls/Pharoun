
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

    Material CreateMaterial(Color color)
    {
        Material material = new Material(Shader.Find("Standard"));
        material.color = color;
        return material;
    }

    GameObject CreatePrimitive(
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
            renderer.material = CreateMaterial(color);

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

        if (FindObjectOfType<CombatTouchUI>() == null)
            new GameObject("CombatTouchUI")
                .AddComponent<CombatTouchUI>();
    }

    void BuildWorld()
    {
        // Desert ground
        CreatePrimitive(
            PrimitiveType.Cube,
            "Desert",
            new Vector3(0, -0.6f, 0),
            new Vector3(180, 1, 180),
            new Color(0.76f, 0.62f, 0.38f)
        );

        // Nile River
        CreatePrimitive(
            PrimitiveType.Cube,
            "Nile",
            new Vector3(0, -0.02f, 35),
            new Vector3(18, 0.12f, 180),
            new Color(0.1f, 0.4f, 0.7f)
        );

        // Pyramids
        CreatePyramid(
            "Great Pyramid",
            new Vector3(-25, 0, 15),
            18
        );

        CreatePyramid(
            "Second Pyramid",
            new Vector3(-48, 0, 32),
            13
        );

        // Temple
        CreatePrimitive(
            PrimitiveType.Cube,
            "Ancient Temple",
            new Vector3(25, 2, 5),
            new Vector3(22, 5, 16),
            new Color(0.72f, 0.58f, 0.4f)
        );

        // Lighting
        Light sun = FindObjectOfType<Light>();

        if (sun == null)
        {
            GameObject sunObject = new GameObject("Sun");
            sun = sunObject.AddComponent<Light>();
        }

        sun.type = LightType.Directional;
        sun.intensity = 1.2f;
        sun.transform.rotation =
            Quaternion.Euler(50, -30, 0);
    }

    void CreatePlayer()
    {
        GameObject player = new GameObject("Player");

        player.transform.position =
            new Vector3(0, 1, -10);

        player.AddComponent<CharacterController>();
        player.AddComponent<PlayerController>();
        player.AddComponent<WeaponController>();
        player.AddComponent<PlayerHealth>();

        // Player visual
        GameObject visual = CreatePrimitive(
            PrimitiveType.Capsule,
            "PlayerVisual",
            player.transform.position,
            new Vector3(0.65f, 1f, 0.65f),
            new Color(0.2f, 0.3f, 0.2f)
        );

        Collider visualCollider =
            visual.GetComponent<Collider>();

        if (visualCollider != null)
            Destroy(visualCollider);

        visual.transform.SetParent(player.transform);
        visual.transform.localPosition = Vector3.zero;

        // Main camera
        Camera camera = Camera.main;

        if (camera == null)
        {
            GameObject cameraObject =
                new GameObject("Main Camera");

            camera = cameraObject.AddComponent<Camera>();
            camera.tag = "MainCamera";
        }

        camera.transform.SetParent(player.transform);

        camera.transform.localPosition =
            new Vector3(0, 2.5f, -5);

        camera.transform.localRotation =
            Quaternion.Euler(15, 0, 0);

        // Camera touch control
        CameraLook cameraLook =
            camera.GetComponent<CameraLook>();

        if (cameraLook == null)
            cameraLook = camera.gameObject
                .AddComponent<CameraLook>();

        cameraLook.player = player.transform;
    }

    void CreateArtifacts()
    {
        for (int i = 0; i < 5; i++)
        {
            GameObject artifact = CreatePrimitive(
                PrimitiveType.Sphere,
                "Ancient Artifact " + i,
                new Vector3(5 + i * 4, 1, 5),
                Vector3.one * 0.8f,
                new Color(0.95f, 0.65f, 0.05f)
            );

            Collider col = artifact.GetComponent<Collider>();

            if (col != null)
                col.isTrigger = true;

            Rigidbody rb = artifact.AddComponent<Rigidbody>();
            rb.isKinematic = true;

            artifact.AddComponent<Artifact>();
        }
    }

    void CreateEnemy()
    {
        GameObject enemy = CreatePrimitive(
            PrimitiveType.Capsule,
            "Desert Guardian",
            new Vector3(10, 1, 14),
            Vector3.one,
            new Color(0.5f, 0.1f, 0.08f)
        );

        enemy.AddComponent<Enemy>();
    }

    void CreatePyramid(
        string pyramidName,
        Vector3 position,
        float height)
    {
        GameObject pyramid = CreatePrimitive(
            PrimitiveType.Cube,
            pyramidName + " Placeholder",
            position + Vector3.up * height * 0.25f,
            new Vector3(height, height * 0.5f, height),
            new Color(0.78f, 0.67f, 0.48f)
        );

        pyramid.transform.rotation =
            Quaternion.Euler(0, 45, 0);
    }
}
