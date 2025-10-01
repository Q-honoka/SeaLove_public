using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScoreController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textMesh;
    private ModeManager modeManager;
    private static int totalScore;

    public static int myScore;
    public static int otherScore;

    private void Start()
    {
        modeManager = GetComponent<ModeManager>();
        if (SceneManager.GetActiveScene().name == "ResultScene")
        {
            textMesh.text = $"Total:{totalScore}";
        }
    }
    void FixedUpdate()
    {
        if (SceneManager.GetActiveScene().name == "GameScene")
        {
            if (modeManager.mode == (int)ModeManager.GAMEMODE.CollaborationMode)
                totalScore = GetTotalScore();
            else if(modeManager.mode == (int)ModeManager.GAMEMODE.BattleMode)
            {
                myScore = GetMyScore();
                otherScore = GetOtherScore();
            }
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

    int GetMyScore()
    {
        int score = 0;

        GameObject[] players;
        players = GameObject.FindGameObjectsWithTag("Player");
        for (int i = 0; i < players.Length; i++)
        {
            if (players[i].GetComponent<NetPlayerController>().isLocalPlayer == true)
                score = players[i].GetComponent<NetPlayerController>().score;
        }

        return score;
    }

    int GetOtherScore()
    {
        int score = 0;

        GameObject[] players;
        players = GameObject.FindGameObjectsWithTag("Player");
        for (int i = 0; i < players.Length; i++)
        {
            if (players[i].GetComponent<NetPlayerController>().isLocalPlayer == false)
                score = players[i].GetComponent<NetPlayerController>().score;
        }

        return score;
    }
}
