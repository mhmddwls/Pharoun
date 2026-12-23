
using UnityEngine;

public class CameraLook : MonoBehaviour
{
    public Transform player;
    public float sensitivity = 0.15f;
    public float minAngle = -25f;
    public float maxAngle = 65f;

    private float pitch = 15f;

    void Start()
    {
        if (player == null && transform.parent != null)
            player = transform.parent;
    }

    void Update()
    {
        float deltaX = 0f;
        float deltaY = 0f;

        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);

            // الكاميرا تعمل في النصف الأيمن وأعلى الشاشة فقط
            if (touch.position.x > Screen.width * 0.48f &&
                touch.position.y > Screen.height * 0.35f)
            {
                deltaX += touch.deltaPosition.x;
                deltaY += touch.deltaPosition.y;
            }
        }

        if (Input.touchCount == 0 &&
            Input.GetMouseButton(0))
        {
            deltaX = Input.GetAxis("Mouse X") * 10f;
            deltaY = Input.GetAxis("Mouse Y") * 10f;
        }

        if (player != null)
            player.Rotate(Vector3.up, deltaX * sensitivity);

        pitch -= deltaY * sensitivity;
        pitch = Mathf.Clamp(pitch, minAngle, maxAngle);

        transform.localRotation =
            Quaternion.Euler(pitch, 0f, 0f);
    }
}
