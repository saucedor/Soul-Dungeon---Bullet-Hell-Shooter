using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class BossWizard : MonoBehaviour, IDamageable
{
    [Header("Refs")]
    public Transform player;                     // asigna al Player
    public Transform firePoint;                  // Empty en el báculo
    public EnemyBullet bulletPrefab;             // tu prefab EnemyBullet
    public Animator animator;

    [Header("General")]
    public int lives = 3;                        // 3 golpes para morir
    public float invulTime = 2f;                 // inmune tras cada golpe
    public float startRadius = 7f;               // arranca al acercarse
    public float bulletSpeedPhase1 = 8f;
    public float bulletSpeedPhase2 = 12f;
    public float bulletSpeedPhase3 = 15f;

    [Header("Patrones")]
    public int circleBullets = 20;
    public float circleInterval = 1.5f;

    public int rainBursts = 12;
    public float rainSpread = 12f;
    public float rainInterval = 0.2f;

    public int spiralShots = 80;
    public float spiralStepDeg = 15f;
    public float spiralInterval = 0.08f;

    public int pushRings = 3;
    public int pushBulletsPerRing = 28;
    public float pushRingDelay = 0.2f;

    private bool fightStarted = false;
    private bool phaseInterrupted = false;
    private bool vulnerable = false;
    private int currentPhase = 1;

    void Reset() => animator = GetComponent<Animator>();

    void Update()
    {
        if (!fightStarted && player != null)
        {
            float d = Vector3.Distance(player.position, transform.position);
            if (d <= startRadius) StartFight();
        }
    }

    public void StartFight()
    {
        if (fightStarted) return;
        fightStarted = true;
        StartCoroutine(FightLoop());
    }

    IEnumerator FightLoop()
    {
        while (lives > 0)
        {
            phaseInterrupted = false;
            vulnerable = true;

            switch (currentPhase)
            {
                case 1:
                    animator.SetTrigger("Cast01");
                    yield return StartCoroutine(Pattern_Circle(bulletSpeedPhase1));
                    break;
                case 2:
                    animator.SetTrigger("Cast02");
                    yield return StartCoroutine(Pattern_Rain(bulletSpeedPhase2));
                    break;
                case 3:
                    animator.SetTrigger("Cast03");
                    yield return StartCoroutine(Pattern_Spiral(bulletSpeedPhase3));
                    break;
            }

            // se interrumpió porque lo golpearon
            vulnerable = false;
            animator.SetTrigger("Hurt");

            // invulnerable + empujón
            yield return StartCoroutine(InvulnerabilityBurst());

            if (lives <= 0) break;

            // transición de fase
            currentPhase++;
            animator.SetTrigger("Phase");
            yield return new WaitForSeconds(1f);
        }

        // muerte
        animator.SetTrigger("Die");
        // aquí puedes abrir puertas, soltar loot, etc.
        Destroy(gameObject, 3f);
    }

    // ========== Patrones ==========
    IEnumerator Pattern_Circle(float speed)
    {
        while (!phaseInterrupted)
        {
            FireCircle(circleBullets, speed);
            yield return new WaitForSeconds(circleInterval);
        }
    }

    IEnumerator Pattern_Rain(float speed)
    {
        while (!phaseInterrupted)
        {
            for (int i = 0; i < rainBursts; i++)
            {
                Vector3 dir = (player.position - transform.position).normalized;
                dir = Quaternion.Euler(0, Random.Range(-rainSpread, rainSpread), 0) * dir;
                Spawn(dir, speed);
                yield return new WaitForSeconds(rainInterval);
                if (phaseInterrupted) break;
            }
        }
    }

    IEnumerator Pattern_Spiral(float speed)
    {
        float angle = 0f;
        while (!phaseInterrupted)
        {
            float rad = angle * Mathf.Deg2Rad;
            Vector3 dir = new Vector3(Mathf.Cos(rad), 0, Mathf.Sin(rad));
            Spawn(dir, speed);
            angle += spiralStepDeg;
            yield return new WaitForSeconds(spiralInterval);
        }
    }

    // ========== Daño ==========
    public void TakeDamage(int dmg)
    {
        if (!fightStarted) return;
        if (!vulnerable) return;

        lives -= 1;
        phaseInterrupted = true;
        vulnerable = false;
    }

    // ========== Invulnerable + empuje ==========
    IEnumerator InvulnerabilityBurst()
    {
        float t = 0f;
        while (t < invulTime)
        {
            t += Time.deltaTime;
            yield return null;
        }

        // anillos de empuje
        for (int r = 0; r < pushRings; r++)
        {
            FireCircle(pushBulletsPerRing, 12f);
            yield return new WaitForSeconds(pushRingDelay);
        }
    }

    // ========== Helpers ==========
    void FireCircle(int bullets, float speed)
    {
        float step = 360f / bullets;
        for (int i = 0; i < bullets; i++)
        {
            float a = i * step * Mathf.Deg2Rad;
            Vector3 dir = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
            Spawn(dir, speed);
        }
    }

    void Spawn(Vector3 dir, float speed)
    {
        EnemyBullet b = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        b.transform.forward = dir.normalized;
        b.speed = speed;
    }

    // gizmo para radio de inicio
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, startRadius);
    }
}
