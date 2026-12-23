using System;
using UnityEngine;

[Serializable]
public class QuestData
{
    public string id;
    public string title;
    [TextArea] public string description;

    public int requiredAmount;
    public int progress;
    public int reward;

    public bool started;
    public bool completed;

    public QuestData(
        string questId,
        string questTitle,
        string questDescription,
        int amount,
        int rewardPoints
    )
    {
        id = questId;
        title = questTitle;
        description = questDescription;
        requiredAmount = amount;
        reward = rewardPoints;
        progress = 0;
        started = false;
        completed = false;
    }
}
