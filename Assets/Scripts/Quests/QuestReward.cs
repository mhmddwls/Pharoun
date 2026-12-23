using UnityEngine;

public class QuestReward : MonoBehaviour
{
    public int rewardAmount = 50;
    private bool collected;

    void OnTriggerEnter(Collider other)
    {
        if (collected) return;

        if (other.GetComponentInParent<PlayerController>() == null)
            return;

        if (QuestManager.Instance == null) return;

        collected = true;

        QuestManager.Instance.AddBonusReward(rewardAmount);

        Debug.Log("You collected a bonus reward!");

        Destroy(gameObject);
    }
}
