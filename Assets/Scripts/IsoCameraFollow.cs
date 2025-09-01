using UnityEngine;

public class IsoCameraFollow : MonoBehaviour
{
    public Transform target; // arrastra aquí el Player
    public float smoothSpeed = 0.1f;

    // Ajustes basados en tu cámara actual
    private Vector3 offset = new Vector3(0f, 3.80f, -2.50f);
    private Quaternion fixedRotation = Quaternion.Euler(23.045f, 0f, 0f);

    void LateUpdate()
    {
        if (!target) return;

        // Posición deseada según offset
        Vector3 desiredPos = target.position + offset;

        // Movimiento suave
        transform.position = Vector3.Lerp(transform.position, desiredPos, smoothSpeed);

        // Rotación fija
        transform.rotation = fixedRotation;
    }
}
