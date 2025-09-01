using UnityEngine;

public class EnemyShooter : MonoBehaviour, IDamageable
{
    [Header("Vida")]
    public int maxHealth = 3;
    private bool dead = false;

    [Header("Ataque")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireRate = 2f;
    public float spreadAngle = 15f;
    public int radialBullets = 12;

    Animator anim;
    Transform player;
    float nextFireTime;

    void Start()
    {
        anim = GetComponent<Animator>();
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p) player = p.transform;
    }

    void Update()
    {
        if (dead) return;

        if (Time.time >= nextFireTime)
        {
            int pattern = Random.Range(0, 3);
            Attack(pattern);
            nextFireTime = Time.time + fireRate;
        }
    }

    void Attack(int pattern)
    {
        anim.SetTrigger("Attack01");

        switch (pattern)
        {
            case 0: StraightShot(); break;
            case 1: RadialBurst(); break;
            case 2: SpreadShot(); break;
        }
    }

    public void TakeDamage(int amount)
    {
        if (dead) return;
        maxHealth -= amount;
        anim.SetTrigger("Hit");

        if (maxHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        dead = true;
        anim.SetTrigger("Die");
        Destroy(gameObject, 1.2f);
    }

    void StraightShot()
    {
        if (!player) return;
        Vector3 dir = (player.position - transform.position).normalized;
        Quaternion rot = Quaternion.LookRotation(dir);
        Instantiate(bulletPrefab, firePoint.position, rot);
    }

    void RadialBurst()
    {
        for (int i = 0; i < radialBullets; i++)
        {
            float angle = i * (360f / radialBullets);
            Quaternion rot = Quaternion.Euler(0, angle, 0);
            Instantiate(bulletPrefab, firePoint.position, rot);
        }
    }

    void SpreadShot()
    {
        if (!player) return;
        Vector3 dir = (player.position - transform.position).normalized;
        Quaternion baseRot = Quaternion.LookRotation(dir);

        for (int i = -1; i <= 1; i++)
        {
            Quaternion rot = baseRot * Quaternion.Euler(0, i * spreadAngle, 0);
            Instantiate(bulletPrefab, firePoint.position, rot);
        }
    }
}
