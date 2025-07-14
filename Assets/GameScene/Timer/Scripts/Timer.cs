using Mirror;
using UnityEngine;

public class Timer : MonoBehaviour
{
    public float timeRemaining = 180f; // 3分（180秒）
    private bool timerIsRunning = true;

    [SerializeField]

    void Update()
    {
        if (timerIsRunning == true)
        {
            if (timeRemaining > 0)
            {
                timeRemaining -= Time.deltaTime;
                UpdateTimerDisplay(timeRemaining);
                TimerGageController.Instance.SetTime(timeRemaining);
                BubbleController.Instance.SetTime(timeRemaining);
            }
            else if (CheckPlayerScore() == false)
            {
                //シーン遷移ではなく、ログで報告してくれます
                timeRemaining = 0;
                timerIsRunning = false;
                UpdateTimerDisplay(timeRemaining);
                LoadSceneManager.Instance.LoadScene("ResultScene", 1f);
                Debug.Log("タイマー終了！");
            }
        }
    }

    void UpdateTimerDisplay(float timeToDisplay)
    {
        timeToDisplay = Mathf.Max(0, timeToDisplay);
        int minutes = Mathf.FloorToInt(timeToDisplay / 60);
        int seconds = Mathf.FloorToInt(timeToDisplay % 60);
    }

    bool CheckPlayerScore()
    {
        int[] score = { 0, 0 };

        GameObject[] players;
        players = GameObject.FindGameObjectsWithTag("Player");
        for (int i = 0; i < players.Length; i++)
        {
            score[i] = players[i].GetComponent<NetPlayerController>().score;
        }
        if (score[0] == score[1])
            return true;

        return false;
    }
}
