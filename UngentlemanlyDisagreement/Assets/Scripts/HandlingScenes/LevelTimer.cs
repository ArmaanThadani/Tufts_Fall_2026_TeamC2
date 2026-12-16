using TMPro;
using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class LevelTimer : MonoBehaviour
{
    [Header("Round Settings")]
    [SerializeField] private float roundDuration = 180f;

    [Header("Round Start Audio")]
    [SerializeField] private AudioClip roundStartClip;
    [SerializeField, Range(0f, 1f)]
    private float roundStartVolume = 1f;

    private float timeRemaining;
    private TMP_Text timerText;
    public GameObject ScoreBoard;

    private bool levelFinished = false;

    public int waitTime = 10;

    void Start()
    {
        timeRemaining = roundDuration;

        timerText = GetComponent<TMP_Text>();

        if (ScoreBoard != null)
            ScoreBoard.SetActive(false);

        UpdateTimerDisplay();

        // Play the universal round-start sound.
        if (roundStartClip != null)
        {
            AudioSource.PlayClipAtPoint(
                roundStartClip,
                Camera.main != null
                    ? Camera.main.transform.position
                    : transform.position,
                roundStartVolume
            );
        }
    }

    void Update()
    {
        if (levelFinished)
            return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;

            foreach (PlayerHealth health in
                FindObjectsByType<PlayerHealth>(
                    FindObjectsSortMode.None))
            {
                health.UpdatePoints();
            }

            if (ScoreBoard != null)
            {
                ScoreBoard.SetActive(true);

                ScoreBoardManager scoreManager =
                    ScoreBoard.GetComponentInChildren
                    <ScoreBoardManager>(true);

                if (scoreManager != null)
                    scoreManager.GetScores();
                else
                    Debug.LogWarning(
                        "LevelTimer: ScoreBoardManager not found.");
            }

            levelFinished = true;

            StartCoroutine(NextLevel());
        }

        UpdateTimerDisplay();
    }

    private void UpdateTimerDisplay()
    {
        if (timerText == null)
            return;

        int totalSeconds = Mathf.CeilToInt(timeRemaining);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        timerText.text = "TIME: " + minutes + ":" +
            seconds.ToString("00");
    }

    public IEnumerator NextLevel() 
    {
        yield return new WaitForSeconds(waitTime);

        FindFirstObjectByType<ScenesManager>().UpgradeScene();
    }
}