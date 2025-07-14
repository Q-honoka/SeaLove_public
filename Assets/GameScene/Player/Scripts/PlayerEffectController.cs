using UnityEngine;

public class PlayerEffectController : MonoBehaviour
{
    private Rigidbody rb;
    private JoyconController playerController;
    private DebugPlayerController debugPlayerController;
    [HideInInspector] public bool stun;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        debugPlayerController = GetComponent<DebugPlayerController>();
    }

    /// <summary>
    /// プレイヤーにスタンを付与する
    /// </summary>
    public void ApplyStun(Vector3 enemyPos, float stunDuration)
    {
        StartCoroutine(StunCoroutine(stunDuration));
    }

    /// <summary>
    /// スタン処理のコルーチン
    /// </summary>
    private System.Collections.IEnumerator StunCoroutine(float duration)
    {
        float time = 0;
        debugPlayerController.enabled = false;
        stun = true;

        Debug.Log("stun");

        while (time < duration)
        {
            //ここで処理
            rb.velocity = -this.transform.forward * 0.2f;

            time += GameManager.Instance.myDeltaTime;//ここで時間を取得
            yield return null;//１フレーム待つ
        }
        debugPlayerController.enabled = true;
        stun = false;
    }
}
