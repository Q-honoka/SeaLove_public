using UnityEngine;

public class ResultClickManager : MonoBehaviour
{
    [SerializeField] private AudioSource se;
    public void OnClickTitle()
    {
        se.Play();
        LoadSceneManager.Instance.LoadScene("TitleScene", 1f);
    }
}
