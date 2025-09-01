using UnityEngine;

public class CameraWallTransparency : MonoBehaviour
{
    public Transform player;
    public LayerMask wallMask;
    private Transform lastWallHit;

    void Update()
    {
        Ray ray = new Ray(transform.position, player.position - transform.position);
        if (Physics.Raycast(ray, out RaycastHit hit, 100f, wallMask))
        {
            if (hit.transform != lastWallHit)
            {
                if (lastWallHit != null)
                    SetAlpha(lastWallHit, 1f);

                lastWallHit = hit.transform;
                SetAlpha(lastWallHit, 0.3f);
            }
        }
        else if (lastWallHit != null)
        {
            SetAlpha(lastWallHit, 1f);
            lastWallHit = null;
        }
    }

    void SetAlpha(Transform obj, float alpha)
    {
        foreach (var rend in obj.GetComponentsInChildren<Renderer>())
        {
            Color c = rend.material.color;
            c.a = alpha;
            rend.material.color = c;
        }
    }
}
