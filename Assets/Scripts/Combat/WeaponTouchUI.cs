
using UnityEngine;
using UnityEngine.UI;

public class WeaponTouchUI : MonoBehaviour
{
    WeaponInventory inventory;
    Text info;

    void Start()
    {
        inventory = FindObjectOfType<WeaponInventory>();

        GameObject canvasObject = GameObject.Find("Mobile Canvas");

        Canvas canvas;

        if (canvasObject == null)
        {
            canvasObject = new GameObject("Mobile Canvas");
            canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler =
                canvasObject.AddComponent<CanvasScaler>();

            scaler.uiScaleMode =
                CanvasScaler.ScaleMode.ScaleWithScreenSize;

            scaler.referenceResolution = new Vector2(1080, 1920);
            canvasObject.AddComponent<GraphicRaycaster>();
        }
        else
        {
            canvas = canvasObject.GetComponent<Canvas>();
        }

        CreateButton(canvas.transform, "FIRE", new Vector2(-110, 430),
            () => inventory?.Fire());

        CreateButton(canvas.transform, "RELOAD", new Vector2(-110, 580),
            () => inventory?.Reload());

        CreateButton(canvas.transform, "NEXT", new Vector2(-110, 730),
            () => inventory?.NextWeapon());

        GameObject textObject = new GameObject("Weapon Info");
        textObject.transform.SetParent(canvas.transform, false);

        RectTransform rect = textObject.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(1, 0);
        rect.anchorMax = new Vector2(1, 0);
        rect.pivot = new Vector2(1, 0);
        rect.anchoredPosition = new Vector2(-25, 300);
        rect.sizeDelta = new Vector2(250, 50);

        info = textObject.AddComponent<Text>();
        info.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        info.fontSize = 23;
        info.color = Color.white;
        info.alignment = TextAnchor.MiddleCenter;
    }

    void Update()
    {
        if (inventory != null && info != null)
            info.text = inventory.GetWeaponInfo();
    }

    void CreateButton(
        Transform parent,
        string title,
        Vector2 position,
        UnityEngine.Events.UnityAction action)
    {
        GameObject obj = new GameObject(title);
        obj.transform.SetParent(parent, false);

        RectTransform rect = obj.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(1, 0);
        rect.anchorMax = new Vector2(1, 0);
        rect.pivot = new Vector2(1, 0);
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(115, 100);

        Image image = obj.AddComponent<Image>();
        image.color = new Color(0.15f, 0.15f, 0.15f, 0.8f);

        Button button = obj.AddComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(action);

        GameObject labelObject = new GameObject("Label");
        labelObject.transform.SetParent(obj.transform, false);

        RectTransform labelRect =
            labelObject.AddComponent<RectTransform>();

        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;

        Text label = labelObject.AddComponent<Text>();
        label.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        label.text = title;
        label.color = Color.white;
        label.alignment = TextAnchor.MiddleCenter;
        label.fontSize = 22;
    }
}
