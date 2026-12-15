using UnityEngine;

public class PlayerDeath : MonoBehaviour
{
    [Header("Death Sound")]
    [SerializeField] private AudioClip deathClip;
    [SerializeField, Range(0f, 1f)] private float deathVolume = 1f;

    private PlayerMovement movement;
    private PlayerCombat combat;
    private bool hasDied;

    private void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        combat = GetComponent<PlayerCombat>();
    }

    public void Die(Vector3 hitDirection)
    {
        if (hasDied)
            return;

        hasDied = true;

        if (movement != null)
            movement.enabled = false;

        if (combat != null)
            combat.enabled = false;

        if (deathClip != null)
        {
            AudioSource.PlayClipAtPoint(
                deathClip,
                Camera.main != null
                    ? Camera.main.transform.position
                    : transform.position,
                deathVolume
            );
        }

        Debug.Log(name + " has died!");
    }
}