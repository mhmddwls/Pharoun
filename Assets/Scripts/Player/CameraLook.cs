
using UnityEngine;

public class CameraLook : MonoBehaviour
{
    public Transform player;
    public float sensitivity = 0.15f;
    public float minAngle = -35f;
    public float maxAngle = 65f;

    float pitch;

    void Start()
    {
        if (player == null)
            player = transform.parent;
    }

    void Update()
    {
        float x = 0;
        float y = 0;

        if (Input.touchCount > 0)
        {
            Touch t = Input.GetTouch(0);

            if (t.position.x > Screen.width * 0.35f &&
                t.position.y > Screen.height * 0.25f)
            {
                x = t.deltaPosition.x;
                y = t.deltaPosition.y;
            }
        }
        else
        {
            if (Input.GetMouseButton(0))
            {
                x = Input.GetAxis("Mouse X") * 10f;
                y = Input.GetAxis("Mouse Y") * 10f;
            }
        }

        if (player != null)
            player.Rotate(Vector3.up, x * sensitivity);

        pitch -= y * sensitivity;
        pitch = Mathf.Clamp(pitch, minAngle, maxAngle);

        transform.localRotation = Quaternion.Euler(pitch, 0, 0);
    }
}
