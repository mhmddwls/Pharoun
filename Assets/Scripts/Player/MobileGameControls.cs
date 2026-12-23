
using UnityEngine;

public class MobileGameControls : MonoBehaviour
{
    public static Vector2 MoveInput;
    public static bool SprintHeld;
    public static bool JumpPressed;

    private int joystickFinger = -1;
    private Vector2 joystickOrigin;
    private bool mouseJoystick;

    private const float JoystickRadius = 85f;

    void Update()
    {
        MoveInput = Vector2.zero;
        SprintHeld = false;

        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);

            if (touch.position.x < Screen.width * 0.48f)
            {
                if (touch.phase == TouchPhase.Began &&
                    joystickFinger == -1 &&
                    touch.position.y < Screen.height * 0.75f)
                {
                    joystickFinger = touch.fingerId;
                    joystickOrigin = touch.position;
                }

                if (touch.fingerId == joystickFinger)
                {
                    if (touch.phase == TouchPhase.Ended ||
                        touch.phase == TouchPhase.Canceled)
                    {
                        joystickFinger = -1;
                        MoveInput = Vector2.zero;
                    }
                    else
                    {
                        Vector2 difference =
                            touch.position - joystickOrigin;

                        MoveInput = Vector2.ClampMagnitude(
                            difference / JoystickRadius, 1f);
                    }
                }
            }

            // زر الجري أسفل يمين الشاشة
            if (touch.position.x > Screen.width - 190 &&
                touch.position.y < 160)
            {
                SprintHeld = true;
            }

            // زر القفز فوق زر الجري
            if (touch.phase == TouchPhase.Began &&
                touch.position.x > Screen.width - 190 &&
                touch.position.y >= 170 &&
                touch.position.y < 290)
            {
                JumpPressed = true;
            }
        }

        // تحكم بالماوس عند تجربة اللعبة على الكمبيوتر
        if (Input.GetMouseButtonDown(0) &&
            Input.mousePosition.x < Screen.width * 0.48f)
        {
            mouseJoystick = true;
            joystickOrigin = Input.mousePosition;
        }

        if (Input.GetMouseButton(0) && mouseJoystick)
        {
            Vector2 difference =
                (Vector2)Input.mousePosition - joystickOrigin;

            MoveInput = Vector2.ClampMagnitude(
                difference / JoystickRadius, 1f);
        }

        if (Input.GetMouseButtonUp(0))
        {
            mouseJoystick = false;
            MoveInput = Vector2.zero;
        }

        if (Input.GetKey(KeyCode.LeftShift))
            SprintHeld = true;

        if (Input.GetKeyDown(KeyCode.Space))
            JumpPressed = true;
    }

    void OnGUI()
    {
        float width = Screen.width;
        float height = Screen.height;

        // عصا الحركة
        float centerX = 115;
        float centerY = height - 125;

        GUI.color = new Color(1, 1, 1, 0.25f);
        GUI.Box(new Rect(centerX - 65, centerY - 65, 130, 130), "");

        GUI.color = Color.white;

        float knobX = centerX + MoveInput.x * 40;
        float knobY = centerY - MoveInput.y * 40;

        GUI.Box(new Rect(knobX - 22, knobY - 22, 44, 44), "MOVE");

        // زر الجري
        GUI.color = new Color(0, 0, 0, 0.65f);
        GUI.Box(new Rect(width - 175, height - 145, 145, 55), "");

        GUI.color = Color.white;
        GUI.Label(new Rect(width - 155, height - 130, 120, 35),
            "SPRINT");

        // زر القفز
        GUI.color = new Color(0, 0, 0, 0.65f);
        GUI.Box(new Rect(width - 175, height - 220, 145, 55), "");

        GUI.color = Color.white;
        GUI.Label(new Rect(width - 155, height - 205, 120, 35),
            "JUMP");
    }
}
