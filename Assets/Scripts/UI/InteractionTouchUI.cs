
using UnityEngine;
using UnityEngine.UI;

public class InteractionTouchUI : MonoBehaviour
{
    void Start()
    {
        GameObject canvasObject = new GameObject("InteractionCanvas");

        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler =
            canvasObject.AddComponent<CanvasScaler>();

        scaler.uiScaleMode =
            CanvasScaler.ScaleMode.ScaleWithScreenSize;

        scaler.referenceResolution = new Vector2(1920, 1080);

        canvasObject.AddComponent<GraphicRaycaster>();

        GameObject buttonObject = new GameObject("INTERACT");

        buttonObject.transform.SetParent(
            canvasObject.transform, false
        );

        RectTransform rect =
            buttonObject.AddComponent<RectTransform>();

        rect.anchorMin = new Vector2(1, 0);
        rect.anchorMax = new Vector2(1, 0);
        rect.pivot = new Vector2(1, 0);
        rect.anchoredPosition = new Vector2(-30, 30);
        rect.sizeDelta = new Vector2(180, 90);

        Image image = buttonObject.AddComponent<Image>();
        image.color = new Color(0.4f, 0.25f, 0.05f, 0.9f);

        Button button = buttonObject.AddComponent<Button>();

        button.onClick.AddListener(() =>
        {
            PlayerInteractor.InteractPressed = true;
        });

        GameObject label = new GameObject("Label");
        label.transform.SetParent(buttonObject.transform, false);

        RectTransform labelRect =
            label.AddComponent<RectTransform>();

        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;

        Text text = label.AddComponent<Text>();

        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.text = "INTERACT";
        text.fontSize = 24;
        text.color = Color.white;
        text.alignment = TextAnchor.MiddleCenter;
    }
}
