using System.Collections.Generic;
using UnityEngine;

public class JoyconController : MonoBehaviour
{
    [SerializeField, Header("係数")]
    private float alpha = 0.98f;
    [SerializeField, Header("自動回転するヨーのしきい値（度）")]
    private float autoRotateYawThreshold = 30f;
    [SerializeField, Header("自動回転スピード（度/秒）")]
    private float autoRotateSpeed = 10f;
    [SerializeField, Header("しきい値")]
    float threshold;
    [SerializeField, Header("測定回数")]
    int inputCount = 30;
    [SerializeField, Header("スピード")]
    float moveSpeed = 1.0f;

    private List<Joycon> joycons;
    private Joycon joyconR;
    private Joycon joyconL;

    private Vector3 gyroL;      // ジャイロ値
    private float pitch;        // 上下の回転値
    private float yaw;          // 左右の回転値
    private float pitchOffset;  // ピッチのオフセット
    private float yawOffset;    // ヨーのオフセット
    private float oldPitch;     // ひとつ前のピッチ
    private float oldYaw;       // ひとつ前のヨー
    private float relativeYaw;  // 現在のヨー

    private Rigidbody rb;   // プレイヤーのRigidbody
    private Vector3 accR;   // 加速度
    private float[] accY;   // 加速度のy
    private float high;     // 最高値
    private float low;      // 最低値
    private bool isMove;    // 移動フラグ
    private int currentCount;   // 現在の測定回数
    private float oldAccY;      // ひとつ前の測定値

    // Start is called before the first frame update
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
        pitchOffset = 0f;
        yawOffset = 0f;

        rb = GetComponent<Rigidbody>();
        accY = new float[inputCount];
        currentCount = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (joyconR == null || joyconL == null)
        {
            Debug.Log("左右のjoyconが接続されていない");
            return;
        }

        InputData();

        // Lボタンでリセット（ピッチのみ）
        if (joyconL.GetButtonDown(Joycon.Button.SHOULDER_1))
        {
            pitch = 0f;
            pitchOffset = 0f;
            oldPitch = 0f;
        }

        RotateCube();

        // ヨーが左右に向いていたら自動回転
        relativeYaw = yaw - yawOffset;

        // Joyconが静止しているか確認
        bool isGyroStill = Mathf.Abs(gyroL.y) < 0.05f;

        // 右向きならさらに右へ回転
        if (isGyroStill && relativeYaw > autoRotateYawThreshold)
        {
            yaw += autoRotateSpeed * Time.deltaTime;
        }
        // 左向きならさらに左へ回転
        else if (isGyroStill && relativeYaw < -autoRotateYawThreshold)
        {
            yaw -= autoRotateSpeed * Time.deltaTime;
        }

        // 測定回数データを取得
        if (currentCount >= inputCount)
        {
            // 変数設定
            currentCount = 0;
            high = 0.0f;
            low = 5.0f;

            // 振れ幅がしきい値より大きいなら移動
            if (Mathf.Abs(high - low) > threshold && !isMove)
            {
                isMove = true;
            }

            CubeMove();

        }
    }

    /// <summary>
    /// データの取得関数
    /// </summary>
    private void InputData()
    {
        // データの取得
        gyroL = joyconL.GetGyro();

        float delta = Time.deltaTime * Mathf.Rad2Deg;

        // ピッチ（上下）：ジャイロ積分
        pitch += gyroL.z * delta;

        // ヨー（左右）：ジャイロ積分
        yaw += gyroL.y * delta;

        if (currentCount < inputCount)
        {
            isMove = false;

            // データ取得
            accR = joyconR.GetAccel();
            accY[currentCount] = accR.y;

            // データが変わらなければ測定しない
            if (oldAccY == accY[currentCount])
            {
                return;
            }

            // 値の更新（高い）
            if (high < accY[currentCount])
            {
                high = accY[currentCount];
            }

            // 値の更新（低い）
            if (low > accY[currentCount])
            {
                low = accY[currentCount];
            }

            // ひとつ前の値の更新 と カウントのインクリメント
            oldAccY = accY[currentCount];
            currentCount++;
        }
    }


    /// <summary>
    /// 回転関数
    /// </summary>
    private void RotateCube()
    {
        // 数値の調整
        float currentPitch = Mathf.Clamp(pitch - pitchOffset, -60f, 60f);
        float currentYaw = yaw - yawOffset;

        // フィルター
        currentPitch = Mathf.Lerp(oldPitch, currentPitch, 0.1f);
        currentYaw = Mathf.Lerp(oldYaw, currentYaw, 0.1f);

        oldPitch = currentPitch;
        oldYaw = currentYaw;

        // 回転を適用
        transform.localEulerAngles = new Vector3(currentPitch, currentYaw, 0f);
    }

    /// <summary>
    /// 移動関数
    /// </summary>
    void CubeMove()
    {
        if (isMove == false)
            return;

        // 移動
        rb.AddForce(Vector3.forward * moveSpeed);
    }

    /// <summary>
    /// 壁とかと衝突したときに反対方向を向く
    /// </summary>
    /// <param name="collision"></param>
    private void OnCollisionEnter(Collision collision)
    {
        // 衝突したオブジェクトの法線ベクトル（向き）を取得
        Vector3 normal = collision.contacts[0].normal;

        // 進行方向を法線ベクトルで反射
        Vector3 reflectDirection = Vector3.Reflect(transform.forward, normal);

        // 反射した方向を現在の回転に適用
        transform.rotation = Quaternion.LookRotation(reflectDirection);
    }
}
