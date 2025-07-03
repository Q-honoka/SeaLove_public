using System.Collections;
using Mirror;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadSceneManager : SingletonMonoBehaviour<LoadSceneManager>
{
    //フェイドイン宣言
    [Header("FadeIn Functions")]
    [SerializeField] private bool fadeIn;

    [SerializeField] private float intervalOfIn;

    //フェイドアウト宣言
    [Space, Header("FadeOut Functions")]
    [SerializeField] private bool fadeOut;

    //ネットワーク系宣言
    private GameObject hostPlayer;
    private NetPlayerController netPlayerController;
    private NetworkManager netManager;
    private CallBacks callBack;

    private Image img;
    private Slider sl;

    float intervalOfOut;
    float t;

    string loadSceneName;

    //animation系宣言
    bool fadeInAnimation;
    bool fadeOutAnimation;
    bool fadeOutInit;

    private void Start()
    {
        //エラーログ
        if (!GameObject.Find("Canvas"))
            Debug.LogError("ヒエラルキーにCanvasを追加してください。");

        //コンポーネント取得
        img = GetComponent<Image>();
        sl = GetComponent<Slider>();

        //フェイドインのアニメーションに移動
        if (fadeIn == true)
            FadeInAnimation(intervalOfIn);

        netManager = GameObject.Find("NetworkManager").GetComponent<NetworkManager>();
        callBack = GameObject.Find("NetworkManager").transform.Find("CallBack").GetComponent<CallBacks>();
    }

    private void Update()
    {
        //ホストのプレイヤーオブジェクトが入れられていなかったら
        if (hostPlayer == null)
        {
            hostPlayer = GetHostPlayer();
            if (hostPlayer != null)
                netPlayerController = hostPlayer.GetComponent<NetPlayerController>();
        }
        //ホストのchangeSceneがtureなら
        else if (netPlayerController.changeScene == true && fadeOutAnimation == false && callBack.CheckHost() == false)
        {
            loadSceneName = netPlayerController.netLoadSceneName;
            intervalOfOut = netPlayerController.netInterval;
            fadeOutAnimation = true;
        }

        //フェイドインのアニメーションに移行
        if (fadeInAnimation == true)
        {
            t += Time.deltaTime;
            FadeInAnimation(intervalOfIn);
        }
        //フェイドアウトのアニメーションに移行
        else if (fadeOutAnimation == true)
        {
            t += Time.deltaTime;
            FadeOutAnimation(intervalOfOut);
        }
        //シーン遷移
        else if (loadSceneName != null)
        {
            this.transform.Find("LoadPanel").gameObject.SetActive(true);

            StartCoroutine(LoadData());

            loadSceneName = null;
        }
    }

    private GameObject GetHostPlayer()
    {
        GameObject[] player;
        player = GameObject.FindGameObjectsWithTag("Player");
        for (int i = 0; i < player.Length; i++)
        {
            if (player[i].GetComponent<NetPlayerController>().playerId == 1)
                return player[i];
        }
        return null;
    }

    /// <summary>
    ///フェイドインの処理とアニメーションをする
    /// </summary>
    private void FadeInAnimation(float interval)
    {
        //フェイドインの初期化
        if (fadeInAnimation == false)
        {
            SetParent("Canvas");
            img.color = new Color(0, 0, 0, 1);
            this.transform.localScale = new Vector3(1, 1, 1);
            fadeInAnimation = true;
            t = 0;
        }

        img.color = new Color(0, 0, 0, 1 - (1 * (t / interval)));

        if (interval < t)
        {
            SetParent(null);
            this.transform.localScale = Vector3.zero;
            fadeInAnimation = false;
            t = 0;
        }
    }

    /// <summary>
    /// フェイドアウトの処理とアニメーションをする
    /// </summary>
    private void FadeOutAnimation(float interval)
    {
        //フェイドインの初期化
        if (fadeOutInit == false)
        {
            SetParent("Canvas");
            img.color = new Color(0, 0, 0, 0);
            this.transform.localScale = new Vector3(1, 1, 1);
            fadeOutInit = true;
        }

        img.color = new Color(0, 0, 0, 1f * (t / interval));

        if (interval < t)
        {
            fadeOutAnimation = false;
            fadeOutInit = false;
            t = 0;
        }
    }

    /// <summary>
    /// ロード状況をスライダーに反映しつつシーン遷移する
    /// </summary>
    IEnumerator LoadData()
    {
        AsyncOperation asyncOpe;

        asyncOpe = SceneManager.LoadSceneAsync(loadSceneName);

        //読み込みが終わるまでスライダーにロード状況を反映する
        while (!asyncOpe.isDone && asyncOpe.progress < 0.9f)
        {
            float progressValue = Mathf.Clamp01(asyncOpe.progress / 0.9f);
            sl.value = progressValue;
        }

        netManager.ServerChangeScene(loadSceneName);

        yield return null;
    }

    /// <summary>
    /// 親オブジェクトをセットする
    /// </summary>
    private void SetParent(string parentName)
    {
        //parentNameがnullだったら自分を子オブジェクトから外す
        if (parentName == null)
        {
            if (this.transform.parent != null)
                this.transform.parent = null;
        }
        else
        {
            if (this.transform.parent != null)
                this.transform.parent = null;

            this.transform.parent = GameObject.Find(parentName).transform;
            this.transform.localPosition = Vector3.zero;
        }
    }

    /// <summary>
    /// 入力された名前のシーンへロード画面を挟んで移動します
    /// なおこの関数を使う際はCanvasを用意しておいてください
    /// </summary>
    /// <param name="sceneName">ロードしたいシーンの名前</param>
    public void LoadScene(string sceneName, float interval)
    {
        //自分がホストなら実行する
        if (callBack.CheckHost() == true)
        {
            loadSceneName = sceneName;
            intervalOfOut = interval;

            hostPlayer.GetComponent<NetPlayerController>().HostChangeScene(sceneName, interval);
            //フェイドアウトがオンになっていたらフェイドアウトアニメーションに映るようにする
            if (fadeOut == true)
                fadeOutAnimation = true;
        }
    }
}
