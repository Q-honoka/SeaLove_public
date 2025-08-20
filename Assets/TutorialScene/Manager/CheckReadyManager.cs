using UnityEngine;

public class CheckReadyManager : MonoBehaviour
{
    bool loadScene;

    void FixedUpdate()
    {
        if (CheckReady() == true && loadScene == false)
        {
            LoadSceneManager.Instance.LoadScene("GameScene", 1f);
            loadScene = true;
        }
    }

    bool CheckReady()
    {
        int count = 0;

        GameObject[] plyaers;
        plyaers = GameObject.FindGameObjectsWithTag("Player");
        for(int i = 0;i < plyaers.Length;i++)
        {
            if (plyaers[i].GetComponent<NetPlayerController>().ready == true)
                count++;

            if (2 <= count)
                return true;
        }

        return false;
    }
}
