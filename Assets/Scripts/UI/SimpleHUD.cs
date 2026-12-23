
using UnityEngine;

public class SimpleHUD : MonoBehaviour
{
    private PlayerController player;

    void Start()
    {
        player = FindObjectOfType<PlayerController>();
    }

    void OnGUI()
    {
        int artifacts = GameManager.Instance != null
            ? GameManager.Instance.Artifacts
            : 0;

        GUI.Box(
            new Rect(10, 10, 220, 55),
            "PHARAOH: ANCIENT EGYPT\nArtifacts: " + artifacts
        );

        if (player == null)
            return;

        if (GUI.Button(
            new Rect(Screen.width - 115, Screen.height - 65, 105, 50),
            "ATTACK"))
        {
            WeaponController weapon =
                player.GetComponent<WeaponController>();

            if (weapon != null)
                weapon.Attack();
        }
    }
}
