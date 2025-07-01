using System.Collections;
using UnityEngine;

public class JuwelCollector : MonoBehaviour
{
    [Header("宝石の再生成までの時間")]
    [SerializeField] private float RespawnSeconds;

    private GameObject juwel;

    private void Awake()
    {
        juwel = this.transform.GetChild(0).gameObject;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Gem取得！");
            // 宝石のカウントを追加
            JuwelManager.instance.AddGem();

            //宝石を見えなくする
            if (juwel.activeSelf)
            {
                StartCoroutine(RespawnJuwelCoroutine());
                juwel.SetActive(false);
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
        juwel.SetActive(true);
    }
}
