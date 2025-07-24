using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    [SerializeField] private CallBacks callBack;

    [Space]

    [SerializeField] private AudioSource se;

    [SerializeField] private GameObject collaboPanel;
    [SerializeField] private GameObject battlePanel;

    private CheckReadyManager checkReady;

    private void Start()
    {
        checkReady = GetComponent<CheckReadyManager>();
        if (ModeManager.staticMode == (int)ModeManager.GAMEMODE.BattleMode)
        {
            collaboPanel.SetActive(false);
            battlePanel.SetActive(true);
        }
    }

    public void OnClickStart()
    {
        se.Play();

        GameObject[] players;
        players = GameObject.FindGameObjectsWithTag("Player");
        for(int i = 0;i < players.Length; i++)
        {
            if (players[i].GetComponent<NetPlayerController>().isLocalPlayer == true)
                players[i].GetComponent<NetPlayerController>().Ready();
        }
    }
}
