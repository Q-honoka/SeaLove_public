using System.Collections;
using System.Collections.Generic;
using Mirror;
using Mirror.Discovery;
using UnityEngine;

public class LocalConnecter : MonoBehaviour
{
    readonly Dictionary<long, ServerResponse> discoveredServers = new Dictionary<long, ServerResponse>();

    private NetworkDiscovery netDiscovery;

    private GameObject loadPanel;
    private GameObject button;

    private static bool connectedServer;

    private void Start()
    {
        netDiscovery = GetComponent<NetworkDiscovery>();

        if (connectedServer == false)
        {
            loadPanel = this.transform.Find("NetCanvas").Find("LoadPanel").gameObject;
            button = this.transform.Find("NetCanvas").Find("Button").gameObject;
            loadPanel.SetActive(true);
            button.SetActive(true);
        }
    }

    public void OnClickHost()
    {
        discoveredServers.Clear();
        NetworkManager.singleton.StartHost();
        netDiscovery.AdvertiseServer();
        button.SetActive(false);

        StartCoroutine(LoadPanelPro());
    }

    public void OnClickClient()
    {
        discoveredServers.Clear();
        netDiscovery.StartDiscovery();
        button.SetActive(false);

        StartCoroutine(LoadPanelPro());
    }

    IEnumerator LoadPanelPro()
    {
        while (SetLoadPanel() == false) 
            yield return null;

        yield return null;
    }

    bool SetLoadPanel()
    {
        if (GetPlayerCount() == 2)
        {
            loadPanel.SetActive(false);
            connectedServer = true;

            return true;
        }

        return false;
    }

    int GetPlayerCount()
    {
        GameObject[] players;
        players = GameObject.FindGameObjectsWithTag("Player");

        return players.Length;
    }

    public void OnFoundServer(ServerResponse info)
    {
        netDiscovery.StopDiscovery();
        NetworkManager.singleton.StartClient(info.uri);

        SetLoadPanel();
    }
}
