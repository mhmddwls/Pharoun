
using System.Collections.Generic;
using UnityEngine;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance;

    public int found;
    public int rewardPoints;

    public List<QuestData> quests = new List<QuestData>();

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        CreateDefaultQuests();
        LoadQuests();
    }

    void CreateDefaultQuests()
    {
        if (quests.Count > 0) return;

        quests.Add(new QuestData(
            "find_artifacts",
            "The Lost Treasures",
            "Discover three ancient Egyptian artifacts.",
            3, 100
        ));

        quests.Add(new QuestData(
            "visit_temple",
            "The Ancient Temple",
            "Reach the ancient temple.",
            1, 150
        ));
    }

    public void StartQuest(string questId)
    {
        QuestData quest = GetQuest(questId);

        if (quest == null || quest.completed) return;

        quest.started = true;
        SaveQuests();

        Debug.Log("Quest started: " + quest.title);
    }

    public void ArtifactFound()
    {
        found++;
        AddProgress("find_artifacts", 1);
    }

    public void AddProgress(string questId, int amount)
    {
        QuestData quest = GetQuest(questId);

        if (quest == null || quest.completed) return;

        quest.started = true;

        quest.progress = Mathf.Clamp(
            quest.progress + amount,
            0,
            quest.requiredAmount
        );

        if (quest.progress >= quest.requiredAmount)
            CompleteQuest(quest);
        else
            SaveQuests();
    }

    void CompleteQuest(QuestData quest)
    {
        if (quest.completed) return;

        quest.completed = true;
        rewardPoints += quest.reward;

        Debug.Log("QUEST COMPLETE: " + quest.title);
        Debug.Log("Reward received: " + quest.reward);

        SaveQuests();
    }

    public void AddBonusReward(int amount)
    {
        rewardPoints += Mathf.Max(0, amount);
        SaveQuests();
    }

    public QuestData GetQuest(string questId)
    {
        return quests.Find(q => q.id == questId);
    }

    public void SaveQuests()
    {
        PlayerPrefs.SetInt("quest_found", found);
        PlayerPrefs.SetInt("quest_rewards", rewardPoints);

        foreach (QuestData quest in quests)
        {
            string key = "quest_" + quest.id;

            PlayerPrefs.SetInt(key + "_progress", quest.progress);
            PlayerPrefs.SetInt(key + "_started", quest.started ? 1 : 0);
            PlayerPrefs.SetInt(key + "_completed", quest.completed ? 1 : 0);
        }

        PlayerPrefs.Save();
    }

    public void LoadQuests()
    {
        found = PlayerPrefs.GetInt("quest_found", 0);
        rewardPoints = PlayerPrefs.GetInt("quest_rewards", 0);

        foreach (QuestData quest in quests)
        {
            string key = "quest_" + quest.id;

            quest.progress = PlayerPrefs.GetInt(
                key + "_progress", 0
            );

            quest.started = PlayerPrefs.GetInt(
                key + "_started", 0
            ) == 1;

            quest.completed = PlayerPrefs.GetInt(
                key + "_completed", 0
            ) == 1;

            quest.progress = Mathf.Clamp(
                quest.progress, 0, quest.requiredAmount
            );
        }
    }

    public void ResetQuests()
    {
        found = 0;
        rewardPoints = 0;

        foreach (QuestData quest in quests)
        {
            quest.progress = 0;
            quest.started = false;
            quest.completed = false;
        }

        SaveQuests();
    }
}
