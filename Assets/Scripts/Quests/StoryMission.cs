using System;

[Serializable]
public class StoryMission
{
    public string id;
    public string title;
    public string description;
    public int rewardXP;
    public bool completed;

    public StoryMission(
        string missionId,
        string missionTitle,
        string missionDescription,
        int reward)
    {
        id = missionId;
        title = missionTitle;
        description = missionDescription;
        rewardXP = reward;
        completed = false;
    }
}
