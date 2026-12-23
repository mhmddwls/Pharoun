
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Health")]
    public int maxHealth = 100;
    public int health = 100;

    [Header("Movement")]
    public float detectionRange = 20f;
    public float attackRange = 2f;
    public float moveSpeed = 2.5f;
    public float rotationSpeed = 6f;

    [Header("Attack")]
    public float attackDamage = 10f;
    public float attackCooldown = 1.5f;

    [Header("Rewards")]
    public int experienceReward = 30;

    private Transform player;
    private PlayerHealth playerHealth;
    private float nextAttackTime;
    private bool isDead;

    void Start()
    {
        health = maxHealth;
        FindPlayer();
    }

    void Update()
    {
        if (isDead) return;

        if (player == null)
        {
            FindPlayer();
            return;
        }

        float distance = Vector3.Distance(
            transform.position, player.position
        );

        if (distance > detectionRange) return;

        if (distance > attackRange)
            ChasePlayer();
        else
            AttackPlayer();
    }

    void FindPlayer()
    {
        GameObject target = GameObject.Find("Player");

        if (target == null) return;

        player = target.transform;
        playerHealth = target.GetComponent<PlayerHealth>();
    }

    void ChasePlayer()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.01f) return;

        Quaternion rotation = Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            rotation,
            rotationSpeed * Time.deltaTime
        );

        Vector3 movement =
            transform.forward * moveSpeed * Time.deltaTime;

        transform.position += movement;
    }

    void AttackPlayer()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.01f)
        {
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(direction),
                rotationSpeed * Time.deltaTime
            );
        }

        if (Time.time >= nextAttackTime)
        {
            nextAttackTime = Time.time + attackCooldown;

            if (playerHealth != null)
                playerHealth.TakeDamage(attackDamage);
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        health -= Mathf.Abs(damage);

        Debug.Log("Enemy health: " + health);

        if (health <= 0)
            Die();
    }

    void Die()
    {
        isDead = true;

        GameObject target = GameObject.Find("Player");

        if (target != null)
        {
            PlayerStats stats = target.GetComponent<PlayerStats>();

            if (stats != null)
                stats.AddExperience(experienceReward);
        }

        Debug.Log("Enemy defeated! XP +" + experienceReward);

        Destroy(gameObject);
    }
}
