using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public float speed = 10f;
    public float lifeTime = 5f;

    void Start()
    {
        Destroy(gameObject, lifeTime); // autodestruir
    }

    void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // ⚠️ checar si está bloqueando (escudo activo)
            var combat = other.GetComponent<PlayerCombat>();
            if (combat != null && combat.IsBlocking())
            {
                // jugador es inmune → no hacer nada
            }
            else
            {
                PlayerStats.Instance.TakeDamage(0.25f);
            }

            Destroy(gameObject);
        }
        else if (other.gameObject.layer == LayerMask.NameToLayer("Walls"))
        {
            Destroy(gameObject);
        }
    }
}
