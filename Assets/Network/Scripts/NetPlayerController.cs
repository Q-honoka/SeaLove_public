using Mirror;
using UnityEngine;

public class NetPlayerController : NetworkBehaviour
{
    [SyncVar] public bool changeScene;
    [SyncVar] public string netLoadSceneName;
    [SyncVar] public float netInterval;

    [SyncVar] public int playerId;

    private void FixedUpdate()
    {
        if (isLocalPlayer)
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
}