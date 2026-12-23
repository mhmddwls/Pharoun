
using UnityEngine;

public class ResourceNode : MonoBehaviour,
    PlayerInteractor.IGameInteractable
{
    public string resourceName = "Ancient Gold";
    public int rewardXP = 15;

    private bool collected;

    public void Interact(GameObject player)
    {
        if (collected) return;

        collected = true;

        PlayerStats stats = player.GetComponent<PlayerStats>();

        if (stats != null)
            stats.AddExperience(rewardXP);

        Debug.Log(
            "RESOURCE COLLECTED: " + resourceName
        );

        Destroy(gameObject);
    }
}
