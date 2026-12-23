
using UnityEngine;

public class WeaponController : MonoBehaviour
{
    public float damage = 25f;
    public float attackRange = 5f;
    public float attackCooldown = 0.5f;

    private float nextAttackTime;

    public static bool AttackRequested;

    public static void RequestAttack()
    {
        AttackRequested = true;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F) ||
            Input.GetMouseButtonDown(0))
        {
            AttackRequested = true;
        }

        if (AttackRequested)
        {
            AttackRequested = false;
            Attack();
        }
    }

    public void Attack()
    {
        if (Time.time < nextAttackTime)
            return;

        nextAttackTime = Time.time + attackCooldown;

        Camera cam = Camera.main;
        Vector3 origin = cam != null
            ? cam.transform.position
            : transform.position + Vector3.up;

        Vector3 direction = cam != null
            ? cam.transform.forward
            : transform.forward;

        RaycastHit hit;

        if (Physics.Raycast(origin, direction,
            out hit, attackRange))
        {
            Enemy enemy = hit.collider.GetComponentInParent<Enemy>();

            if (enemy != null)
                enemy.TakeDamage(Mathf.RoundToInt(damage));
        }
    }
}
