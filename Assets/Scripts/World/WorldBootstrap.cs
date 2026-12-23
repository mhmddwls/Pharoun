
using UnityEngine;

public class WorldBootstrap : MonoBehaviour
{
    private static WorldBootstrap instance;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Init()
    {
        if (FindObjectOfType<WorldBootstrap>() == null)
            new GameObject("WorldBootstrap").AddComponent<WorldBootstrap>();
    }

    Material Mat(Color color)
    {
        Shader shader = null;

        if (UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline != null)
        {
            shader = Shader.Find("Universal Render Pipeline/Lit");

            if (shader == null)
                shader = Shader.Find("Universal Render Pipeline/Unlit");
        }

        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null) shader = Shader.Find("Unlit/Color");
        if (shader == null) shader = Shader.Find("Sprites/Default");

        if (shader == null)
        {
            Debug.LogError("No compatible shader was found.");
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
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

        CreateGameSystems();
        BuildWorld();
        CreatePlayer();
        CreateArtifacts();
        CreateEnemy();

        Debug.Log("Pharaoh world created.");
    }

    void CreateGameSystems()
    {
        if (FindObjectOfType<GameManager>() == null)
            new GameObject("GameManager").AddComponent<GameManager>();

        if (FindObjectOfType<QuestManager>() == null)
            new GameObject("QuestManager").AddComponent<QuestManager>();

        if (FindObjectOfType<MobileGameControls>() == null)
            new GameObject("MobileGameControls").AddComponent<MobileGameControls>();
    }

    void BuildWorld()
    {
        RenderSettings.ambientLight = new Color(0.65f, 0.62f, 0.55f);

        GameObject ground = Prim(
            PrimitiveType.Plane,
            "Desert",
            new Vector3(0, 0, 0),
            new Vector3(18, 1, 18),
            new Color(0.76f, 0.62f, 0.38f)
        );

        ground.isStatic = true;

        Prim(
            PrimitiveType.Cube,
            "Nile",
            new Vector3(0, 0.08f, 35),
            new Vector3(18, 0.12f, 180),
            new Color(0.08f, 0.35f, 0.65f)
        );

        Pyramid("Great Pyramid Placeholder",
            new Vector3(-25, 0, 15), 18);

        Pyramid("Second Pyramid Placeholder",
            new Vector3(-48, 0, 32), 13);

        Prim(
            PrimitiveType.Cube,
            "Ancient Temple",
            new Vector3(25, 2.5f, 5),
            new Vector3(22, 5, 16),
            new Color(0.72f, 0.58f, 0.40f)
        );

        GameObject sun = new GameObject("Sun");
        Light light = sun.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.25f;
        sun.transform.rotation = Quaternion.Euler(50, -30, 0);
    }

    void Pyramid(string objectName, Vector3 position, float height)
    {
        GameObject pyramid = Prim(
            PrimitiveType.Cube,
            objectName,
            position + Vector3.up * height * 0.25f,
            new Vector3(height, height * 0.5f, height),
            new Color(0.78f, 0.67f, 0.48f)
        );

        pyramid.transform.rotation = Quaternion.Euler(0, 45, 0);
    }

    void CreatePlayer()
    {
        GameObject player = new GameObject("Player");
        player.transform.position = new Vector3(0, 0, -10);

        player.AddComponent<PlayerSetup>();

        CharacterController controller =
            player.GetComponent<CharacterController>();

        if (controller != null)
        {
            controller.height = 2f;
            controller.radius = 0.4f;
            controller.center = new Vector3(0, 1f, 0);
            controller.minMoveDistance = 0f;
        }

        GameObject visual = Prim(
            PrimitiveType.Capsule,
            "PlayerVisual",
            player.transform.position + Vector3.up,
            new Vector3(0.65f, 1f, 0.65f),
            new Color(0.18f, 0.28f, 0.18f)
        );

        Collider visualCollider = visual.GetComponent<Collider>();
        if (visualCollider != null)
            Destroy(visualCollider);

        visual.transform.SetParent(player.transform);
        visual.transform.localPosition = Vector3.up;

        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";

        Camera camera = cameraObject.AddComponent<Camera>();
        camera.fieldOfView = 65f;
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 500f;

        cameraObject.AddComponent<AudioListener>();

        cameraObject.transform.SetParent(player.transform);
        cameraObject.transform.localPosition = new Vector3(0, 2.5f, -5);

        CameraLook look = cameraObject.AddComponent<CameraLook>();
        look.player = player.transform;
    }

    void CreateArtifacts()
    {
        Vector3[] positions =
        {
            new Vector3(-4, 0.8f, -2),
            new Vector3( 0, 0.8f,  2),
            new Vector3( 4, 0.8f,  5),
            new Vector3(-5, 0.8f,  8),
            new Vector3( 5, 0.8f, 10)
        };

        for (int i = 0; i < positions.Length; i++)
        {
            GameObject artifact = Prim(
                PrimitiveType.Sphere,
                "Ancient Artifact " + (i + 1),
                positions[i],
                Vector3.one * 0.8f,
                new Color(1f, 0.68f, 0.05f)
            );

            Collider col = artifact.GetComponent<Collider>();
            if (col != null)
                col.isTrigger = true;

            Rigidbody rb = artifact.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;

            Artifact data = artifact.AddComponent<Artifact>();
            data.artifactName = "Ancient Artifact " + (i + 1);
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

    void OnGUI()
    {
        GUI.color = new Color(0, 0, 0, 0.75f);
        GUI.Box(new Rect(12, 12, 230, 75), "");

        GUI.color = Color.white;
        GUI.Label(new Rect(25, 20, 220, 25),
            "PHARAOH: ANCIENT EGYPT");

        int artifacts = GameManager.Instance != null
            ? GameManager.Instance.Artifacts : 0;

        GUI.Label(new Rect(25, 48, 220, 25),
            "Artifacts: " + artifacts);

        GUI.color = new Color(0, 0, 0, 0.65f);
        GUI.Box(new Rect(12, 95, 250, 65), "");

        GUI.color = Color.white;
        GUI.Label(new Rect(25, 102, 235, 25),
            "MISSION: Explore the desert");

        GUI.Label(new Rect(25, 128, 235, 25),
            "Collect the golden artifacts");
    }
}
