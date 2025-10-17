using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScoreController : MonoBehaviour
{
    [SerializeField] private GameObject level1;
    [SerializeField] private GameObject level2;
    [SerializeField] private GameObject level3;

    [Space]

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
            level1.SetActive(false);
            level2.SetActive(false);
            level3.SetActive(false);
            if (100 <= totalScore)
            {
                level3.SetActive(true);
            }
            else if(50 <= totalScore)
            {
                level2.SetActive(true);
            }
            else
            {
                level1.SetActive(true);
            }
            textMesh.text = $"Total:{totalScore}";
        }
    }
    void FixedUpdate()
    {
        if (SceneManager.GetActiveScene().name == "GameScene")
        {
            if (modeManager.mode == (int)ModeManager.GAMEMODE.CollaborationMode)
            {
                totalScore = GetTotalScore();
            }
            else if (modeManager.mode == (int)ModeManager.GAMEMODE.BattleMode)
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
