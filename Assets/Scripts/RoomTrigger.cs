using UnityEngine;

public class RoomTrigger : MonoBehaviour
{
    [Tooltip("Sala que se activará al entrar en el pasillo")]
    public GameObject roomToActivate;

    [Tooltip("Sala que se desactivará al entrar en el pasillo (opcional)")]
    public GameObject roomToDeactivate;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (roomToActivate != null)
                roomToActivate.SetActive(true);

            if (roomToDeactivate != null)
                roomToDeactivate.SetActive(false);

            // Desactivar SOLO el collider, no el objeto entero
            GetComponent<Collider>().enabled = false;
        }
    }

}
