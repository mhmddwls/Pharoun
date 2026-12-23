
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    public float currentHealth = 100f;

    public bool IsDead => currentHealth <= 0;

    void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        if (IsDead) return;

        currentHealth = Mathf.Max(0, currentHealth - damage);

        if (IsDead)
        {
            Debug.Log("Player defeated!");
            GetComponent<PlayerController>().enabled = false;
        }
    }

    public void Heal(float amount)
    {
        if (!IsDead)
            currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
    }

    void OnGUI()
    {
        GUI.Box(new Rect(20, 20, 220, 35),
            "HEALTH: " + Mathf.CeilToInt(currentHealth));

        GUI.color = Color.green;
        GUI.Box(new Rect(25, 45, 210 * currentHealth / maxHealth, 12), "");
        GUI.color = Color.white;

        if (IsDead)
        {
            GUI.Box(new Rect(Screen.width / 2 - 100,
                Screen.height / 2 - 30, 200, 60), "YOU ARE DEFEATED");
        }
    }
}
