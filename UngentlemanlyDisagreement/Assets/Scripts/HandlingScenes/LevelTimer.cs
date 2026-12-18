using TMPro;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class LevelTimer : MonoBehaviour
{
    [Header("Round Settings")]
    [SerializeField] private float roundDuration = 180f;

    [Header("Round Start Audio")]
    [SerializeField] private AudioClip roundStartClip;
    [SerializeField, Range(0f, 1f)]
    private float roundStartVolume = 1f;

    [Header("Round OST")]
    [SerializeField] private AudioClip ostClip;
    [SerializeField, Range(0f, 1f)]
    private float ostVolume = 0.7f;
    [SerializeField] private bool loopOST = true;

    private float timeRemaining;
    private TMP_Text timerText;
    public GameObject ScoreBoard;

    private bool levelFinished = false;
    private AudioSource ostAudioSource;

    public int waitTime = 10;

    void Start()
    {
        timeRemaining = roundDuration;

        timerText = GetComponent<TMP_Text>();

        if (ScoreBoard != null)
            ScoreBoard.SetActive(false);

        UpdateTimerDisplay();

        StartCoroutine(PlayRoundAudioSequence());
    }

    private IEnumerator PlayRoundAudioSequence()
    {
        // Create or get the audio source.
        ostAudioSource = GetComponent<AudioSource>();

        if (ostAudioSource == null)
            ostAudioSource = gameObject.AddComponent<AudioSource>();

        // Configure audio as 2D.
        ostAudioSource.spatialBlend = 0f;
        ostAudioSource.playOnAwake = false;
        ostAudioSource.loop = false;

        // Begin loading the OST early.
        if (ostClip != null)
            ostClip.LoadAudioData();

        // Play the round-start sound in 2D.
        if (roundStartClip != null)
        {
            ostAudioSource.PlayOneShot(
                roundStartClip,
                roundStartVolume
            );

            yield return new WaitForSeconds(
                roundStartClip.length
            );
        }

        if (ostClip == null)
            yield break;

        // Wait for the OST to finish loading.
        while (ostClip.loadState == AudioDataLoadState.Loading)
            yield return null;

        if (ostClip.loadState != AudioDataLoadState.Loaded)
        {
            Debug.LogWarning(
                "LevelTimer: OST audio failed to load."
            );
            yield break;
        }

        // Start the OST in 2D.
        ostAudioSource.clip = ostClip;
        ostAudioSource.volume = ostVolume;
        ostAudioSource.loop = loopOST;
        ostAudioSource.Play();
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