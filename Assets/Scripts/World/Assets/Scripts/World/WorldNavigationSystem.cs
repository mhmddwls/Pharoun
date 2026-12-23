
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class WorldNavigationSystem : MonoBehaviour
{
    private Transform player;
    private Text compassText;
    private Text targetText;
    private Text distanceText;

    private readonly List<Landmark> landmarks =
        new List<Landmark>();

    private class Landmark
    {
        public string name;
        public Transform target;

        public Landmark(string n, Transform t)
        {
            name = n;
            target = t;
        }
    }

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Initialize()
    {
        if (FindObjectOfType<WorldNavigationSystem>() == null)
        {
            new GameObject("WorldNavigationSystem")
                .AddComponent<WorldNavigationSystem>();
        }
    }

    void Start()
    {
        CreateUI();
        InvokeRepeating(nameof(FindWorldObjects), 1f, 3f);
    }

    void Update()
    {
        FindPlayer();

        if (player == null) return;

        UpdateCompass();
        UpdateNearestLandmark();
    }

    void FindPlayer()
    {
        if (player != null) return;

        GameObject obj = GameObject.Find("Player");

        if (obj != null)
            player = obj.transform;
    }

    void FindWorldObjects()
    {
        landmarks.Clear();

        AddLandmark("Ancient Temple", "المعبد القديم");
        AddLandmark("Great Pyramid Placeholder", "الهرم الأكبر");
        AddLandmark("Second Pyramid Placeholder", "الهرم الثاني");
        AddLandmark("Nile", "نهر النيل");
    }

    void AddLandmark(string objectName, string displayName)
    {
        GameObject obj = GameObject.Find(objectName);

        if (obj == null) return;

        landmarks.Add(
            new Landmark(displayName, obj.transform)
        );
    }

    void UpdateCompass()
    {
        float angle = player.eulerAngles.y;

        string direction;

        if (angle >= 315f || angle < 45f)
            direction = "N";
        else if (angle < 135f)
            direction = "E";
        else if (angle < 225f)
            direction = "S";
        else
            direction = "W";

        compassText.text =
            "COMPASS: " + direction +
            "  |  " + Mathf.RoundToInt(angle) + "°";
    }

    void UpdateNearestLandmark()
    {
        Landmark nearest = null;
        float nearestDistance = float.MaxValue;

        foreach (Landmark landmark in landmarks)
        {
            if (landmark.target == null) continue;

            float distance = Vector3.Distance(
                player.position,
                landmark.target.position
            );

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearest = landmark;
            }
        }

        if (nearest == null)
        {
            targetText.text = "NO LOCATION FOUND";
            distanceText.text = "";
            return;
        }

        Vector3 direction =
            nearest.target.position - player.position;

        direction.y = 0f;

        float relativeAngle = Vector3.SignedAngle(
            player.forward,
            direction,
            Vector3.up
        );

        targetText.text =
            "NEAREST: " + nearest.name;

        distanceText.text =
            "DISTANCE: " +
            Mathf.RoundToInt(nearestDistance) +
            " m  |  " +
            Mathf.RoundToInt(relativeAngle) + "°";
    }

    void CreateUI()
    {
        GameObject canvasObject =
            new GameObject("NavigationCanvas");

        Canvas canvas =
            canvasObject.AddComponent<Canvas>();

        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler =
            canvasObject.AddComponent<CanvasScaler>();

        scaler.uiScaleMode =
            CanvasScaler.ScaleMode.ScaleWithScreenSize;

        scaler.referenceResolution =
            new Vector2(1920, 1080);

        canvasObject.AddComponent<GraphicRaycaster>();

        GameObject panel = new GameObject("NavigationPanel");
        panel.transform.SetParent(canvas.transform, false);

        RectTransform panelRect =
            panel.AddComponent<RectTransform>();

        panelRect.anchorMin = new Vector2(0.5f, 1f);
        panelRect.anchorMax = new Vector2(0.5f, 1f);
        panelRect.pivot = new Vector2(0.5f, 1f);
        panelRect.anchoredPosition = new Vector2(0, -15);
        panelRect.sizeDelta = new Vector2(420, 100);

        Image background = panel.AddComponent<Image>();
        background.color = new Color(0, 0, 0, 0.65f);

        compassText = MakeText(
            "Compass",
            panel.transform,
            new Vector2(0.5f, 0.78f),
            "COMPASS: N"
        );

        targetText = MakeText(
            "NearestLocation",
            panel.transform,
            new Vector2(0.5f, 0.45f),
            "NEAREST: SEARCHING"
        );

        distanceText = MakeText(
            "Distance",
            panel.transform,
            new Vector2(0.5f, 0.15f),
            "DISTANCE: --"
        );
    }

    Text MakeText(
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
        rect.sizeDelta = new Vector2(400, 28);

        Text text = obj.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = 20;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.text = content;

        return text;
    }
}
