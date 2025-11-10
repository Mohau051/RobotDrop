using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;      // The player to follow
    public Vector3 offset;        // Optional offset (e.g., above or behind the player)
    public float followSpeed = 5f;

    void LateUpdate()
    {
        if (target == null) return;

        // Smoothly move camera towards the player’s position + offset
        Vector3 targetPosition = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, targetPosition, followSpeed * Time.deltaTime);
    }
}
