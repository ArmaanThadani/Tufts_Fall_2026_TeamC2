
using UnityEngine;

public class FallRespawn : MonoBehaviour
{
    [Header("Respawn Settings")]
    [SerializeField] private Transform respawnPoint;
    [SerializeField] private float upwardOffset = 2f;

    private void OnTriggerEnter(Collider other)
    {
        PlayerMovement player =
            other.GetComponentInParent<PlayerMovement>();

        if (player == null || player.isDead)
            return;

        Rigidbody playerRb = player.GetComponent<Rigidbody>();

        if (playerRb == null)
            return;

        Vector3 respawnPosition;

        if (respawnPoint != null)
        {
            respawnPosition =
                respawnPoint.position + Vector3.up * upwardOffset;
        }
        else
        {
            // Fallback: teleport upward from the trigger.
            respawnPosition =
                new Vector3(
                    player.transform.position.x,
                    transform.position.y + upwardOffset,
                    player.transform.position.z
                );
        }

        playerRb.position = respawnPosition;
        playerRb.linearVelocity = Vector3.zero;
        playerRb.angularVelocity = Vector3.zero;
    }
}
