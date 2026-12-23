using System.Collections;
using UnityEngine;

public class StoryWorldSetup : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Initialize()
    {
        if (FindObjectOfType<StoryWorldSetup>() == null)
        {
            new GameObject("StoryWorldSetup")
                .AddComponent<StoryWorldSetup>();
        }
    }

    IEnumerator Start()
    {
        while (StoryManager.Instance == null)
            yield return null;

        while (GameObject.Find("Player") == null)
            yield return null;

        CreateCheckpoint(
            "Story Nile Checkpoint",
            "reach_nile",
            new Vector3(0, 1, 35)
        );

        CreateCheckpoint(
            "Story Temple Checkpoint",
            "reach_temple",
            new Vector3(25, 1, 5)
        );

        CreateCheckpoint(
            "Story Great Pyramid Checkpoint",
            "reach_pyramid",
            new Vector3(-25, 1, 15)
        );

        CreateCheckpoint(
            "Story Second Pyramid Checkpoint",
            "reach_second_pyramid",
            new Vector3(-48, 1, 32)
        );

        Debug.Log("Main story checkpoints created!");
    }

    void CreateCheckpoint(
        string objectName,
        string missionId,
        Vector3 position)
    {
        if (GameObject.Find(objectName) != null)
            return;

        GameObject zone = new GameObject(objectName);

        zone.transform.position = position;

        BoxCollider trigger =
            zone.AddComponent<BoxCollider>();

        trigger.isTrigger = true;
        trigger.size = new Vector3(8, 5, 8);

        Rigidbody body =
            zone.AddComponent<Rigidbody>();

        body.isKinematic = true;
        body.useGravity = false;

        StoryTrigger storyTrigger =
            zone.AddComponent<StoryTrigger>();

        storyTrigger.missionId = missionId;
    }
}
