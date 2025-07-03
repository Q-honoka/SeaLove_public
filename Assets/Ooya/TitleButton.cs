using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TitleButton : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // 引数で受け取ったシーン名に切り替える関数
    public void ChangeScene(string sceneName)
    {
        Debug.Log("シーンの移動をする呼び込み");
        //SceneManager.LoadScene(sceneName);
    }

    // ゲーム終了ボタン用（実行中に終了する）
    public void QuitGame()
    {
        Debug.Log("ゲームを終了します");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif

    }
}
