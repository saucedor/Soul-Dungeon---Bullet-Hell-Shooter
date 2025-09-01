using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(CapsuleCollider))]
[RequireComponent(typeof(Rigidbody))]
public class EnemySkeleton : MonoBehaviour, IDamageable
{
    [Header("Detección y combate")]
    public float chaseRange = 12f;
    public float attackRange = 1.7f;
    public float attackCooldown = 0.9f;
    public float attackWindup = 0.25f; 
    public float damage = 1f;

    [Header("Salud")]
    public int maxHealth = 3;

    private NavMeshAgent agent;
    private Animator anim;
    private Transform player;

    private int currentHealth;
    private float lastAttack;
    private bool dead;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        anim  = GetComponent<Animator>();

        // rigidbody solo para colisiones
        var rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity  = false;
    }

    void OnEnable()
    {
        dead = false;
        currentHealth = maxHealth;
        lastAttack = -attackCooldown;

        if (!player)
        {
            var p = GameObject.FindGameObjectWithTag("Player");
            if (p) player = p.transform;
        }
    }

    void Update()
    {
        if (dead || !player) { anim.SetFloat("Speed", 0f); return; }

        float dist = Vector3.Distance(transform.position, player.position);

        if (dist <= chaseRange && dist > attackRange)
        {
            agent.isStopped = false;
            agent.SetDestination(player.position);
        }
        else
        {
            agent.isStopped = true;
        }

        anim.SetFloat("Speed", agent.velocity.magnitude);

        if (dist <= attackRange) TryAttack();
    }

    void TryAttack()
    {
        if (Time.time < lastAttack + attackCooldown) return;

        lastAttack = Time.time;

        // girar hacia el jugador solo en Y
        Vector3 look = player.position; 
        look.y = transform.position.y;
        transform.LookAt(look);

        anim.SetTrigger("Attack");
        Invoke(nameof(DealDamage), attackWindup);
    }

    void DealDamage()
    {
        if (dead || !player) return;

        if (Vector3.Distance(transform.position, player.position) <= attackRange + 0.2f)
        {
            var combat = player.GetComponent<PlayerCombat>();
            if (combat == null || !combat.IsBlocking())
                PlayerStats.Instance.TakeDamage(damage);
        }
    }

    public void TakeDamage(int amount)
    {
        if (dead) return;

        currentHealth -= amount;
        anim.SetTrigger("Hit");

        if (currentHealth <= 0) Die();
    }

    void Die()
    {
        dead = true;
        agent.isStopped = true;
        anim.SetTrigger("Die");
        Invoke(nameof(DisableSelf), 1.2f);
    }

    void DisableSelf() => gameObject.SetActive(false);

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, chaseRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
