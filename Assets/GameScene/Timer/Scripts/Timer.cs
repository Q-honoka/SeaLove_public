using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    [SerializeField] private float timeRemaining = 300f; // 5分（300秒）
    [SerializeField] private TextMeshProUGUI timerText;
    private bool timerIsRunning = true;

    void Update()
    {
        if (timerIsRunning)
        {
            if (0 < timeRemaining)
            {
                timeRemaining -= GameManager.Instance.myDeltaTime;
                UpdateTimerDisplay(timeRemaining);
                TimerGageController.Instance.SetTime(timeRemaining);
            }
            else
            {
                timeRemaining = 0;
                timerIsRunning = false;
                UpdateTimerDisplay(timeRemaining);
                LoadSceneManager.Instance.LoadScene("ResultScene", 1);
                Debug.Log("タイマー終了！");
            }
        }
    }

    void UpdateTimerDisplay(float timeToDisplay)
    {
        timeToDisplay = Mathf.Max(0, timeToDisplay);
        int minutes = Mathf.FloorToInt(timeToDisplay / 60);
        int seconds = Mathf.FloorToInt(timeToDisplay % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}
