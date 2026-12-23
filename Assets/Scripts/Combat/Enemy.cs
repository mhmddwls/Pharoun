
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Health")]
    public int maxHealth = 100;
    public int health = 100;

    [Header("Movement")]
    public float detectionRange = 18f;
    public float attackRange = 2f;
    public float moveSpeed = 2.5f;
    public float rotationSpeed = 6f;

    [Header("Attack")]
    public float attackDamage = 10f;
    public float attackCooldown = 1.5f;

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
            transform.position,
            player.position
        );

        if (distance > detectionRange)
            return;

        if (distance > attackRange)
        {
            ChasePlayer();
        }
        else
        {
            AttackPlayer();
        }
    }

    void FindPlayer()
    {
        GameObject target = GameObject.Find("Player");

        if (target != null)
        {
            player = target.transform;
            playerHealth = target.GetComponent<PlayerHealth>();
        }
    }

    void ChasePlayer()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.01f)
            return;

        Quaternion rotation = Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            rotation,
            rotationSpeed * Time.deltaTime
        );

        transform.position +=
            transform.forward * moveSpeed * Time.deltaTime;
    }

    void AttackPlayer()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion rotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                rotation,
                rotationSpeed * Time.deltaTime
            );
        }

        if (Time.time >= nextAttackTime)
        {
            nextAttackTime = Time.time + attackCooldown;

            if (playerHealth != null)
            {
                playerHealth.TakeDamage(attackDamage);
                Debug.Log("Enemy attacked player!");
            }
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        health -= Mathf.Abs(damage);

        if (health <= 0)
            Die();
    }

    void Die()
    {
        isDead = true;

        Debug.Log("Enemy defeated!");

        Destroy(gameObject);
    }
}
