
using UnityEngine;

public class PlayerDeath : MonoBehaviour
{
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

        Debug.Log(name + " has died!");
    }
}
