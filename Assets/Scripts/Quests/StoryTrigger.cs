
using UnityEngine;

public class StoryTrigger : MonoBehaviour
{
    public string missionId;
    private bool activated;

    void OnTriggerEnter(Collider other)
    {
        if (activated) return;

        if (other.GetComponentInParent<PlayerController>() == null)
            return;

        if (StoryManager.Instance == null)
            return;

        if (!StoryManager.Instance.IsCurrentMission(missionId))
            return;

        activated = true;

        StoryManager.Instance.CompleteMission(missionId);

        Debug.Log("STORY CHECKPOINT REACHED: " + missionId);
    }
}
