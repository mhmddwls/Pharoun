
using UnityEngine;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    public float currentHealth = 100f;

    public bool IsDead => currentHealth <= 0f;

    private PlayerController controller;
    private bool respawning;

    void Awake()
    {
        controller = GetComponent<PlayerController>();

        currentHealth = GameManager.Instance != null
            ? GameManager.Instance.Health
            : maxHealth;

        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
    }

    public void TakeDamage(float damage)
    {
        if (IsDead || respawning) return;

        currentHealth = Mathf.Max(0, currentHealth - damage);
        SaveHealth();

        if (IsDead)
            StartCoroutine(Respawn());
    }

    public void Heal(float amount)
    {
        if (IsDead) return;

        currentHealth = Mathf.Min(
            maxHealth,
            currentHealth + Mathf.Max(0, amount)
        );

        SaveHealth();
    }

    void SaveHealth()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.Health =
                Mathf.RoundToInt(currentHealth);

            GameManager.Instance.Save();
        }
    }

    IEnumerator Respawn()
    {
        respawning = true;

        if (controller != null)
            controller.enabled = false;

        yield return new WaitForSeconds(3f);

        transform.position = new Vector3(0, 1, -10);

        currentHealth = maxHealth;
        SaveHealth();

        if (controller != null)
            controller.enabled = true;

        respawning = false;
    }

    void OnGUI()
    {
        GUI.Box(
            new Rect(20, 20, 220, 30),
            "HEALTH: " + Mathf.CeilToInt(currentHealth)
        );

        GUI.color = Color.green;

        GUI.Box(
            new Rect(25, 50, 210 * currentHealth / maxHealth, 10),
            ""
        );

        GUI.color = Color.white;

        if (IsDead)
        {
            GUI.Box(
                new Rect(Screen.width / 2 - 100,
                Screen.height / 2 - 30, 200, 60),
                "RESPAWNING..."
            );
        }
    }
}
