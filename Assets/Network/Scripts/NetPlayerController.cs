using Mirror;
using UnityEngine.SceneManagement;

public class NetPlayerController : NetworkBehaviour
{
    [SyncVar] public bool changeScene;
    [SyncVar] public string netLoadSceneName;
    [SyncVar] public float netInterval;

    [SyncVar] public int score;

    [SyncVar] public int playerId;

    private bool set;

    private void Awake()
    {
        if (isLocalPlayer)
            Init();
    }
    private void FixedUpdate()
    {
        if (set == false && isLocalPlayer)
        {
            //自分がホストなら
            if (isServer)
            {
                playerId = 1;
            }
            //クライアントなら
            else
            {
                playerId = 2;
            }
            Init();

            set = true;
        }
    }

    /// <summary>
    /// 初期化
    /// </summary>
    private void Init()
    {
        //タイトルシーンであればスコアを初期化
        if (SceneManager.GetActiveScene().name == "TitleScene")
        {
            this.transform.position = new UnityEngine.Vector3(0, -100, 0);
        }
        else if (SceneManager.GetActiveScene().name == "GameScene")
        {
            if (playerId == 1)
            {
                this.transform.position = new UnityEngine.Vector3(2, 1.5f, 0);
            }
            else
            {
                this.transform.position = new UnityEngine.Vector3(-2, 1.5f, 0);
            }
            this.transform.Find("Camera").gameObject.SetActive(true);
        }
        else if (SceneManager.GetActiveScene().name == "ResultScene")
        {
            this.transform.Find("Camera").gameObject.SetActive(false);
            this.transform.position = new UnityEngine.Vector3(0, -100, 0);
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
}