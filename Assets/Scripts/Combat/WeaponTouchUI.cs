
using UnityEngine;
using UnityEngine.UI;

public class WeaponTouchUI : MonoBehaviour
{
    private WeaponInventory inventory;
    private Text weaponInfo;

    void Start()
    {
        CreateInterface();
    }

    void Update()
    {
        if (inventory == null)
            inventory = FindObjectOfType<WeaponInventory>();

        if (weaponInfo != null && inventory != null)
            weaponInfo.text = inventory.GetWeaponInfo();
    }

    void CreateInterface()
    {
        GameObject canvasObject = new GameObject("WeaponCanvas");

        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler =
            canvasObject.AddComponent<CanvasScaler>();

        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        canvasObject.AddComponent<GraphicRaycaster>();

        weaponInfo = CreateText(
            canvasObject.transform,
            "WEAPON INFO",
            new Vector2(0, 1),
            new Vector2(0, 1),
            new Vector2(20, -150),
            new Vector2(280, 110),
            22
        );

        CreateButton(canvasObject.transform, "FIRE",
            new Vector2(1, 0), new Vector2(-110, 150),
            () => FindInventory()?.Fire());

        CreateButton(canvasObject.transform, "RELOAD",
            new Vector2(1, 0), new Vector2(-110, 270),
            () => FindInventory()?.Reload());

        CreateButton(canvasObject.transform, "NEXT",
            new Vector2(1, 0), new Vector2(-110, 390),
            () => FindInventory()?.NextWeapon());
    }

    WeaponInventory FindInventory()
    {
        if (inventory == null)
            inventory = FindObjectOfType<WeaponInventory>();

        return inventory;
    }

    Text CreateText(
        Transform parent,
        string content,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Vector2 position,
        Vector2 size,
        int fontSize)
    {
        GameObject obj = new GameObject("WeaponText");
        obj.transform.SetParent(parent, false);

        RectTransform rect = obj.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = new Vector2(0, 1);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Text text = obj.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.text = content;
        text.fontSize = fontSize;
        text.color = Color.white;
        text.alignment = TextAnchor.UpperLeft;

        return text;
    }

    void CreateButton(
        Transform parent,
        string title,
        Vector2 anchor,
        Vector2 position,
        UnityEngine.Events.UnityAction action)
    {
        GameObject obj = new GameObject(title);
        obj.transform.SetParent(parent, false);

        RectTransform rect = obj.AddComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(150, 85);

        Image image = obj.AddComponent<Image>();
        image.color = new Color(0.15f, 0.12f, 0.08f, 0.9f);

        Button button = obj.AddComponent<Button>();
        button.onClick.AddListener(action);

        GameObject label = new GameObject("Label");
        label.transform.SetParent(obj.transform, false);

        RectTransform labelRect =
            label.AddComponent<RectTransform>();

        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;

        Text text = label.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.text = title;
        text.color = Color.white;
        text.fontSize = 23;
        text.alignment = TextAnchor.MiddleCenter;
    }
}
