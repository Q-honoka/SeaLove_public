using System.Collections;
using Mirror;
using UnityEngine;

public class ResultManager : NetworkBehaviour
{
    [SerializeField] private AudioSource bgmWin;
    [SerializeField] private AudioSource bgmLose;

    private ModeManager modeManager;
    private void Start()
    {
        modeManager = GetComponent<ModeManager>();
        StartCoroutine(ModeDispInit());
    }

    IEnumerator ModeDispInit()
    {
        int mode = 0;
        do
        {
            if (isServer == true)
                mode = ModeManager.staticMode;
            else
                mode = modeManager.mode;

            if (mode == (int)ModeManager.GAMEMODE.collaborationMode)
            {
                GameObject.Find("Collabo").gameObject.SetActive(true);
                GameObject.Find("Battle").gameObject.SetActive(false);
                bgmWin.Play();
            }
            else if (mode == (int)ModeManager.GAMEMODE.BattleMode)
            {
                GameObject.Find("Collabo").gameObject.SetActive(false);
                GameObject battleOb = GameObject.Find("Battle").gameObject;

                battleOb.SetActive(true);

                if (ScoreController.otherScore < ScoreController.myScore)
                {
                    battleOb.transform.Find("Win").gameObject.SetActive(true);
                    battleOb.transform.Find("Lose").gameObject.SetActive(false);

                    StartCoroutine(SetSkin(battleOb.transform.Find("Win").gameObject));
                    bgmWin.Play();
                }
                else
                {
                    battleOb.transform.Find("Win").gameObject.SetActive(false);
                    battleOb.transform.Find("Lose").gameObject.SetActive(true);

                    StartCoroutine(SetSkin(battleOb.transform.Find("Lose").gameObject));
                    bgmLose.Play();
                }
            }
            else
            {
                GameObject.Find("Collabo").gameObject.SetActive(false);
                GameObject.Find("Battle").gameObject.SetActive(false);
            }

            yield return null;

        } while (mode == (int)ModeManager.GAMEMODE.None);

        yield return null;
    }

    /// <summary>
    /// 指定した親オブジェクト内にあるスキンを設定する(seaまたはlove)
    /// </summary>
    IEnumerator SetSkin(GameObject parentOb)
    {
        int id = 0;

        do
        {
            GameObject[] players;
            players = GameObject.FindGameObjectsWithTag("Player");
            for (int i = 0; i < players.Length; i++)
            {
                if (players[i].GetComponent<NetPlayerController>().isLocalPlayer == true)
                    id = players[i].GetComponent<NetPlayerController>().playerId;
            }

            yield return null;
        } while (id == 0);

        GameObject myPlayer = parentOb.transform.Find("MyPlayer").gameObject;
        GameObject multiPlayer = parentOb.transform.Find("MultiPlayer").gameObject;

        //idに応じてスキンを変える
        if (id == 1)
        {
            myPlayer.transform.Find("LoveSkin").gameObject.SetActive(true);
            myPlayer.transform.Find("SeaSkin").gameObject.SetActive(false);

            multiPlayer.transform.Find("LoveSkin").gameObject.SetActive(false);
            multiPlayer.transform.Find("SeaSkin").gameObject.SetActive(true);
        }
        else if (id == 2)
        {
            myPlayer.transform.Find("LoveSkin").gameObject.SetActive(false);
            myPlayer.transform.Find("SeaSkin").gameObject.SetActive(true);

            multiPlayer.transform.Find("LoveSkin").gameObject.SetActive(true);
            multiPlayer.transform.Find("SeaSkin").gameObject.SetActive(false);
        }
        else
        {
            myPlayer.transform.Find("LoveSkin").gameObject.SetActive(false);
            myPlayer.transform.Find("SeaSkin").gameObject.SetActive(false);

            multiPlayer.transform.Find("LoveSkin").gameObject.SetActive(false);
            multiPlayer.transform.Find("SeaSkin").gameObject.SetActive(false);
        }

        yield return null;
    }
}
