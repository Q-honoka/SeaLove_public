using UnityEngine;

public class TitleButton : MonoBehaviour
{
    [SerializeField] private AudioSource se;

    // 引数で受け取ったシーン名に切り替える関数
    public void OnClickStart()
    {
        se.Play();
        ModeManager.staticMode = (int)ModeManager.GAMEMODE.CollaborationMode;
        LoadSceneManager.Instance.LoadScene("TutorialScene", 1f);
    }

    public void OnClickStartOfBattle()
    {
        se.Play();
        ModeManager.staticMode = (int)ModeManager.GAMEMODE.BattleMode;
        LoadSceneManager.Instance.LoadScene("TutorialScene", 1f);
    }

    // ゲーム終了ボタン用（実行中に終了する）
    public void QuitGame()
    {
        se.Play();
        Debug.Log("ゲームを終了します");
        Application.Quit();
    }
}
