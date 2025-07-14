using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    public void OnClickStart()
    {
        LoadSceneManager.Instance.LoadScene("GameScene", 1f);
    }
}
