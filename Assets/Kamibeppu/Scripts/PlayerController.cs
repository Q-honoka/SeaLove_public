using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private List<Joycon> joycons;
    private Joycon joyconR;
    private Joycon joyconL;

    /* 回転に使用する変数 */
    public float sensitivity = 100f;        // 感度
    public float pitchThreshould = 45f;     // しきい値
    public float gyroThreshould = 0.001f;   // ジャイロのしきい値
    private Vector3 gyro = Vector3.zero;    // ジャイロ値
    private float gyroZ = 0.0f;        // ジャイロZ
    private float gyroY = 0.0f;        // ジャイロY
    private float pitch = 0.0f;        // ピッチ（上下）
    private float yaw = 0.0f;          // ヨー（左右）
    private Vector3 currRot = Vector3.zero;    // 現在の回転値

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
    }

    /// <summary>
    /// データの取得関数
    /// </summary>
    /// <returns></returns>
    private bool InputData()
    {
        gyro = joyconL.GetGyro();   // ジャイロの取得
        // しきい値以上の値なら代入
        gyroZ = Mathf.Abs(gyro.z) >= gyroThreshould ? gyro.z : 0;
        gyroY = Mathf.Abs(gyro.y) >= gyroThreshould ? gyro.y : 0;

        return false;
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

        // 現在の回転に回転量をプラス
        currRot.x += pitch;
        currRot.y += yaw;

        currRot.x = currRot.x > 180f ? currRot.x - 360f : currRot.x;    // -180～180度に変換
        currRot.x = Mathf.Clamp(currRot.x, -pitchThreshould, pitchThreshould);  // 上下の回転角度を制限
        currRot.x = (currRot.x + 360f) % 360f;  // 0～360度に変換

        transform.rotation = Quaternion.Euler(currRot);     // 回転を適用
        //Debug.Log("回転後" + currRot);
    }
}
