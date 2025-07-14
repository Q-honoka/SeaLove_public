using UnityEngine;

public class ResultClickManager : MonoBehaviour
{
    public void OnClickTitle()
    {
        LoadSceneManager.Instance.LoadScene("TitleScene", 1f);
    }
}
