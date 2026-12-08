using TMPro;
using UnityEngine;

public class PlayerStatsUI : MonoBehaviour
{
    public int playerNumber = 1;
    public TMP_Text playerLabel;
    public TMP_Text hitsText;
    public TMP_Text killsText;
    public TMP_Text healthText;

    private PlayerHealth player;

    void Start()
    {
        playerLabel.text = "PLAYER " + playerNumber;
    }

    void Update()
    {
        if (player == null)
        {
            foreach (PlayerHealth health in FindObjectsByType<PlayerHealth>(FindObjectsSortMode.None))
            {
                if (health.GetComponent<PlayerControllerAssignment>().PlayerNumber == playerNumber)
                {
                    player = health;
                    break;
                }
            }
        }

        if (player == null) return;

        hitsText.text = "HITS\n" + player.hits;
        killsText.text = "KILLS\n" + player.kills;
        healthText.text = "HP\n" + Mathf.CeilToInt(player.currentHealth);

    }
}
