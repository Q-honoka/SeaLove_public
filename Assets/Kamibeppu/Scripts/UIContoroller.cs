using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIContoroller : MonoBehaviour
{
    public enum BUTTON_DIR
    {
        HORIZONTAL = 0,     // 水平方向
        VERTICAL = 1,       // 垂直方向
    }

    [SerializeField, Header("シーン内にあるボタン")]
    private Button[] buttons;
    [SerializeField, Header("ボタンの配置方向")]
    private BUTTON_DIR buttonDir;
    [SerializeField, Header("再入力までのクール時間")]
    private float inputCooldown = 0.3f;

    private List<Joycon> joycons;
    private Joycon joyconL;
    private Joycon joyconR;
    public float[] stickL;                  // 左スティックの値
    private float stickThreshold = 0.8f;    // しきい値
    private int selectButtonIndex;          // 選択中のボタン
    private float lastInputTime;            // 最後に入力された時間

    void Start()
    {
        // joyconの取得
        joycons = JoyconManager.Instance.j;
        if (joycons == null || joycons.Count <= 0)
        {
            Debug.Log("joyconが取得できない");
            return;
        }
        joyconL = joycons.Find(j => j.isLeft);
        joyconR = joycons.Find(j => !j.isLeft);

        // 変数初期化
        selectButtonIndex = 0;
        buttons[selectButtonIndex].Select();

    }

    void Update()
    {
        if(joyconL == null || joyconR == null)
        {
            Debug.Log("接続されていない");
            return;
        }

        // スティックの傾きを取得
        stickL = joyconL.GetStick();

        // ボタン選択
        StickInput();

        // Aボタンが押されたらそのボタンの処理を実行
        if(joyconR.GetButtonDown(Joycon.Button.DPAD_RIGHT))
        {
            Debug.Log(buttons[selectButtonIndex] + " でAボタンが押された");
            buttons[selectButtonIndex].onClick.Invoke();
        }

        // Bボタンが押されたら
        if (joyconR.GetButtonDown(Joycon.Button.DPAD_DOWN))
        {
            PushBAction();
        }
    }

    private void StickInput()
    {
        // ボタンが１つしかないなら処理をしない
        if (buttons.Length <= 1) return;

        // 最後に入力されてからの時間がクールタイム未満だったら処理をしない
        if (Time.time - lastInputTime < inputCooldown) return;

        // スティックでボタン選択
        if (stickL[(int)buttonDir] > stickThreshold)
        {
            selectButtonIndex++;
            lastInputTime = Time.time;
        }
        else if (stickL[(int)buttonDir] < -stickThreshold)
        {
            selectButtonIndex--;
            lastInputTime = Time.time;
        }

        // ボタンの選択処理
        selectButtonIndex = Mathf.Clamp(selectButtonIndex, 0, buttons.Length - 1);
        buttons[selectButtonIndex].Select();
    }

    /// <summary>
    /// Bボタンが押されたときの処理
    /// </summary>
    private void PushBAction()
    {
        Debug.Log("キャンセル処理");
    }
}
