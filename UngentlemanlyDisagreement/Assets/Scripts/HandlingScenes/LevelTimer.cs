using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelTimer : MonoBehaviour
{
    private float timeRemaining = 120;

    private TMP_Text timerText;

    public GameObject ScoreBoard;

    private bool levelFinished = false;

    void Start()
    {
        timerText = GetComponent<TMP_Text>();
        ScoreBoard.SetActive(false);
    }

    void Update()
    {
        if (levelFinished == true) return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0f)
        {
            //updates all the points of the player
            foreach (PlayerHealth health in FindObjectsByType<PlayerHealth>(FindObjectsSortMode.None))
            {
                health.UpdatePoints();
            }

            ScoreBoard.SetActive(true);

            ScoreBoard.GetComponentInChildren<ScoreBoardManager>(true).GetScores();

            levelFinished = true;
            return;
        }

        int totalSeconds = Mathf.CeilToInt(timeRemaining);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        timerText.text = "TIME: " + minutes + ":" + seconds.ToString("00");
    }
}
