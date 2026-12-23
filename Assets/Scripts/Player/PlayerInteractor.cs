
using UnityEngine;

public class PlayerInteractor : MonoBehaviour
{
    public float interactionDistance = 4f;

    private Camera playerCamera;
    private IGameInteractable currentTarget;

    public static bool InteractPressed;

    void Start()
    {
        playerCamera = Camera.main;
    }

    void Update()
    {
        if (playerCamera == null)
            playerCamera = Camera.main;

        FindTarget();

        if (InteractPressed || Input.GetKeyDown(KeyCode.E))
        {
            InteractPressed = false;

            if (currentTarget != null)
                currentTarget.Interact(gameObject);
        }
    }

    void FindTarget()
    {
        currentTarget = null;

        if (playerCamera == null) return;

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        RaycastHit hit;

        if (Physics.Raycast(
            ray, out hit, interactionDistance))
        {
            MonoBehaviour[] components =
                hit.collider.GetComponentsInParent<MonoBehaviour>();

            foreach (MonoBehaviour component in components)
            {
                if (component is IGameInteractable interactable)
                {
                    currentTarget = interactable;
                    break;
                }
            }
        }
    }

    void OnGUI()
    {
        if (currentTarget == null) return;

        GUI.Box(
            new Rect(Screen.width / 2 - 100,
            Screen.height - 150, 200, 40),
            "E - INTERACT"
        );
    }

    public interface IGameInteractable
    {
        void Interact(GameObject player);
    }
}
