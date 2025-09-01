using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[RequireComponent(typeof(Animator))]
public class PlayerCombat : MonoBehaviour
{
    private Animator animator;

    [Header("Dash")]
    public float dashDistance = 3f;
    public float dashCooldown = 1f;
    private float nextDashTime = 0f;

    // Altura del suelo (se toma al iniciar para no flotar)
    private float baseY;

    // ===== NUEVO =====
    [Header("Daño por área (sin hitboxes)")]
    [SerializeField] private Transform attackPoint;   // un Empty frente al jugador
    [SerializeField] private float attackRadius = 1.1f;
    [SerializeField] private float spinRadius   = 1.8f;
    [SerializeField] private int   attackDamage = 1;
    [SerializeField] private LayerMask enemyMask;     // asigna "Enemy" layer aquí

    private bool isBlocking = false;

    void Start()
    {
        animator = GetComponent<Animator>();
        baseY = transform.position.y;
    }

    void Update()
    {
        // --- Ataque básico (clic izq) ---
        if (Input.GetMouseButtonDown(0))
        {
            animator.SetTrigger("Attack");
            // pequeña ventana donde hacemos el barrido (0.1-0.2s después del click)
            StartCoroutine(DoAreaStrike(attackPoint ? attackPoint.position : transform.position + transform.forward * 0.8f,
                                        attackRadius,
                                        0.12f));
        }

        // --- Escudo (clic der mantener) ---
        if (Input.GetMouseButtonDown(1))
        {
            animator.SetBool("Block", true);
            isBlocking = true;
        }
        if (Input.GetMouseButtonUp(1))
        {
            animator.SetBool("Block", false);
            isBlocking = false;
        }

        // --- Spinning Attack (E) ---
        if (Input.GetKeyDown(KeyCode.E))
        {
            animator.SetTrigger("Special");
            // ventana un poco más larga y radio mayor
            StartCoroutine(DoAreaStrike(transform.position, spinRadius, 0.05f, 5)); // 5 barridos en ~0.25s
        }

        // --- Dash (Q) ---
        if (Input.GetKeyDown(KeyCode.Q) && Time.time >= nextDashTime)
        {
            SimpleDash();
            nextDashTime = Time.time + dashCooldown;
        }
    }

    public bool IsBlocking() => isBlocking;

    void SimpleDash()
    {
        Vector3 fwd = transform.forward;
        fwd.y = 0f;
        if (fwd.sqrMagnitude < 0.0001f) fwd = Vector3.forward;

        Vector3 target = transform.position + fwd.normalized * dashDistance;
        target.y = baseY;
        transform.position = target;
    }

    // ===== NUEVO =====
    IEnumerator DoAreaStrike(Vector3 center, float radius, float delayToHit, int pulses = 1)
    {
        // Espera un poquito para sincronizar con el impacto visual del arma
        yield return new WaitForSeconds(delayToHit);

        var hitSet = new HashSet<IDamageable>();

        for (int i = 0; i < pulses; i++)
        {
            Collider[] hits = Physics.OverlapSphere(center, radius, enemyMask, QueryTriggerInteraction.Ignore);
            foreach (var c in hits)
            {
                var dmg = c.GetComponentInParent<IDamageable>();
                if (dmg != null && !hitSet.Contains(dmg))
                {
                    dmg.TakeDamage(attackDamage);
                    hitSet.Add(dmg);
                }
            }
            // Si queremos varios “ticks” (para el spin), espera un poco entre barridos
            if (i < pulses - 1) yield return new WaitForSeconds(0.05f);
        }
    }

    // Gizmos para ver radios en escena
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 p = attackPoint ? attackPoint.position : transform.position + transform.forward * 0.8f;
        Gizmos.DrawWireSphere(p, attackRadius);

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, spinRadius);
    }
}
