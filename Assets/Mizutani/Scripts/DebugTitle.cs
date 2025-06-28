using UnityEngine;

public class DebugTitle : MonoBehaviour
{
    public void OnClickStart()
    {
        LoadSceneManager.Instance.LoadScene("GameScene", 1f);
    }
}
