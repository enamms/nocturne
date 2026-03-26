using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;  // Assign the player in the Inspector
    public float smoothSpeed = 5f;
    public Vector3 offset = new Vector3(0, 0, -10); // Keep Z at -10 for 2D
    public float minX, maxX, minY, maxY; // Set these in the Inspector


    void LateUpdate()
{
    if (player != null)
    {
        Vector3 targetPosition = player.position + offset;

        // Clamp the camera position to stay within map bounds
        float clampedX = Mathf.Clamp(targetPosition.x, minX, maxX);
        float clampedY = Mathf.Clamp(targetPosition.y, minY, maxY);

        transform.position = Vector3.Lerp(transform.position, new Vector3(clampedX, clampedY, targetPosition.z), smoothSpeed * Time.deltaTime);
    }
}
}
