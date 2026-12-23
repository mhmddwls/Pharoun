using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StoryManager : MonoBehaviour
{
    public static StoryManager Instance;

    public List<StoryMission> missions =
        new List<StoryMission>();

    public int currentMission;
    public bool storyCompleted;

    private Text titleText;
    private Text descriptionText;
    private Text progressText;

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Initialize()
    {
        if (FindObjectOfType<StoryManager>() == null)
        {
            new GameObject("StoryManager")
                .AddComponent<StoryManager>();
        }
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        CreateMissions();
        LoadProgress();
    }

    void Start()
    {
        CreateStoryUI();
        RefreshUI();
    }

    void CreateMissions()
    {
        missions.Clear();

        missions.Add(new StoryMission(
            "reach_nile",
            "The Secret of the Nile",
            "Travel to the great Nile River.",
            50
        ));

        missions.Add(new StoryMission(
            "reach_temple",
            "The Forgotten Temple",
            "Discover the ancient temple.",
            75
        ));

        missions.Add(new StoryMission(
            "reach_pyramid",
            "The King's Secret",
            "Explore the Great Pyramid.",
            100
        ));

        missions.Add(new StoryMission(
            "reach_second_pyramid",
            "The Lost Kingdom",
            "Discover the second pyramid.",
            150
        ));
    }

    public void CompleteMission(string missionId)
    {
        if (storyCompleted) return;

        if (currentMission < 0 ||
            currentMission >= missions.Count)
            return;

        StoryMission mission = missions[currentMission];

        if (mission.id != missionId || mission.completed)
            return;

        mission.completed = true;

        GameObject player = GameObject.Find("Player");

        if (player != null)
        {
            PlayerStats stats =
                player.GetComponent<PlayerStats>();

            if (stats != null)
                stats.AddExperience(mission.rewardXP);
        }

        currentMission++;

        if (currentMission >= missions.Count)
        {
            storyCompleted = true;
            Debug.Log("MAIN STORY COMPLETED!");
        }
        else
        {
            Debug.Log(
                "NEW MISSION: " +
                missions[currentMission].title
            );
        }

        SaveProgress();
        RefreshUI();
    }

    public string GetCurrentMission()
    {
        if (storyCompleted)
            return "STORY COMPLETED";

        if (currentMission >= missions.Count)
            return "NO MISSION";

        return missions[currentMission].title;
    }

    void SaveProgress()
    {
        PlayerPrefs.SetInt(
            "story_current",
            currentMission
        );

        PlayerPrefs.SetInt(
            "story_completed",
            storyCompleted ? 1 : 0
        );

        PlayerPrefs.Save();
    }

    void LoadProgress()
    {
        currentMission = PlayerPrefs.GetInt(
            "story_current", 0
        );

        storyCompleted = PlayerPrefs.GetInt(
            "story_completed", 0
        ) == 1;

        currentMission = Mathf.Clamp(
            currentMission, 0, missions.Count
        );

        for (int i = 0; i < missions.Count; i++)
            missions[i].completed = i < currentMission;

        if (currentMission >= missions.Count)
            storyCompleted = true;
    }

    void CreateStoryUI()
    {
        GameObject canvasObject =
            new GameObject("StoryCanvas");

        Canvas canvas =
            canvasObject.AddComponent<Canvas>();

        canvas.renderMode =
            RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler =
            canvasObject.AddComponent<CanvasScaler>();

        scaler.uiScaleMode =
            CanvasScaler.ScaleMode.ScaleWithScreenSize;

        scaler.referenceResolution =
            new Vector2(1920, 1080);

        canvasObject.AddComponent<GraphicRaycaster>();

        GameObject panel = new GameObject("StoryPanel");
        panel.transform.SetParent(canvas.transform, false);

        RectTransform panelRect =
            panel.AddComponent<RectTransform>();

        panelRect.anchorMin = new Vector2(0, 1);
        panelRect.anchorMax = new Vector2(0, 1);
        panelRect.pivot = new Vector2(0, 1);
        panelRect.anchoredPosition =
            new Vector2(20, -210);

        panelRect.sizeDelta =
            new Vector2(420, 125);

        Image background = panel.AddComponent<Image>();
        background.color =
            new Color(0.05f, 0.04f, 0.02f, 0.85f);

        titleText = MakeText(
            "StoryTitle",
            panel.transform,
            new Vector2(0.5f, 0.78f),
            "MAIN STORY"
        );

        descriptionText = MakeText(
            "StoryDescription",
            panel.transform,
            new Vector2(0.5f, 0.45f),
            "Loading..."
        );

        progressText = MakeText(
            "StoryProgress",
            panel.transform,
            new Vector2(0.5f, 0.15f),
            "MISSION 1"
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
        rect.sizeDelta = new Vector2(400, 30);

        Text text = obj.AddComponent<Text>();
        text.font =
            Resources.GetBuiltinResource<Font>("Arial.ttf");

        text.fontSize = 19;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.text = content;

        return text;
    }

    void RefreshUI()
    {
        if (titleText == null) return;

        if (storyCompleted)
        {
            titleText.text = "MAIN STORY COMPLETED";
            descriptionText.text =
                "You discovered the secrets of ancient Egypt!";
            progressText.text = "ALL MISSIONS COMPLETE";
            return;
        }

        StoryMission mission = missions[currentMission];

        titleText.text = mission.title;
        descriptionText.text = mission.description;

        progressText.text =
            "MISSION " + (currentMission + 1) +
            " / " + missions.Count +
            "  |  REWARD: " + mission.rewardXP + " XP";
    }
}
