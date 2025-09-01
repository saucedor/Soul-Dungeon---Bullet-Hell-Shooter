using UnityEngine;

public class RoomManager : MonoBehaviour
{
    [Header("Puerta que bloquea el pasillo")]
    public GameObject door;

    void Update()
    {
        // Busca todos los enemigos activos en la escena con tag Enemy
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        // Si ya no hay enemigos, desactiva la puerta
        if (enemies.Length == 0 && door != null && door.activeSelf)
        {
            door.SetActive(false); // desaparece la puerta
            Debug.Log("Todos los enemigos eliminados -> Puerta abierta!");
        }
    }
}

