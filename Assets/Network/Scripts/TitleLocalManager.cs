using UnityEngine;
using Mirror;
using System.Net;
using System.Collections;

public class TitleLocalManager : MonoBehaviour
{
    private GameObject loadPanel;

    private NetworkManager netManager;
    private TelepathyTransport transport;

    [SerializeField] private ushort port;

    [HideInInspector] public bool changingScene;

    int[] ipAdress = new int[4];

    private bool serching;

    //void Awake()
    //{
    //    loadPanel = this.transform.Find("LoadPanel").gameObject;
    //    loadPanel.SetActive(true);

    //    netManager = GetComponent<NetworkManager>();
    //    transport = GetComponent<TelepathyTransport>();

    //    ipAdress = GetIpAdress();
    //    Debug.Log($"{ipAdress[0]}.{ipAdress[1]}.{ipAdress[2]}.{ipAdress[3]}");

    //    transport.Port = port;

    //    serching = true;
    //    StartCoroutine(SearchRoom());
    //}

    private void FixedUpdate()
    {
        //プレイヤーが２人いるかどうか(接続されているかどうか)
        //if (GetPlayerCount() == 2)
        //{
        //    loadPanel.SetActive(false);
        //    serching = false;
        //}
        //else if(serching == false && changingScene == false)
        //{
        //    loadPanel.SetActive(true);
        //    StartCoroutine(SearchRoom());
        //    serching = true;
        //}
    }

    /// <summary>
    /// 自分のpcのipアドレスを取得する
    /// </summary>
    int[] GetIpAdress()
    {
        int[] adress = new int[4];

        var host = Dns.GetHostEntry(Dns.GetHostName());
        //自分のipアドレスを取得
        foreach (var ip in host.AddressList)
        {
            if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
            {
                adress = SetIP(ip);

                break;
            }
        }

        return adress;
    }

    /// <summary>
    /// 取得したipアドレスを各レーンごとに設定
    /// </summary>
    int[] SetIP(IPAddress ip)
    {
        int[] adress = new int[4];
        for (int i = 0; i < 4; i++)
        {
            for (int[] num = new int[4]; num[i] <= 255; num[i]++)
            {
                //最後のレーンだけ後ろから読み取る
                if (i < 3 && ip.MapToIPv4().ToString().StartsWith(GetIPString(i, adress, num[i])))
                {
                    adress[i] = num[i];
                    break;
                }
                else if (i == 3 && ip.MapToIPv4().ToString().EndsWith($".{num[i]}"))
                {
                    adress[i] = num[i];
                    break;
                }
            }
        }

        return adress;
    }

    /// <summary>
    /// ipのstring確認
    /// </summary>
    string GetIPString(int count, int[] adress, int num)
    {
        string ipString = $"{num}";

        if (count < 3)
            ipString = ipString + ".";

        for (int i = count - 1; 0 <= i; i--)
        {
            ipString = $"{adress[i]}." + ipString;
        }

        return ipString;
    }

    /// <summary>
    /// ルーム内に人が自分しかいない場合
    /// 再度ルームを探す
    /// </summary>
    IEnumerator ReserchRoom()
    {
        //ランダムでintervalを決める
        float interval = 0;
        //ホストとして待つかどうか
        if (Random.Range(0, 2) == 0)
            interval = 8;

        //処理をinterval秒止める
        yield return new WaitForSeconds(interval);

        if (GetPlayerCount() < 2)
        {
            while (CallBacks.server == true)
            {
                netManager.StopHost();
                netManager.StopServer();

                yield return null;
            }
            StartCoroutine(SearchRoom());
        }

        yield return null;
    }

    /// <summary>
    /// ルームを検索してあったらtrueを返す
    /// またその部屋の人数が最大人数に達していたらfalseを返す
    /// </summary>
    IEnumerator SearchRoom()
    {
        //ipアドレスの４レーン目を-10してそこから調べる
        int ipAdress4 = (ipAdress[3] / 10) * 10 - 10;
        if (ipAdress4 < 0) ipAdress4 = 0;

        //特定の範囲のアドレスを調べて部屋があったら入る
        for (; GetPlayerCount() < 2 &&
             CallBacks.server == false &&
             CallBacks.client == false &&
             ipAdress4 < ipAdress[3] + 30; ipAdress4++)
        {
            if (GetPlayerCount() < 2)
                netManager.StopClient();

            yield return null;//1フレーム空ける

            if (GetPlayerCount() < 2)
            {
                netManager.networkAddress = $"{ipAdress[0]}.{ipAdress[1]}.{ipAdress[2]}.{ipAdress4}";
                netManager.StartClient();
            }

            yield return new WaitForSeconds(0.075f);
        }

        yield return null;

        //部屋が見つかったら
        if (GetPlayerCount() == 2)
        {
            Debug.Log("ルームが見つかりました:" + ipAdress4);
        }
        //見つからなかったら部屋を作る
        else
        {
            Debug.Log("ルームが見つかりませんでした");
            netManager.StopClient();
            CreateRoom();

            StartCoroutine(ReserchRoom());
        }

        yield return null;
    }

    /// <summary>
    /// 部屋を作る
    /// </summary>
    void CreateRoom()
    {
        netManager.networkAddress = $"{ipAdress[0]}.{ipAdress[1]}.{ipAdress[2]}.{ipAdress[3]}";
        netManager.StartHost();
        CallBacks.server = true;

        Debug.Log("ルームを作成しました");
    }

    /// <summary>
    /// プレイヤーの人数を取得
    /// </summary>
    int GetPlayerCount()
    {
        GameObject[] playerObject;
        playerObject = GameObject.FindGameObjectsWithTag("Player");
        return playerObject.Length;
    }
}
