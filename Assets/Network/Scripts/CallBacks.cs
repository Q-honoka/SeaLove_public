using Mirror;

public class CallBacks : NetworkBehaviour
{
    public static CallBacks instatnce;

    public static bool server;
    public static bool client;

    private void Update()
    {
        if (isClientOnly)
        {
            client = true;
        }
    }

    public override void OnStopServer()
    {
        server = false;
    }

    /// <summary>
    /// このネットワーク上のホストであればtrue
    /// そうでなければfalseを返す
    /// </summary>
    public bool CheckHost()
    {
        if (isServer)
        {
            return true;
        }

        return false;
    }
}
