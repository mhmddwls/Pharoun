
using System.Collections;
using UnityEngine;

public class QuestWorldSetup : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Initialize()
    {
        if (FindObjectOfType<QuestWorldSetup>() == null)
        {
            new GameObject("QuestWorldSetup")
                .AddComponent<QuestWorldSetup>();
        }
    }

    IEnumerator Start()
    {
        // Wait until the world is created.
        while (FindObjectOfType<QuestManager>() == null)
            yield return null;

        while (GameObject.Find("Ancient Temple") == null)
            yield return null;

        SetupTemple();
        SetupReward();

        Debug.Log("Quest world setup completed!");
    }

    void SetupTemple()
    {
        GameObject temple = GameObject.Find("Ancient Temple");

        BoxCollider trigger = temple.GetComponent<BoxCollider>();

        if (trigger == null)
            trigger = temple.AddComponent<BoxCollider>();

        trigger.isTrigger = true;
        trigger.size = new Vector3(1.5f, 2f, 1.5f);

        QuestTrigger quest = temple.GetComponent<QuestTrigger>();

        if (quest == null)
            quest = temple.AddComponent<QuestTrigger>();

        quest.questId = "visit_temple";
    }

    void SetupReward()
    {
        if (GameObject.Find("Temple Bonus Reward") != null)
            return;

        GameObject reward = GameObject.CreatePrimitive(
            PrimitiveType.Sphere
        );

        reward.name = "Temple Bonus Reward";
        reward.transform.position = new Vector3(30, 1, 5);
        reward.transform.localScale = Vector3.one * 1.2f;

        Renderer renderer = reward.GetComponent<Renderer>();
        renderer.material.color = new Color(1f, 0.75f, 0.1f);

        reward.GetComponent<Collider>().isTrigger = true;

        Rigidbody body = reward.AddComponent<Rigidbody>();
        body.isKinematic = true;

        reward.AddComponent<QuestReward>();
    }
}
