using UnityEngine;

public class CameraFollowWithBounds : MonoBehaviour
{
    public Transform player;      // Player
    public Camera cam;            // Main Camera
    public float smoothSpeed = 0.15f;

    // Private
    private Vector2 minLimit;
    private Vector2 maxLimit;

    private void Start()
    {
        if (cam == null) cam = Camera.main;

        BoxCollider2D col = GetComponent<BoxCollider2D>();

        float camHeight = cam.orthographicSize;
        float camWidth = camHeight * cam.aspect;

        // Kamera haritanın dışına çıkmasın diye sınırlar hesaplanıyor
        minLimit = col.bounds.min + new Vector3(camWidth, camHeight);
        maxLimit = col.bounds.max - new Vector3(camWidth, camHeight);
    }

    private void LateUpdate()
    {
        if (player == null) return;

        Vector3 desiredPos = player.position;
        desiredPos.z = cam.transform.position.z;

        float clampedX = Mathf.Clamp(desiredPos.x, minLimit.x, maxLimit.x);
        float clampedY = Mathf.Clamp(desiredPos.y, minLimit.y, maxLimit.y);

        Vector3 finalPos = new Vector3(clampedX, clampedY, desiredPos.z);

        cam.transform.position = Vector3.Lerp(cam.transform.position, finalPos, smoothSpeed);
    }
}
