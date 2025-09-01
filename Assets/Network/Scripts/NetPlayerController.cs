using Mirror;
using UnityEngine.SceneManagement;
using UnityEngine;

public class NetPlayerController : NetworkBehaviour
{
    [SyncVar] public bool ready;

    [Space]

    [SyncVar] public bool changeScene;
    [SyncVar] public string netLoadSceneName;
    [SyncVar] public float netInterval;

    [SyncVar] public int score;

    [SyncVar] public int playerId;

    private bool set;

    /// <summary>
    /// クライアント接続時に呼ばれる
    /// </summary>

    public override void OnStartClient()
    {
        Debug.Log("StartClient");
    }

    private void Start()
    {
        //ジョイコン接続を切る
        if (isLocalPlayer == false)
        {
            GetComponent<JoyconManager>().enabled = false;
            GetComponent<PlayerController>().enabled = false;
            GetComponent<DebugPlayerController>().enabled = false;
            GetComponent<PlayerEffectController>().enabled = false;
            GetComponent<PlayerCameraController>().enabled = false;
            GetComponent<PlayerCollisionController>().enabled = false;
        }
    }

    private void FixedUpdate()
    {
        if (set == false && isLocalPlayer)
        {
            //自分がホストなら
            if (isServer)
            {
                SvrSetPlayerId();
            }
            //クライアントなら
            else
            {
                CmdSetPlayerId();
            }

            GetComponent<PlayerController>().ApplySetting();

            Init();

            set = true;
        }
    }

    [Server]
    private void SvrSetPlayerId()
    {
        playerId = 1;
    }    

    [Command]
    private void CmdSetPlayerId()
    {
        playerId = 2;
    }

    /// <summary>
    /// 初期化
    /// </summary>
    private void Init()
    {
        //タイトルシーンであればスコアを初期化
        if (SceneManager.GetActiveScene().name == "TitleScene")
        {
            this.transform.position = new Vector3(0, -100, 0);
        }
        else if (SceneManager.GetActiveScene().name == "TutorialScene")
        {
            if (playerId == 1)
            {
                this.transform.position = new Vector3(-0.8f, -2.25f, 0);
            }
            else
            {
                this.transform.position = new Vector3(-0.8f, -2.25f, 1.5f);
                this.transform.rotation = Quaternion.Euler(0, 180, 0);
            }
        }
        else if (SceneManager.GetActiveScene().name == "GameScene")
        {
            if (playerId == 1)
            {
                this.transform.position = new Vector3(2, 1.5f, 0);
            }
            else
            {
                this.transform.position = new Vector3(-2, 1.5f, 0);
            }
            this.transform.Find("Camera").gameObject.SetActive(true);
        }
        else if (SceneManager.GetActiveScene().name == "ResultScene")
        {
            this.transform.Find("Camera").gameObject.SetActive(false);
            this.transform.position = new Vector3(0, -100, 0);
        }
    }

    /// <summary>
    /// 自分がホストであればサーバーにシーン変更を送信する
    /// </summary>
    public void HostChangeScene(string sceneName, float interval)
    {
        if (isLocalPlayer)
        {
            changeScene = true;
            netLoadSceneName = sceneName;
            netInterval = interval;
        }
    }

    /// <summary>
    /// スコアを１増やす
    /// </summary>
    public void AddGem()
    {
        //自分がクライアントであれば専用関数へ飛ぶ
        if (playerId == 2)
        {
            ClientAddGem();
            return;
        }
        if (isLocalPlayer)
            score++;
    }

    [Command]
    private void ClientAddGem()
    {
        score++;
    }

    public void Ready()
    {
        if (playerId == 1)
            ready = true;
        else if(playerId == 2)
            CmdReady();
    }

    [Command]
    private void CmdReady()
    {
        ready = true;
    }
}