using UnityEngine;
using TMPro;

public class ScoreBoardManager : MonoBehaviour
{

    public GameObject[] playerScore = new GameObject[4];

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void GetScores() {


        for (int i = 0; i < 4; i++) {
            TMP_Text playerScoreText 
                = playerScore[i].GetComponentInChildren<TMP_Text>(true);

            if (i < PlayerStatsHandler.playerStats.Count) {
                playerScoreText.text = "Player " + (i + 1) + ": " 
                +   PlayerStatsHandler.playerStats[i].points;
            } else {
                playerScore[i].SetActive(false);
            }

            
        }
    }
}
