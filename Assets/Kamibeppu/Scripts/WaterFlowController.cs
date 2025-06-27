using UnityEngine;

public class WaterFlowController : MonoBehaviour
{
    [SerializeField, Header("範囲内に入ったものに加える力の強さ")]
    float flowForce;

    [SerializeField, Header("押し出す方向(どれか1つの軸に1を入れてください)")]
    Vector3 pushDirection;

    /// <summary>
    /// コライダーの範囲内にいる間、力を加える
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerStay(Collider other)
    {
        Rigidbody otherRigidbody = other.GetComponent<Rigidbody>();

        // 衝突した相手に力を加える
        if (otherRigidbody != null)
        {
            otherRigidbody.AddForce(pushDirection * flowForce, ForceMode.Acceleration);
        }
    }
}
