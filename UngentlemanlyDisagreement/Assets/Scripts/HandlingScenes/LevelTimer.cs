using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelTimer : MonoBehaviour
{
    private float timeRemaining = 120;

    private TMP_Text timerText;

    void Start()
    {
        timerText = GetComponent<TMP_Text>();
    }

    void FixedUpdate()
    {
        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0f)
        {
            FindFirstObjectByType<ScenesManager>().UpgradeScene();
            return;
        }

        int totalSeconds = Mathf.CeilToInt(timeRemaining);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        timerText.text = "TIME: " + minutes + ":" + seconds.ToString("00");
    }
}
