
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerSetup : MonoBehaviour
{
    void Awake()
    {
        AddIfMissing<PlayerController>();
        AddIfMissing<PlayerHealth>();
        AddIfMissing<PlayerStamina>();
        AddIfMissing<PlayerStats>();
        AddIfMissing<WeaponInventory>();
    }

    void AddIfMissing<T>() where T : Component
    {
        if (GetComponent<T>() == null)
            gameObject.AddComponent<T>();
    }
}
