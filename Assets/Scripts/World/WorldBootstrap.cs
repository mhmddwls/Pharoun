
using UnityEngine;

public class WorldBootstrap : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Init()
    {
        if (FindObjectOfType<WorldBootstrap>() == null)
            new GameObject("WorldBootstrap").AddComponent<WorldBootstrap>();
    }

    Material Mat(Color c)
    {
        Material m = new Material(Shader.Find("Standard"));
        m.color = c;
        return m;
    }

    GameObject Prim(PrimitiveType type, string n,
        Vector3 p, Vector3 s, Color c)
    {
        GameObject o = GameObject.CreatePrimitive(type);
        o.name = n;
        o.transform.position = p;
        o.transform.localScale = s;

        Renderer r = o.GetComponent<Renderer>();
        if (r != null) r.material = Mat(c);

        return o;
    }

    void Start()
    {
        if (FindObjectOfType<GameManager>() == null)
            new GameObject("GameManager").AddComponent<GameManager>();

        if (FindObjectOfType<QuestManager>() == null)
            new GameObject("QuestManager").AddComponent<QuestManager>();

        if (FindObjectOfType<SimpleHUD>() == null)
            new GameObject("HUD").AddComponent<SimpleHUD>();

        if (FindObjectOfType<CombatTouchUI>() == null)
            new GameObject("CombatTouchUI").AddComponent<CombatTouchUI>();

        if (FindObjectOfType<WeaponTouchUI>() == null)
            new GameObject("WeaponTouchUI").AddComponent<WeaponTouchUI>();

        BuildWorld();
        CreatePlayer();
        CreateArtifacts();
        CreateEnemy();
    }

    void BuildWorld()
    {
        Prim(PrimitiveType.Cube, "Desert",
            new Vector3(0, -0.6f, 0),
            new Vector3(180, 1, 180),
            new Color(0.76f, 0.62f, 0.38f));

        Prim(PrimitiveType.Cube, "Nile",
            new Vector3(0, -0.02f, 35),
            new Vector3(18, 0.12f, 180),
            new Color(0.1f, 0.4f, 0.7f));

        Pyramid("Great Pyramid", new Vector3(-25, 0, 15), 18);
        Pyramid("Second Pyramid", new Vector3(-48, 0, 32), 13);

        Prim(PrimitiveType.Cube, "Ancient Temple",
            new Vector3(25, 2, 5),
            new Vector3(22, 5, 16),
            new Color(0.72f, 0.58f, 0.4f));

        GameObject sun = new GameObject("Sun");
        Light light = sun.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.2f;
        light.transform.rotation = Quaternion.Euler(50, -30, 0);
    }

    void CreatePlayer()
    {
        GameObject player = new GameObject("Player");
        player.transform.position = new Vector3(0, 1, -10);

        player.AddComponent<CharacterController>();
        player.AddComponent<PlayerController>();
        player.AddComponent<WeaponController>();
        player.AddComponent<WeaponInventory>();
        player.AddComponent<PlayerHealth>();

        GameObject visual = Prim(PrimitiveType.Capsule,
            "PlayerVisual", player.transform.position,
            new Vector3(0.65f, 1, 0.65f),
            new Color(0.2f, 0.3f, 0.2f));

        Destroy(visual.GetComponent<Collider>());
        visual.transform.SetParent(player.transform);
        visual.transform.localPosition = Vector3.zero;

        GameObject cameraObject = new GameObject("Main Camera");
        Camera cam = cameraObject.AddComponent<Camera>();
        cam.tag = "MainCamera";

        cameraObject.transform.SetParent(player.transform);
        cameraObject.transform.localPosition = new Vector3(0, 2.5f, -5);

        CameraLook look = cameraObject.AddComponent<CameraLook>();
        look.player = player.transform;
    }

    void CreateArtifacts()
    {
        for (int i = 0; i < 5; i++)
        {
            GameObject a = Prim(PrimitiveType.Sphere,
                "Ancient Artifact " + i,
                new Vector3(5 + i * 4, 1, 5),
                Vector3.one * 0.8f,
                new Color(0.95f, 0.65f, 0.05f));

            a.GetComponent<Collider>().isTrigger = true;
            a.AddComponent<Rigidbody>().isKinematic = true;
            a.AddComponent<Artifact>();
        }
    }

    void CreateEnemy()
    {
        GameObject enemy = Prim(PrimitiveType.Capsule,
            "Desert Guardian",
            new Vector3(10, 1, 14),
            Vector3.one,
            new Color(0.5f, 0.1f, 0.08f));

        enemy.AddComponent<Enemy>();
    }

    void Pyramid(string n, Vector3 p, float h)
    {
        GameObject pyramid = Prim(PrimitiveType.Cube,
            n + " Placeholder",
            p + Vector3.up * h * 0.25f,
            new Vector3(h, h * 0.5f, h),
            new Color(0.78f, 0.67f, 0.48f));

        pyramid.transform.rotation = Quaternion.Euler(0, 45, 0);
    }
}
