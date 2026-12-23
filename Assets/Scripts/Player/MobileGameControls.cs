
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class MobileGameControls : MonoBehaviour
{
    public static Vector2 MoveInput;
    public static bool SprintHeld;
    public static bool JumpPressed;

    private RectTransform knob;
    private RectTransform joystick;
    private const float Radius = 65f;

    void Start()
    {
        MoveInput = Vector2.zero;
        SprintHeld = false;
        JumpPressed = false;

        CreateControls();
    }

    void CreateControls()
    {
        GameObject canvasObject = new GameObject("Mobile Canvas");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler =
            canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);

        canvasObject.AddComponent<GraphicRaycaster>();

        if (FindObjectOfType<EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }

        joystick = CreatePanel(
            canvas.transform, "Joystick",
            new Vector2(0, 0), new Vector2(0, 0),
            new Vector2(160, 160), new Vector2(240, 240),
            new Color(1, 1, 1, 0.25f)
        );

        GameObject handle = CreateImage(
            joystick, "Joystick Handle",
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0, 0),
            new Vector2(100, 100),
            new Color(1, 1, 1, 0.65f)
        );

        knob = handle.GetComponent<RectTransform>();

        MobileJoystick pad = joystick.gameObject
            .AddComponent<MobileJoystick>();
        pad.Setup(knob, Radius);

        RectTransform sprint = CreatePanel(
            canvas.transform, "Sprint Button",
            new Vector2(1, 0), new Vector2(1, 0),
            new Vector2(-190, 130), new Vector2(130, 110),
            new Color(0.1f, 0.6f, 0.2f, 0.7f)
        );

        AddLabel(sprint, "SPRINT");
        sprint.gameObject.AddComponent<SprintButton>();

        RectTransform jump = CreatePanel(
            canvas.transform, "Jump Button",
            new Vector2(1, 0), new Vector2(1, 0),
            new Vector2(-110, 280), new Vector2(120, 120),
            new Color(0.2f, 0.4f, 0.9f, 0.75f)
        );

        AddLabel(jump, "JUMP");
        jump.gameObject.AddComponent<JumpButton>();
    }

    RectTransform CreatePanel(
        Transform parent, string name,
        Vector2 anchorMin, Vector2 anchorMax,
        Vector2 position, Vector2 size, Color color)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);

        RectTransform rect = obj.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Image image = obj.AddComponent<Image>();
        image.color = color;

        return rect;
    }

    GameObject CreateImage(
        Transform parent, string name,
        Vector2 anchorMin, Vector2 anchorMax,
        Vector2 position, Vector2 size, Color color)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);

        RectTransform rect = obj.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Image image = obj.AddComponent<Image>();
        image.color = color;

        return obj;
    }

    void AddLabel(RectTransform parent, string value)
    {
        GameObject obj = new GameObject("Label");
        obj.transform.SetParent(parent, false);

        RectTransform rect = obj.AddComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Text label = obj.AddComponent<Text>();
        label.text = value;
        label.alignment = TextAnchor.MiddleCenter;
        label.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        label.fontSize = 25;
        label.color = Color.white;
    }
}

public class MobileJoystick : MonoBehaviour,
    IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    private RectTransform knob;
    private float radius;

    public void Setup(RectTransform handle, float size)
    {
        knob = handle;
        radius = size;
    }

    public void OnPointerDown(PointerEventData e)
    {
        OnDrag(e);
    }

    public void OnDrag(PointerEventData e)
    {
        Vector2 local;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            (RectTransform)transform,
            e.position, e.pressEventCamera, out local
        );

        Vector2 value = Vector2.ClampMagnitude(local / radius, 1f);
        MobileGameControls.MoveInput = value;
        knob.anchoredPosition = value * radius;
    }

    public void OnPointerUp(PointerEventData e)
    {
        MobileGameControls.MoveInput = Vector2.zero;
        knob.anchoredPosition = Vector2.zero;
    }
}

public class SprintButton : MonoBehaviour,
    IPointerDownHandler, IPointerUpHandler
{
    public void OnPointerDown(PointerEventData e)
    {
        MobileGameControls.SprintHeld = true;
    }

    public void OnPointerUp(PointerEventData e)
    {
        MobileGameControls.SprintHeld = false;
    }
}

public class JumpButton : MonoBehaviour, IPointerDownHandler
{
    public void OnPointerDown(PointerEventData e)
    {
        MobileGameControls.JumpPressed = true;
    }
}
