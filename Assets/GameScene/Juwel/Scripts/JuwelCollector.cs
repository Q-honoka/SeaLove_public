using System.Collections;
using UnityEngine;

public class JuwelCollector : MonoBehaviour
{
    [Header("宝石の再生成までの時間")]
    [SerializeField] private float RespawnSeconds;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))

        {
            Debug.Log("Gem取得！");
            // 宝石のカウントを追加
            JuwelManager.instance.AddGem();

            // 自分（宝石）を削除
            Destroy(gameObject);

            if (this.gameObject.activeSelf)
            {
                StartCoroutine(RespawnJuwelCoroutine());
                this.gameObject.SetActive(false);
            }
        }
    }

    /// <summary>
    /// 宝石の再生成コルーチン
    /// </summary>
    private IEnumerator RespawnJuwelCoroutine()
    {
        float RespawnTime = RespawnSeconds;
        if (TimerGageController.Instance.LastMinite() == true)
            RespawnTime /= 3;

        yield return new WaitForSeconds(RespawnTime);
        // 再生成の時間経過したら再表示する
        this.gameObject.SetActive(true);
    }
}
