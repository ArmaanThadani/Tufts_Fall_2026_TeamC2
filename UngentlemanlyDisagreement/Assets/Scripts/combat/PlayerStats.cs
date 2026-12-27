using UnityEngine;
using System.Collections.Generic;

public class PlayerStats
{
    public int playerNumber = -1;

    public int controllerSlot = -3;

    public int points = 0;

    [Header("Health")]
    public float maxHealth = 75f; //75

    [Header("Knockback")]
    public float knockbackForce = 5f;
    public float knockbackUpwardForce = 1.5f;

    [Header("Movement")]
    public float moveSpeed = 10;
    public float jumpForce = 15f;

    [Header("Punch")]
    public float punchRange = 1.2f;
    public float punchDamage = 5f;
    public float attackCooldown = 1f;

    [Header("Upgrades")]
    public List<UpgradeCardStats> playerUpgrades = new List<UpgradeCardStats>();

    public void ApplyUpgrade(UpgradeCardStats cardData) 
    {
        if (cardData == null) {
            Debug.Log("Card data is null!");
            return;
        }

        playerUpgrades.Add(cardData);

        // Modify the actual stat using a switch statement
        switch (cardData.upgradeType)
        {
            case UpgradeType.PunchDamage:
                punchDamage += cardData.upgradeValue1;
                break;

            case UpgradeType.Speed:
                moveSpeed += cardData.upgradeValue1;
                break;

            case UpgradeType.MaxHealth:
                maxHealth += cardData.upgradeValue1;
                break;

            default:
                Debug.LogWarning("Unhandled upgrade type: " + cardData.upgradeType);
                break;
        }

        Debug.Log($"Upgraded {cardData.cardName}! New {cardData.upgradeType} value: {cardData.upgradeValue1}");
    }


}
