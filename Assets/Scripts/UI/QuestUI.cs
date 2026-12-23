
using UnityEngine;
using UnityEngine.UI;

public class QuestUI : MonoBehaviour
{
    private Text questText;
    private QuestManager manager;
    private float refreshTimer;

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.AfterSceneLoad)]
    static void CreateUI()
    {
        if (FindObjectOfType<QuestUI>() == null)
        {
            new GameObject("QuestUI").AddComponent<QuestUI>();
        }
    }

    void Start()
    {
        CreateInterface();
    }

    void Update()
    {
        if (manager == null)
            manager = QuestManager.Instance;

        refreshTimer += Time.deltaTime;

        if (refreshTimer >= 0.25f)
        {
            refreshTimer = 0;
            Refresh();
        }
    }

    void CreateInterface()
    {
        GameObject canvasObject = new GameObject("QuestCanvas");

        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        canvasObject.AddComponent<CanvasScaler>();
        canvasObject.AddComponent<GraphicRaycaster>();

        GameObject panel = new GameObject("QuestPanel");
        panel.transform.SetParent(canvasObject.transform, false);

        RectTransform panelRect =
            panel.AddComponent<RectTransform>();

        panelRect.anchorMin = new Vector2(0, 1);
        panelRect.anchorMax = new Vector2(0, 1);
        panelRect.pivot = new Vector2(0, 1);
        panelRect.anchoredPosition = new Vector2(15, -100);
        panelRect.sizeDelta = new Vector2(290, 145);

        Image background = panel.AddComponent<Image>();
        background.color = new Color(0.08f, 0.06f, 0.03f, 0.85f);

        GameObject textObject = new GameObject("QuestText");
        textObject.transform.SetParent(panel.transform, false);

        RectTransform textRect =
            textObject.AddComponent<RectTransform>();

        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(12, 10);
        textRect.offsetMax = new Vector2(-12, -10);

        questText = textObject.AddComponent<Text>();
        questText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        questText.fontSize = 17;
        questText.color = Color.white;
        questText.alignment = TextAnchor.UpperLeft;
        questText.horizontalOverflow = HorizontalWrapMode.Wrap;
        questText.verticalOverflow = VerticalWrapMode.Overflow;

        Refresh();
    }

    void Refresh()
    {
        if (questText == null) return;

        if (manager == null)
            manager = QuestManager.Instance;

        if (manager == null)
        {
            questText.text = "QUESTS\nLoading...";
            return;
        }

        string display = "ANCIENT MISSIONS\n\n";

        foreach (QuestData quest in manager.quests)
        {
            display += quest.title + "\n";

            if (quest.completed)
                display += "COMPLETED\n";
            else
                display += quest.progress + "/" +
                    quest.requiredAmount + "\n";
        }

        display += "\nREWARDS: " + manager.rewardPoints;

        questText.text = display;
    }
}
