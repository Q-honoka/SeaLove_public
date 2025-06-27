using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField, Header("滑らかさの強さ")]
    float smoothingStrength = 0.1f;
    [SerializeField, Header("左右回転のしきい値")]
    float horizontalThreshold;
    [SerializeField,Header("上下回転のしきい値")]
    float verticalThreshold;
    [SerializeField, Header("回転スピード")]
    float rotationSpeed;
    [SerializeField, Header("ジャイロで回転")]
    bool isGyro;
    [SerializeField, Header("Joy-Con R の上下のしきい値")]
    float moveThreshold = 1.0f;
    [SerializeField, Header("移動速度")]
    float moveSpeed = 2.0f;

    private List<Joycon> joycons;
    private Joycon joyconL;
    private Joycon joyconR;
    public Vector3 gyroL;              // GetGyro()で取得した値(左)
    private Vector3 smoothingGyroL;     // gyroLの値を平滑化した値
    private Vector3 gyroR;              // GetGyro()で取得した値(右)
    private Quaternion vecL;             // GetVector()で取得した値
    private Quaternion smoothingVecL;    // vecLの値を平滑化した値
    private Quaternion standardVecL;             // 基準となるjoyconの傾き
    private Vector3 differenceVecL;           // 基準と平滑化した値の差
    private Vector3 angles;
    private Quaternion currentRot;              // 現在のプレイヤーの回転
    private Quaternion smoothingCurrentRot;     // currentRotを滑らかにした値
    private Vector3 currentAngle;               // 現在のプレイヤーの角度
    private bool isInit = false;        // 初期化フラグ

    // Start is called before the first frame update
    void Start()
    {
        // joyconの取得
        joycons = JoyconManager.Instance.j;
        if (joycons == null || joycons.Count <= 0) return;

        Debug.Log("ジョイコン接続");
        joyconL = joycons.Find(c => c.isLeft);
        joyconR = joycons.Find(c => !c.isLeft);

        if (joyconR == null || joyconL == null)
        {
            Debug.Log("左右どちらかのジョイコンが接続されていない");
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(joyconL != null && joyconR != null)
        {
            // データの取得
            InputData();

            if (isGyro)
            {
                // ジャイロを使用した回転
                PlayerRotateGyro();
            }
            else if(isInit)
            {
                // 傾きを使用した回転
                PlayerRotateVector();
            }
            else
            {
                InitJoyconVector();
            }

            PlayerMove();
        }
    }

    // データの取得と平滑化
    private void InputData()
    {
        // ジャイロ(左)の取得と平滑化
        gyroL = joyconL.GetGyro();
        smoothingGyroL = Vector3.Lerp(smoothingGyroL, gyroL, smoothingStrength);

        // ジャイロ(右)の取得
        gyroR = joyconR.GetGyro();

        // 傾きの取得と平滑化
        vecL = joyconL.GetVector();
        smoothingVecL = Quaternion.Slerp(smoothingVecL, vecL, smoothingStrength);
    }

    // ジャイロを使用したプレイヤーの回転
    private void PlayerRotateGyro()
    {
        // 現在のプレイヤーの回転を取得
        currentRot = transform.rotation;

        // ジャイロ値をもとに回転を設定
        currentAngle = currentRot.eulerAngles;
        if(Mathf.Abs(smoothingGyroL.x) > 0.1f)
        {
            currentAngle.x += smoothingGyroL.z;
            // 0 ～ 360を -180 ～ 180に変換
            float angleX = Mathf.Repeat(currentAngle.x + 180, 360) - 180;
            angleX = Mathf.Clamp(angleX, -30f, 30f);    // 制御
                                                        // -180 ～ 180 を 0 ～ 360に変換して代入
            currentAngle.x = Mathf.Repeat(angleX, 360);
        }
        if(Mathf.Abs(smoothingGyroL.y) > 0.1f)
        {
            currentAngle.y += smoothingGyroL.y * 0.5f;
        }
        currentRot = Quaternion.Euler(currentAngle.x, currentAngle.y, 0);

        // 回転を滑らかにしてプレイヤーの回転に使用
        smoothingCurrentRot = Quaternion.Slerp(smoothingCurrentRot, currentRot, smoothingStrength);
        transform.rotation = smoothingCurrentRot;

        // Lボタンでカメラリセット
        if(joyconL.GetButtonDown(Joycon.Button.SHOULDER_1))
        {
            // カメラのリセット
            joyconL.Recenter();
            currentRot = Quaternion.Euler(0, currentRot.eulerAngles.y, 0);
            smoothingCurrentRot = currentRot;
            transform.rotation = smoothingCurrentRot;
        }
    }

    // 傾きを使用したプレイヤーの回転
    private void PlayerRotateVector()
    {
        // 基準の回転との差を求める
        differenceVecL = (smoothingVecL * Quaternion.Inverse(standardVecL)).eulerAngles;

        angles = new Vector3();

        // 現在のプレイヤーの回転を取得
        currentRot = transform.rotation;

        // 傾きをもとに回転を設定
        currentAngle = currentRot.eulerAngles;
        // 0 ～ 360を -180 ～ 180に変換
        angles.x = Mathf.Repeat(differenceVecL.x + 180, 360) - 180;
        angles.y = Mathf.Repeat(differenceVecL.z + 180, 360) - 180;
        float angleX = Mathf.Clamp(angles.x, -15f, 15f);    // 制御
        currentAngle.x = Mathf.Repeat(angleX, 360);
        currentAngle.y = Mathf.Repeat(angles.y, 360);
        currentRot = Quaternion.Euler(currentAngle.x, -currentAngle.y, 0);

        // 回転を滑らかにしてプレイヤーの回転に使用
        smoothingCurrentRot = Quaternion.Slerp(smoothingCurrentRot, currentRot, smoothingStrength);
        transform.rotation = smoothingCurrentRot;

        if (joyconL.GetButtonDown(Joycon.Button.SHOULDER_1))
        {
            standardVecL.x = joyconL.GetVector().x;
            standardVecL.z = joyconL.GetVector().z;
            // カメラのリセット
            currentRot = Quaternion.Euler(0, currentRot.eulerAngles.y, 0);
            smoothingCurrentRot = currentRot;
            transform.rotation = smoothingCurrentRot;
        }
    }

    // 傾きの初期化
    private void InitJoyconVector()
    {
        if(joyconL.GetButtonDown(Joycon.Button.SHOULDER_1))
        {
            standardVecL = joyconL.GetVector();
            if(standardVecL != Quaternion.identity)
            {
                Debug.Log("傾きの初期化完了");
                isInit = true;
            }
        }
    }

    // プレイヤーの移動
    private void PlayerMove()
    {
        // ジャイロデータの値が既定値より上だったら移動
        if (Mathf.Abs(gyroR.x) > moveThreshold)
        {
            // transformを使った移動
            transform.position += transform.forward * moveSpeed * Time.deltaTime;
        }
    }

}
