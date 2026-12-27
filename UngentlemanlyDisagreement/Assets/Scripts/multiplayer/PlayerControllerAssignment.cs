
using UnityEngine;

public class PlayerControllerAssignment : MonoBehaviour
{
    public int PlayerNumber { get; private set; }
    public int ControllerSlot { get; private set; }


    public void SetAssignment(int playerNumber, int controllerSlot)
    {
        PlayerNumber = playerNumber;
        ControllerSlot = controllerSlot;

        PlayerMovement movement = GetComponent<PlayerMovement>();

        if (movement != null)
            movement.SetControllerSlot(controllerSlot);

        movement.SetStats(playerNumber);

        PlayerCombat combat = GetComponent<PlayerCombat>();

        if (combat != null)
            combat.SetControllerSlot(controllerSlot);

        combat.SetStats(playerNumber);

        PlayerHealth health = GetComponent<PlayerHealth>();
        health.controllerSlot = controllerSlot;
        health.SetStats(playerNumber);

        PlayerGear gear = GetComponent<PlayerGear>();
        gear.SetPlayerNumber(playerNumber);
    }
}
