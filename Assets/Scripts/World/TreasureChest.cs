
using UnityEngine;

public class TreasureChest : MonoBehaviour,
    PlayerInteractor.IGameInteractable
{
    public int rewardXP = 50;
    public int rewardPoints = 100;

    private bool opened;

    public void Interact(GameObject player)
    {
        if (opened) return;

        opened = true;

        PlayerStats stats = player.GetComponent<PlayerStats>();

        if (stats != null)
            stats.AddExperience(rewardXP);

        if (QuestManager.Instance != null)
            QuestManager.Instance.AddBonusReward(rewardPoints);

        transform.localScale =
            new Vector3(1f, 0.5f, 1f);

        Debug.Log(
            "TREASURE OPENED! XP +" + rewardXP +
            " | Reward +" + rewardPoints
        );
    }
}
