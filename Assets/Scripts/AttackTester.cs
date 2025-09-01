using UnityEngine;

public class AttackTester : MonoBehaviour
{
    void Start()
    {
        Debug.Log("Update corriendo");
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Z))
        {
            Collider[] hits = Physics.OverlapSphere(transform.position + transform.forward, 2f);
            Debug.Log("Detectados: " + hits.Length);

            foreach (var h in hits)
            {
                Debug.Log("→ " + h.name);

                var skel = h.GetComponentInParent<EnemySkeleton>();
                if (skel != null) skel.TakeDamage(1);

                var shooter = h.GetComponentInParent<EnemyShooter>();
                if (shooter != null) shooter.TakeDamage(1);
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position + transform.forward, 2f);
    }
}
