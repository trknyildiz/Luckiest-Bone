using UnityEngine;

public class TeleportDirectional : MonoBehaviour
{
    public Transform[] teleportPoints;
    public float maxDistance = 10f; // Işınlanma için maksimum mesafe

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.W)) Teleport(Vector2.up);
        if (Input.GetKeyDown(KeyCode.S)) Teleport(Vector2.down);
        if (Input.GetKeyDown(KeyCode.A)) Teleport(Vector2.left);
        if (Input.GetKeyDown(KeyCode.D)) Teleport(Vector2.right);
    }

    void Teleport(Vector2 direction)
    {
        Transform bestPoint = null;
        float closestDistance = Mathf.Infinity;

        foreach (Transform point in teleportPoints)
        {
            Vector2 diff = point.position - transform.position;
            // Karakterin baktığı yönle aynı yönde mi kontrol et
            if (Vector2.Dot(diff.normalized, direction) > 0.7f) // 45 derece tolerans
            {
                float distance = diff.magnitude;
                if (distance < closestDistance && distance <= maxDistance)
                {
                    closestDistance = distance;
                    bestPoint = point;
                }
            }
        }

        if (bestPoint != null)
        {
            transform.position = bestPoint.position;
        }
    }
}
