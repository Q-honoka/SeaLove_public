using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScoreController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textMesh;
    private static int totalScore;

    private void Start()
    {
        if(SceneManager.GetActiveScene().name == "ResultScene")
        {
            textMesh.text = $"Total:{totalScore}";
        }
    }
    void FixedUpdate()
    {
        if (SceneManager.GetActiveScene().name == "GameScene")
        {
            totalScore = GetTotalScore();
        }
    }

    /// <summary>
    /// プレイヤーのスコアを合計で算出する
    /// </summary>
    int GetTotalScore()
    {
        int score = 0;

        GameObject[] players;
        players = GameObject.FindGameObjectsWithTag("Player");
        for (int i = 0; i < players.Length; i++)
        {
            score += players[i].GetComponent<NetPlayerController>().score;
        }

        return score;
    }
}
