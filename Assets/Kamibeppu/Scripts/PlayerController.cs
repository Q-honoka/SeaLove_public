using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    /* エディタから変更可能な値 */
    public float sensitivity = 100f;    // 感度
    //public float autoRotSpeed = 3f;   // 自動回転速度
    public float moveForce = 1.0f;      // 移動速度
    public float maxMoveForce = 3.0f;

    private List<Joycon> joycons;
    private Joycon joyconR;
    private Joycon joyconL;

    /* 回転に使用する変数 */
    private float pitchThreshould = 45f;     // 上下の回転角度のしきい値
    private float gyroMinThreshould = 0.001f;    // ジャイロの下限値
    private float gyroMaxThreshould = 5f;        // ジャイロの上限値
    //private float autoRotThreshouldR = 40f;   // 自動回転のしきい値
    //private float autoRotThreshouldL = -40f;   // 自動回転のしきい値
    private Vector3 gyro = Vector3.zero;    // ジャイロ値
    private float gyroZ = 0f;        // ジャイロZ
    private float gyroY = 0f;        // ジャイロY
    private float pitch = 0f;        // ピッチ（上下）
    private float yaw = 0f;          // ヨー（左右）
    private Vector3 currRot = Vector3.zero;    // 現在の回転値
    //private bool isAutoRotR = false;    // 自動回転フラグ(右回転)
    //private bool isAutoRotL = false;    // 自動回転フラグ(左回転)

    /* 移動処理に使用する変数 */
    public float moveThreshould = 2f;
    public float checkInterval = 0.2f;
    private Rigidbody rb;
    private float accY;
    private float timer = 0f;
    private float maxAcc = float.MinValue;
    private float minAcc = float.MaxValue;

    void Start()
    {
        // joyconの取得
        joycons = JoyconManager.Instance.j;
        if(joycons.Count <= 0 || joycons == null)
        {
            //Debug.LogWarning("joyconが取得できない");
            return;
        }

        // 左右のjoyconの取得
        foreach(Joycon jc in joycons)
        {
            if(jc.isLeft) joyconL = jc;
            else joyconR = jc;
        }

        //autoRotSpeed = Time.deltaTime * sensitivity;
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if(joyconL == null || joyconR == null)
        {
            //Debug.LogWarning("joyconが接続されていない");
            return;
        }

        InputData();    // Joyconからデータを取得

        PlayerRotate(); // プレイヤーの回転

        PlayerMove();   // プレイヤーの移動
    }

    /// <summary>
    /// データの取得関数
    /// </summary>
    /// <returns></returns>
    private void InputData()
    {
        /* ジャイロ値 */
        gyro = joyconL.GetGyro();
        // ジャイロ値に制限をかける
        gyro.z = Mathf.Abs(gyro.z) >= gyroMinThreshould ? gyro.z : 0;
        gyro.y = Mathf.Abs(gyro.y) >= gyroMinThreshould ? gyro.y : 0;
        //gyro.z = Mathf.Clamp(gyro.z, -gyroMaxThreshould, gyroMaxThreshould);
        //gyro.y = Mathf.Clamp(gyro.y, -gyroMaxThreshould, gyroMaxThreshould);
        // 補正をしたジャイロ値を代入
        gyroZ = gyro.z;
        gyroY = gyro.y;

        /* 加速度 */
        accY = joyconR.GetAccel().y;
        if(accY > maxAcc) maxAcc = accY;
        if(accY < minAcc) minAcc = accY;
    }

    /// <summary>
    /// プレイヤーの回転関数
    /// </summary>
    private void PlayerRotate()
    {
        pitch = gyroZ * Time.deltaTime * sensitivity;   // 上下
        yaw = gyroY * Time.deltaTime * sensitivity;     // 左右

        currRot = transform.eulerAngles;    // 現在の回転を取得
        //Debug.Log("回転前：" + currRot);

        // 上下の回転の制限
        currRot.x += pitch;
        currRot.x = currRot.x > 180f ? currRot.x - 360f : currRot.x;    // -180～180度に変換
        currRot.x = Mathf.Clamp(currRot.x, -pitchThreshould, pitchThreshould);  // 上下の回転角度を制限
        currRot.x = (currRot.x + 360f) % 360f;  // 0～360度に変換
        // 左右の回転の制限
        currRot.y += yaw;

        // 自動回転処理
        //AutoRotation();

        transform.rotation = Quaternion.Euler(currRot);     // 回転を適用
        //Debug.Log("回転後" + currRot);
    }

    /// <summary>
    /// 自動回転処理
    /// </summary>
    //private void AutoRotation()
    //{
    //    //if (!isAutoRotR && !isAutoRotL)
    //    //    return;

    //    if (!isAutoRotR && currRot.y > 30f)     // 右回転スタート
    //    {
    //        isAutoRotR = true;
    //        autoRotThreshouldR = currRot.y;
    //    }

    //    if (!isAutoRotL && currRot.y < 330f)     // 左回転スタート
    //    {
    //        isAutoRotL = true;
    //        autoRotThreshouldL = currRot.y;
    //    }

    //    if (isAutoRotR)     // 右の自動回転
    //    {
    //        currRot.y += autoRotSpeed;
    //        autoRotThreshouldR += autoRotSpeed;

    //        if (gyroY < 0f)
    //        {
    //            isAutoRotR = false;
    //        }
    //    }

    //    if (isAutoRotL)     // 左の自動回転
    //    {
    //        currRot.y -= autoRotSpeed;
    //        autoRotThreshouldL -= autoRotSpeed;

    //        if (gyroY > 0f)
    //        {
    //            isAutoRotL = false;
    //        }
    //    }

    //    // 0～360度に直す
    //    currRot.y = (currRot.y + 360f) % 360f;
    //}

    /// <summary>
    /// プレイヤーの移動関数
    /// </summary>
    private void PlayerMove()
    {
        timer += Time.deltaTime;    // 経過時間計測

        if(timer >= checkInterval)
        {
            if(maxAcc - minAcc >= moveThreshould)   // 最高値と最低値の差がしきい値を超えたら
            {
                // 前進
                MoveForward();
            }

            // タイマーをリセット
            timer = 0;
            maxAcc = float.MinValue;
            minAcc = float.MaxValue;
        }
    }

    /// <summary>
    /// 前進関数
    /// </summary>
    private void MoveForward()
    {
        Vector3 forwardForce = transform.forward * moveForce;   // 前進速度

        Vector3 currVelocity = rb.velocity;     // 現在の速度取得

        // 前方向の速度を制限
        float forwardSpeed = Vector3.Dot(currVelocity, transform.forward);

        // 速度制限内なら加速
        if(forwardSpeed < maxMoveForce)
        {
            rb.AddForce(forwardForce, ForceMode.Impulse);
        }
    }
}
