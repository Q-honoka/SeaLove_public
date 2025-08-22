using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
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
    [SerializeField, Header("ボタンの長押し時間")]
    private float longPressButtonTime = 3f;
    [SerializeField, Header("入力開始までの時間")]
    private float startInputTime = 0.3f;

    private List<Joycon> joycons;
    private Joycon joyconL;
    private Joycon joyconR;
    public float[] stickL;                  // 左スティックの値
    private float stickThreshold = 0.8f;    // しきい値
    private int preSelectButtonIndex;       // １つ前に選択されたボタン
    private int selectButtonIndex;          // 選択中のボタン
    private float lastInputTime;            // 最後に入力された時間
    private bool pressAButton;               // Aボタンを押したらtrue
    private bool isSinglePress;             // 長押しか否か
    private float longPressTimer;           // 長押しの経過時間
    private float timer;        // 経過時間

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

        //foreach(Joycon jc in joycons)
        //{
        //    if (jc.isLeft) joyconL = jc;
        //    else joyconR = jc;
        //}

        // 変数初期化
        preSelectButtonIndex = 0;
        selectButtonIndex = 0;
        buttons[selectButtonIndex].Select();
        pressAButton = false;
        longPressTimer = 0;

        // チュートリアルシーンだったら長押しのフラグをたてる
        if (SceneManager.GetActiveScene().name == "TutorialScene")
        {
            isSinglePress = false;
        }
        else
        {
            isSinglePress = true;
        }
    }

    void Update()
    {
        //// 入力開始時間まで入力できない
        //timer += Time.deltaTime;
        //if (timer < startInputTime)
        //    return;

        if(joyconL == null || joyconR == null)
        {
            Debug.Log("接続されていない");
            return;
        }

        // スティックの傾きを取得
        stickL = joyconL.GetStick();

        // ボタン選択
        StickInput();

        if(isSinglePress)
        {
            SinglePress();  // 単押し
        }
        else
        {
            LongPress();    // 長押し
        }

        // Bボタンが押されたら
        if (joyconR.GetButtonDown(Joycon.Button.DPAD_DOWN))
        {
            PushBAction();
        }
    }

    /// <summary>
    /// スティックの値取得
    /// </summary>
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

        //// ボタンの選択処理(直前に選択していたインデックスと異なる場合、更新処理をする)
        //if(preSelectButtonIndex != selectButtonIndex)
        //{
        //    selectButtonIndex = Mathf.Clamp(selectButtonIndex, 0, buttons.Length - 1);
        //    buttons[selectButtonIndex].Select();
        //    preSelectButtonIndex = selectButtonIndex;
        //}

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

    /// <summary>
    /// Aボタンの単押し処理
    /// </summary>
    private void SinglePress()
    {
        // Aボタンが押されたらそのボタンの処理を実行
        if (joyconR.GetButtonDown(Joycon.Button.DPAD_RIGHT))
        {
            Debug.Log(buttons[selectButtonIndex] + " でAボタンが押された");
            buttons[selectButtonIndex].onClick.Invoke();
        }
    }

    /// <summary>
    /// Aボタンの長押し処理
    /// </summary>
    private void LongPress()
    {
        // ボタン押下で計測開始。離されたら計測終了
        if (joyconR.GetButtonDown(Joycon.Button.DPAD_RIGHT))
        {
            pressAButton = true;
        }
        if (joyconR.GetButtonUp(Joycon.Button.DPAD_RIGHT))
        {
            pressAButton = false;
        }

        // 押されている間、経過時間を取得
        if (pressAButton)
        {
            longPressTimer += Time.deltaTime;
        }
        else
        {
            longPressTimer = 0;
        }

        // 長押しの時間が規定時間を経過したら
        if (longPressTimer > longPressButtonTime)
        {
            buttons[selectButtonIndex].onClick.Invoke();
            longPressTimer = 0;
        }
    }
}
