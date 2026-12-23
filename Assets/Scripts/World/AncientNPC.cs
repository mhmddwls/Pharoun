
using UnityEngine;

public class AncientNPC : MonoBehaviour,
    PlayerInteractor.IGameInteractable
{
    public string characterName = "Ancient Egyptian Guide";

    [TextArea(2, 5)]
    public string[] dialogue =
    {
        "Welcome, traveler!",
        "This temple holds many secrets.",
        "Search for the ancient artifacts."
    };

    private int dialogueIndex;

    public void Interact(GameObject player)
    {
        if (dialogue == null || dialogue.Length == 0)
            return;

        Debug.Log(
            characterName + ": " +
            dialogue[dialogueIndex]
        );

        dialogueIndex++;

        if (dialogueIndex >= dialogue.Length)
            dialogueIndex = 0;
    }
}
