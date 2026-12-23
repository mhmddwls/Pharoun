
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public float walkSpeed = 5f;
    public float sprintSpeed = 8f;
    public float jumpHeight = 1.5f;
    public float gravity = -20f;
    public float rotationSpeed = 12f;

    private CharacterController controller;
    private PlayerStamina stamina;
    private Vector3 velocity;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        stamina = GetComponent<PlayerStamina>();
    }

    void Update()
    {
        if (GetComponent<PlayerHealth>() != null &&
            GetComponent<PlayerHealth>().IsDead)
            return;

        Vector2 input = MobileGameControls.MoveInput;

        if (input.sqrMagnitude < 0.01f)
        {
            input = new Vector2(
                Input.GetAxisRaw("Horizontal"),
                Input.GetAxisRaw("Vertical")
            );
        }

        input = Vector2.ClampMagnitude(input, 1f);

        Vector3 move =
            transform.right * input.x +
            transform.forward * input.y;

        bool sprint = MobileGameControls.SprintHeld;

        if (stamina != null && !stamina.CanSprint)
            sprint = false;

        float speed = sprint ? sprintSpeed : walkSpeed;

        controller.Move(move * speed * Time.deltaTime);

        if (controller.isGrounded && velocity.y < 0)
            velocity.y = -2f;

        if (MobileGameControls.JumpPressed ||
            Input.GetKeyDown(KeyCode.Space))
        {
            if (controller.isGrounded)
            {
                velocity.y = Mathf.Sqrt(
                    jumpHeight * -2f * gravity
                );
            }

            MobileGameControls.JumpPressed = false;
        }

        velocity.y += gravity * Time.deltaTime;

        controller.Move(velocity * Time.deltaTime);
    }
}
