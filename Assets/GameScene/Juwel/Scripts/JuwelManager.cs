using UnityEngine;
using TMPro;

public class JuwelManager : MonoBehaviour
{
    public static JuwelManager instance;

    [SerializeField] private TextMeshProUGUI gemText;
    [SerializeField] private TextMeshProUGUI gemText2;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        UpdateUI();
    }

    private void FixedUpdate()
    {
        if (TimerGageController.Instance.LastMinite() == true)
        {
            gemText.text = "?";
            gemText2.text = "";
        }
        else
            UpdateUI();
    }

    void UpdateUI()
    {
        int scoreOver = 0;
        int scoreUnder = 0;

        GameObject[] players;
        players = GameObject.FindGameObjectsWithTag("Player");
        for (int i = 0; i < players.Length; i++)
        {
            if (players[i].GetComponent<NetPlayerController>().isLocalPlayer == true)
            {
                scoreOver = players[i].GetComponent<NetPlayerController>().score / 10;
                scoreUnder = players[i].GetComponent<NetPlayerController>().score % 10;
                gemText.text = $"Å~{scoreOver}";
                gemText2.text = $"{scoreUnder}";
            }
        }
    }
}
