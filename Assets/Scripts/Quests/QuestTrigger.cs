using UnityEngine;

public class QuestTrigger : MonoBehaviour
{
    public string questId = "visit_temple";
    private bool activated;

    void OnTriggerEnter(Collider other)
    {
        if (activated) return;

        if (other.GetComponentInParent<PlayerController>() == null)
            return;

        if (QuestManager.Instance == null) return;

        activated = true;
        QuestManager.Instance.StartQuest(questId);

        Debug.Log("You discovered a new location!");
    }
}
