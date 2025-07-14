using UnityEngine;

public class TitleButton : MonoBehaviour
{
    // 引数で受け取ったシーン名に切り替える関数
    public void OnClickStart()
    {
        ModeManager.staticMode = (int)ModeManager.GAMEMODE.collaborationMode;
        LoadSceneManager.Instance.LoadScene("TutorialScene", 1f);
    }

    public void OnClickStartOfBattle()
    {
        ModeManager.staticMode = (int)ModeManager.GAMEMODE.BattleMode;
        LoadSceneManager.Instance.LoadScene("TutorialScene", 1f);
    }

    // ゲーム終了ボタン用（実行中に終了する）
    public void QuitGame()
    {
        Debug.Log("ゲームを終了します");
        Application.Quit();
    }
}
