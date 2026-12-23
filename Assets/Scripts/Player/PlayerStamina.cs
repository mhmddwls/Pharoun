
using UnityEngine;

public class PlayerStamina : MonoBehaviour
{
    public float maxStamina = 100f;
    public float currentStamina = 100f;
    public float sprintDrain = 20f;
    public float recoverySpeed = 15f;

    public bool CanSprint => currentStamina > 5f;

    void Update()
    {
        bool moving = MobileGameControls.MoveInput.sqrMagnitude > 0.01f;
        bool sprinting = MobileGameControls.SprintHeld && moving && CanSprint;

        if (sprinting)
            currentStamina -= sprintDrain * Time.deltaTime;
        else
            currentStamina += recoverySpeed * Time.deltaTime;

        currentStamina = Mathf.Clamp(currentStamina, 0, maxStamina);
    }
}
