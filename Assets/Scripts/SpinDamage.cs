using UnityEngine;

public class SpinDamage : MonoBehaviour
{
    public int damage = 1;
    private bool active = false;

    public void Activate()  { active = true; }
    public void Deactivate(){ active = false; }

    void OnTriggerEnter(Collider other)
    {
        if (!active) return;

        if (other.CompareTag("Enemy"))
        {
            EnemySkeleton enemy = other.GetComponent<EnemySkeleton>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }
        }
    }
}
