
using UnityEngine;

public class Artifact : MonoBehaviour
{
    [Header("Artifact Information")]
    public string artifactName = "Ancient Ankh";
    public int rewardPoints = 25;

    private bool taken;

    void Update()
    {
        transform.Rotate(0f, 45f * Time.deltaTime, 0f);
    }

    void OnTriggerEnter(Collider other)
    {
        if (taken) return;

        PlayerController player =
            other.GetComponentInParent<PlayerController>();

        if (player == null) return;

        taken = true;

        // Update the main collection system.
        if (GameManager.Instance != null)
            GameManager.Instance.Collect();

        // Update the quest system.
        if (QuestManager.Instance != null)
            QuestManager.Instance.ArtifactFound();

        // Give reward points.
        if (QuestManager.Instance != null)
            QuestManager.Instance.AddBonusReward(rewardPoints);

        Debug.Log("Artifact collected: " + artifactName);

        Destroy(gameObject);
    }
}
