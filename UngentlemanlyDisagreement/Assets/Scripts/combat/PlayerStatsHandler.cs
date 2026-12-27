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
        for (int i = 0; i < playerStats.Count; i++) {
            if (playerNumber == playerStats[i].playerNumber) {
                playerStats[i].ApplyUpgrade(cardData);
                Debug.Log($"Applied {cardData.cardName} to Player {i}");
                return;
            }
        }

        Debug.LogError("Invalid player number passed to PlayerStatsHandler!");
    
    }

    //call after exiting back to main menu
    public void ClearPlayerStats() {
        Debug.Log("Clearing Player Stats...");
        playerStats.Clear();
    }
}
