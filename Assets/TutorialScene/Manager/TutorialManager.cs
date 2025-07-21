using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    [SerializeField] private AudioSource se;

    [SerializeField] private GameObject collaboPanel;
    [SerializeField] private GameObject battlePanel;

    private void Start()
    {
        if(ModeManager.staticMode == (int)ModeManager.GAMEMODE.BattleMode)
        {
            collaboPanel.SetActive(false);
            battlePanel.SetActive(true);
        }
    }

    public void OnClickStart()
    {
        se.Play();
        LoadSceneManager.Instance.LoadScene("GameScene", 1f);
    }
}
