using UnityEngine;
using System.Collections.Generic;

public class PlayerAttackHitbox : MonoBehaviour
{
    public int damage = 1;
    public bool oneHitPerTargetPerActivation = true;

    bool active = false;
    HashSet<Collider> hitThisActivation = new HashSet<Collider>();

    public void Activate()
    {
        active = true;
        hitThisActivation.Clear();
    }

    public void Deactivate()
    {
        active = false;
    }

    void OnTriggerEnter(Collider other) { TryHit(other); }
    void OnTriggerStay(Collider other)  { TryHit(other); }

    void TryHit(Collider other)
    {
        if (!active) return;
        if (oneHitPerTargetPerActivation && hitThisActivation.Contains(other)) return;

        // Busca scripts en el parent del collider golpeado
        var skeleton = other.GetComponentInParent<EnemySkeleton>();
        if (skeleton != null) { skeleton.TakeDamage(damage); hitThisActivation.Add(other); return; }

        var shooter  = other.GetComponentInParent<EnemyShooter>();
        if (shooter  != null) { shooter.TakeDamage(damage);  hitThisActivation.Add(other); return; }
    }
}
