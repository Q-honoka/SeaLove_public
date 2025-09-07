using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DebugUIController : MonoBehaviour
{
    public GameObject initSelectButton; // 初期選択ボタン
    public GameObject settingsMenu;     // 設定画面

    public GameObject selectedOb;       // 選択されているオブジェクト
    private GameObject initSelectSettingOb;    // 最初に選択されているオブジェクト
    private float moveCoolTime = 1f;   // 操作可能になるまでのクールタイム
    private float moveTime = 0f;
    private bool isHold = false;            // 長押しかどうか
    private float buttonHoldTime = 0f;      // 長押し時間
    private float buttonHoldThreashould = 1f;   // 決定までに必要な時間
    private float inputTimer = 0f;
    private float inputDelay = 1f;   // 入力可能になるまでの時間
    private float inputStartTime = 0f;
    private float delta = 0f;
    private Animator anim;

    // Start is called before the first frame update
    void Start()
    {
        // 初期に選択されているボタンを設定
        if (selectedOb == null)
        {
            if (initSelectButton == null)
            {
                Debug.Log("初期選択ボタンがないので設定できない");
                return;
            }
            EventSystem.current.SetSelectedGameObject(initSelectButton);
        }

        isHold = SceneManager.GetActiveScene().name == "TutorialScene" ? true : false;
        anim = SceneManager.GetActiveScene().name == "TutorialScene" ? initSelectButton.GetComponent<Animator>() : null;
        if(anim != null) anim.SetBool("isHolding", false);
        inputStartTime = Time.time + inputDelay;
        selectedOb = EventSystem.current.currentSelectedGameObject;

        if(settingsMenu != null)
        {
            initSelectSettingOb = settingsMenu.transform.GetChild(0).gameObject;
        }
    }

    // Update is called once per frame
    void Update()
    {
        delta = Time.deltaTime;
        selectedOb = EventSystem.current.currentSelectedGameObject;
        // 入力可能時間になるまで処理しない
        if (inputTimer < inputStartTime)
        {
            inputTimer += delta;
            return;
        }

        moveTime += delta;
        // UI操作
        if (moveTime > moveCoolTime)
        {
            if (Input.GetKeyDown(KeyCode.UpArrow))      // 上に移動
            {
                MoveUI(Vector3.up);
                moveTime = 0;
            }
            else if (Input.GetKeyDown(KeyCode.DownArrow)) // 下に移動
            {
                MoveUI(Vector3.down);
                moveTime = 0;
            }
            else if (Input.GetKeyDown(KeyCode.RightArrow))  // 右に移動
            {
                MoveUI(Vector3.right);
                moveTime = 0;
            }
            else if (Input.GetKeyDown(KeyCode.LeftArrow)) // 左に移動
            {
                MoveUI(Vector3.left);
                moveTime = 0;
            }
        }

        // 決定処理
        if (DebugSubmit())
        {
            ExecuteEvents.Execute(selectedOb, new BaseEventData(EventSystem.current), ExecuteEvents.submitHandler);
            if (isHold && selectedOb.GetComponent<Button>() != null)
            {
                Debug.Log("長押し決定完了");
                selectedOb.GetComponent<Button>().interactable = false;
                EventSystem.current.SetSelectedGameObject(initSelectButton);
            }
        }

        // キャンセル処理
        if (Input.GetKeyDown(KeyCode.B))
        {
            Debug.Log("キャンセル");
            ExecuteEvents.Execute(selectedOb, new BaseEventData(EventSystem.current), ExecuteEvents.cancelHandler);
            if (isHold && selectedOb.GetComponent<Button>() != null)
            {
                selectedOb.GetComponent<Button>().interactable = true;
            }
        }

        // 設定画面を開く
        if (Input.GetKeyDown(KeyCode.M))
        {
            if (settingsMenu == null)
            {
                Debug.Log("設定画面がないので表示できない");
                return;
            }
            settingsMenu.SetActive(!settingsMenu.activeSelf);
            if (settingsMenu.activeSelf)
            {
                initSelectSettingOb = GameObject.Find("Setting_AutoToggle");
                EventSystem.current.SetSelectedGameObject(initSelectSettingOb);
                selectedOb = EventSystem.current.currentSelectedGameObject;
            }
        }

        // 選択中のボタンがなければ初期選択ボタンを選択状態にする
        if (selectedOb == null)
        {
            if (settingsMenu != null && settingsMenu.activeSelf)
            {
                EventSystem.current.SetSelectedGameObject(initSelectSettingOb);
                selectedOb = EventSystem.current.currentSelectedGameObject;
            }
            else
            {
                EventSystem.current.SetSelectedGameObject(initSelectSettingOb);
                selectedOb = EventSystem.current.currentSelectedGameObject;
            }
        }

    }

    /// <summary>
    /// メニュー操作
    /// </summary>
    /// <param name="dir"></param>
    private void MoveUI(Vector3 dir)
    {
        GameObject current = selectedOb;
        if (current == null) return;

        Selectable selectable = current.GetComponent<Selectable>();
        if (selectable == null) return;

        Selectable next = null;
        if (dir == Vector3.up)           // 上
        {
            next = selectable.FindSelectableOnUp();
        }
        else if (dir == Vector3.down)    // 下
        {
            next = selectable.FindSelectableOnDown();
        }
        else if (dir == Vector3.left)    // 左
        {
            next = selectable.FindSelectableOnLeft();
        }
        else if (dir == Vector3.right)   // 右
        {
            next = selectable.FindSelectableOnRight();
        }

        if (next != null)
        {
            Debug.Log("移動");
            next.Select();
        }
        selectedOb = EventSystem.current.currentSelectedGameObject;
    }

    /// <summary>
    /// キー操作での決定処理(デバッグ用)
    /// </summary>
    /// <returns></returns>
    private bool DebugSubmit()
    {
        if (isHold)      // 長押しで決定
        {
            if (Input.GetKey(KeyCode.A) && selectedOb.GetComponent<Button>().interactable == true)
            {
                buttonHoldTime += delta;
                if (anim != null && !anim.GetBool("isHolding"))
                {
                    anim.SetBool("isHolding", true);
                }

                // 一定時間押されたら決定
                if (buttonHoldTime > buttonHoldThreashould)
                {
                    anim.SetBool("isHolding", false);
                    buttonHoldTime = 0f;
                    return true;
                }
            }
            else
            {
                anim.SetBool("isHolding", false);
                buttonHoldTime = 0f;    // リセット
                return false;
            }
        }
        else        // 単押しで決定
        {
            if (Input.GetKeyDown(KeyCode.A))
            {
                return true;
            }
        }

        return false;
    }

}
