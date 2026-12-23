using System.Collections.Generic;
using UnityEngine;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance;

    [Header("Quest Progress")]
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
    }

    void CreateDefaultQuests()
    {
        if (quests.Count > 0) return;

        quests.Add(new QuestData(
            "find_artifacts",
            "The Lost Treasures",
            "Discover three ancient Egyptian artifacts.",
            3,
            100
        ));

        quests.Add(new QuestData(
            "visit_temple",
            "The Ancient Temple",
            "Reach the ancient temple.",
            1,
            150
        ));
    }

    public void StartQuest(string questId)
    {
        QuestData quest = GetQuest(questId);

        if (quest == null || quest.completed) return;

        quest.started = true;
        Debug.Log("Quest started: " + quest.title);
    }

    public void ArtifactFound()
    {
        found++;

        AddProgress("find_artifacts", 1);

        Debug.Log("Artifacts found: " + found);
    }

    public void AddProgress(string questId, int amount)
    {
        QuestData quest = GetQuest(questId);

        if (quest == null || quest.completed) return;

        quest.started = true;
        quest.progress += amount;

        quest.progress = Mathf.Clamp(
            quest.progress, 0, quest.requiredAmount
        );

        Debug.Log(
            quest.title + ": " +
            quest.progress + "/" + quest.requiredAmount
        );

        if (quest.progress >= quest.requiredAmount)
            CompleteQuest(quest);
    }

    void CompleteQuest(QuestData quest)
    {
        if (quest.completed) return;

        quest.completed = true;
        rewardPoints += quest.reward;

        Debug.Log("QUEST COMPLETE: " + quest.title);
        Debug.Log("Reward received: " + quest.reward);
    }

    public void AddBonusReward(int amount)
    {
        rewardPoints += Mathf.Max(0, amount);
        Debug.Log("Bonus reward: " + amount);
    }

    public QuestData GetQuest(string questId)
    {
        return quests.Find(q => q.id == questId);
    }
}
