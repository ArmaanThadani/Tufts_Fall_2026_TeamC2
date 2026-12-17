using UnityEngine;
using System.Collections.Generic;

[DefaultExecutionOrder(-100)]
public class PlayerStatsHandler : MonoBehaviour
{
    public static List<PlayerStats> playerStats = new List<PlayerStats>();

    private void Awake() 
    {

    }

    public void makePlayerStats()
    {
        if (playerStats.Count != 0) {
            return;
        }

        for (int i = 0; i < 4; i++) 
        {
            playerStats.Add(new PlayerStats());

            Debug.Log("Added Player Stats!");
        }
    }

    public void ApplyUpgradeToPlayer(int playerNumber, UpgradeCardStats cardData)
    {
        for (int i = 0; i < 4; i++) {
            if (playerStats[i].playerNumber == playerNumber) {
                playerStats[i].ApplyUpgrade(cardData);
                Debug.Log($"Applied {cardData.cardName} to Player {playerNumber}");
                return;
            }
        }

        Debug.LogError("Invalid player number passed to PlayerStatsHandler!");
    }
}
