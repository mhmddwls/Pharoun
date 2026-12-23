
using UnityEngine;
using UnityEngine.UI;

public class WorldMapSystem : MonoBehaviour
{
    private Transform player;
    private Camera mapCamera;
    private RenderTexture mapTexture;
    private Text directionText;
    private Text locationText;

    private const int MapSize = 512;

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Initialize()
    {
        if (FindObjectOfType<WorldMapSystem>() == null)
        {
            new GameObject("WorldMapSystem")
                .AddComponent<WorldMapSystem>();
        }
    }

    void Start()
    {
        CreateMapCamera();
        CreateMapUI();
    }

    void Update()
    {
        if (player == null)
        {
            GameObject target = GameObject.Find("Player");

            if (target != null)
                player = target.transform;
        }

        if (player == null) return;

        mapCamera.transform.position =
            player.position + Vector3.up * 45f;

        mapCamera.transform.rotation =
            Quaternion.Euler(90f, 0f, 0f);

        directionText.text =
            "DIRECTION: " +
            Mathf.RoundToInt(player.eulerAngles.y) + "°";

        if (player.position.z > 25f)
            locationText.text = "THE NILE";
        else if (player.position.x > 15f)
            locationText.text = "ANCIENT TEMPLE";
        else if (player.position.x < -15f)
            locationText.text = "PYRAMIDS";
        else
            locationText.text = "DESERT";
    }

    void CreateMapCamera()
    {
        GameObject cameraObject =
            new GameObject("MiniMapCamera");

        mapCamera = cameraObject.AddComponent<Camera>();

        mapCamera.orthographic = true;
        mapCamera.orthographicSize = 30f;
        mapCamera.clearFlags = CameraClearFlags.SolidColor;
        mapCamera.backgroundColor =
            new Color(0.35f, 0.3f, 0.2f);

        mapCamera.cullingMask = -1;

        mapTexture = new RenderTexture(
            MapSize, MapSize, 16
        );

        mapCamera.targetTexture = mapTexture;
    }

    void CreateMapUI()
    {
        GameObject canvasObject =
            new GameObject("MiniMapCanvas");

        Canvas canvas =
            canvasObject.AddComponent<Canvas>();

        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        canvasObject.AddComponent<CanvasScaler>();
        canvasObject.AddComponent<GraphicRaycaster>();

        GameObject panel = new GameObject("MapPanel");
        panel.transform.SetParent(canvas.transform, false);

        RectTransform panelRect =
            panel.AddComponent<RectTransform>();

        panelRect.anchorMin = new Vector2(1f, 1f);
        panelRect.anchorMax = new Vector2(1f, 1f);
        panelRect.pivot = new Vector2(1f, 1f);
        panelRect.anchoredPosition = new Vector2(-20f, -20f);
        panelRect.sizeDelta = new Vector2(180f, 180f);

        Image panelImage = panel.AddComponent<Image>();
        panelImage.color = new Color(0.08f, 0.08f, 0.08f, 0.85f);

        GameObject map = new GameObject("MapImage");
        map.transform.SetParent(panel.transform, false);

        RectTransform mapRect =
            map.AddComponent<RectTransform>();

        mapRect.anchorMin = new Vector2(0.05f, 0.2f);
        mapRect.anchorMax = new Vector2(0.95f, 0.95f);
        mapRect.offsetMin = Vector2.zero;
        mapRect.offsetMax = Vector2.zero;

        RawImage mapImage = map.AddComponent<RawImage>();
        mapImage.texture = mapTexture;

        directionText = CreateText(
            "DirectionText",
            panel.transform,
            new Vector2(0.5f, 0.12f),
            "DIRECTION: 0°"
        );

        locationText = CreateText(
            "LocationText",
            panel.transform,
            new Vector2(0.5f, 0.02f),
            "DESERT"
        );
    }

    Text CreateText(
        string objectName,
        Transform parent,
        Vector2 anchor,
        string content)
    {
        GameObject obj = new GameObject(objectName);
        obj.transform.SetParent(parent, false);

        RectTransform rect =
            obj.AddComponent<RectTransform>();

        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = new Vector2(170f, 22f);

        Text text = obj.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = 12;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.text = content;

        return text;
    }

    void OnDestroy()
    {
        if (mapCamera != null)
            Destroy(mapCamera.gameObject);

        if (mapTexture != null)
        {
            mapCamera.targetTexture = null;
            mapTexture.Release();
            Destroy(mapTexture);
        }
    }
}
