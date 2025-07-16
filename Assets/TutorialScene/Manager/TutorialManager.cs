using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    [SerializeField] private AudioSource se;
    public void OnClickStart()
    {
        se.Play();
        LoadSceneManager.Instance.LoadScene("GameScene", 1f);
    }
}
