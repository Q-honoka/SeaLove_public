using UnityEngine;

public class TitleClickManager : MonoBehaviour
{
    [SerializeField] private TitleLocalManager titleLocalManager;
    public void OnClickStart()
    {
        //titleLocalManager.changingScene = true;
        LoadSceneManager.Instance.LoadScene("GameScene", 1);
    }

    public void OnClickSetting()
    {

    }

    public void OnClickQuit()
    {
        Application.Quit();
    }
}
