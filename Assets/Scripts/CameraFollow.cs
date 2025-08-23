using UnityEngine;

/// <summary>
/// Smoothly follows a target (player) while keeping the camera's Z position fixed.
/// </summary>
public class CameraFollow : MonoBehaviour
{
    [Header("Camera Settings")]
    [Tooltip("Target transform to follow, usually the player.")]
    public Transform target;

    [Tooltip("Offset relative to the target.")]
    public Vector3 offset = new Vector3(0f, 5f, -10f);

    [Tooltip("Time for smooth damping.")]
    public float smoothTime = 0f;

    // Velocity reference used by SmoothDamp
    private Vector3 velocity = Vector3.zero;

    /// <summary>
    /// Updates the camera position after all other updates.
    /// </summary>
    private void LateUpdate()
    {
        if (target == null) return;

        // Calculate desired position with offset, lock Z at -10
        Vector3 desiredPosition = new Vector3(
            target.position.x + offset.x,
            target.position.y + offset.y,
            -10f // fixed Z to prevent camera moving out of map
        );

        // Smoothly move the camera towards the desired position
        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref velocity, smoothTime);
    }
}
