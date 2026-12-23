
using System.Collections;
using UnityEngine;

public class ExplorationWorldSetup : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Initialize()
    {
        if (FindObjectOfType<ExplorationWorldSetup>() == null)
        {
            new GameObject("ExplorationWorldSetup")
                .AddComponent<ExplorationWorldSetup>();
        }
    }

    IEnumerator Start()
    {
        GameObject player = null;

        while (player == null)
        {
            player = GameObject.Find("Player");
            yield return null;
        }

        if (player.GetComponent<PlayerInteractor>() == null)
            player.AddComponent<PlayerInteractor>();

        if (FindObjectOfType<InteractionTouchUI>() == null)
        {
            new GameObject("InteractionTouchUI")
                .AddComponent<InteractionTouchUI>();
        }

        while (GameObject.Find("Ancient Temple") == null)
            yield return null;

        CreateChest();
        CreateResources();
        CreateNPC();

        Debug.Log("Exploration system ready!");
    }

    void CreateChest()
    {
        if (GameObject.Find("Ancient Treasure Chest") != null)
            return;

        GameObject chest = GameObject.CreatePrimitive(PrimitiveType.Cube);
        chest.name = "Ancient Treasure Chest";
        chest.transform.position = new Vector3(18, 0.7f, 12);
        chest.transform.localScale = new Vector3(1.5f, 1f, 1f);

        chest.GetComponent<Renderer>().material.color =
            new Color(0.45f, 0.2f, 0.05f);

        chest.AddComponent<TreasureChest>();
    }

    void CreateResources()
    {
        for (int i = 0; i < 4; i++)
        {
            string objectName = "Ancient Resource " + i;

            if (GameObject.Find(objectName) != null)
                continue;

            GameObject resource =
                GameObject.CreatePrimitive(PrimitiveType.Sphere);

            resource.name = objectName;
            resource.transform.position =
                new Vector3(-8 + i * 5, 0.7f, 8);

            resource.transform.localScale = Vector3.one * 0.8f;

            resource.GetComponent<Renderer>().material.color =
                new Color(0.1f, 0.8f, 0.3f);

            ResourceNode node = resource.AddComponent<ResourceNode>();
            node.resourceName = "Ancient Resource " + (i + 1);
        }
    }

    void CreateNPC()
    {
        if (GameObject.Find("Ancient Guide NPC") != null)
            return;

        GameObject npc =
            GameObject.CreatePrimitive(PrimitiveType.Capsule);

        npc.name = "Ancient Guide NPC";
        npc.transform.position = new Vector3(22, 1, 15);

        npc.GetComponent<Renderer>().material.color =
            new Color(0.1f, 0.3f, 0.8f);

        AncientNPC guide = npc.AddComponent<AncientNPC>();

        guide.characterName = "Temple Guide";

        guide.dialogue = new string[]
        {
            "Welcome to the ancient temple!",
            "The ancient Egyptians built great monuments.",
            "Find the treasures hidden in this land.",
            "Your journey has only just begun!"
        };
    }
}
