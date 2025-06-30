using System.Collections;
using UnityEngine;

public class JuwelController : MonoBehaviour
{
    [Header("宝石の再生成までの時間")]
    public float RespawnSeconds;
    
    GameObject juwelObj;

    // Start is called before the first frame update
    void Start()
    {
        juwelObj = transform.GetChild(0).gameObject;
        juwelObj.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    /*  大家さんのスクリプトの関数
     *  
     */
    private void OnTriggerEnter(Collider other)
    {
        //playerにtagをつける…よね？俺はつけた
        Debug.Log("接触: " + other.name);

        if (other.CompareTag("Player"))
        {//デバッグつけまくり
            Debug.Log("Gem取得！");
            // 宝石のカウントを追加
            // (スクリプト名は上別府が変更)
            SpawnJuwelManager.instance.AddGem();

            // 自分（宝石）を削除
            //Destroy(gameObject);

            /*  以下、上別府が変更しました.
             */  
            // 宝石が表示中なら非表示にする
            if(juwelObj.activeSelf)
            {
                juwelObj.SetActive(false);
                StartCoroutine(RespawnJuwelCoroutine());
            }
        }
    }

    /// <summary>
    /// 宝石の再生成コルーチン
    /// </summary>
    /// <returns></returns>
    private IEnumerator RespawnJuwelCoroutine()
    {
        float RespawnTime = RespawnSeconds;
        if (TimerGageController.Instance.LastMinite() == true)
            RespawnTime /= 3;

        yield return new WaitForSeconds(RespawnTime);
        // 再生成の時間経過したら再表示する
        juwelObj.SetActive(true);
    }
}
