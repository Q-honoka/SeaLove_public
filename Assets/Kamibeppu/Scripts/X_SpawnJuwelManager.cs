using UnityEngine;

public class X_SpawnJuwelManager : MonoBehaviour
{
    /*  大家さんのスクリプトの変数
     *  SpawnJuwelManager instance
     *  int gemCount = 0
     *  TextMeshProUGUI gemText
     */
    public static X_SpawnJuwelManager instance;

    [SerializeField, Header("生成する宝石")]
    GameObject[] juwelPrefabs;
    [SerializeField, Header("宝石についているレイヤー")]
    LayerMask juwelLayerMask;
    [SerializeField, Header("ステージについているレイヤー")]
    LayerMask stageLayerMask;
    [SerializeField, Header("上層のスポーンエリアの親オブジェクト")]
    private GameObject parentUpSpawnAreas;
    [SerializeField, Header("下層のスポーンエリアの親オブジェクト")]
    private GameObject parentDownSpawnAreas;
    [SerializeField, Header("上層の生成個数")]
    private int spawnUpCount;
    [SerializeField, Header("下層の生成個数")]
    private int spawnDownCount;

    private int juwelIndex;         // 生成する宝石の種類

    private GameObject[] childUpSpawnAreas;      // 上層のスポーンエリア
    private GameObject[] childDownSpawnAreas;    // 下層のスポーンエリア

    /*  以下3つの関数は大家さんのスクリプトの関数をそのまま使っています
     *  Awake()
     *  AddGem()
     *  UpdateUI()
     */
    private void Awake()
    {
        instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        // 変数初期化
        juwelIndex = 0;

        /* 修正後スクリプト
         * 上層のスポーンエリアをもつ親オブジェクトから子オブジェクトを取り出し代入
         * 下層も同じように子オブジェクトを取り出し代入
         * 
         * 上層は上層の生成個数を生成。下層は下層の生成個数を生成。
         * 生成個数がスポーンエリアより大きい数だった場合は生成個数をスポーンエリアの数にする。
         */

        childUpSpawnAreas = new GameObject[parentUpSpawnAreas.transform.childCount];
        childDownSpawnAreas = new GameObject[parentDownSpawnAreas.transform.childCount];

        // 上層のスポーンエリアの取得
        for (int i = 0; i < parentUpSpawnAreas.transform.childCount; i++)
        {
            childUpSpawnAreas[i] = parentUpSpawnAreas.transform.GetChild(i).gameObject;
        }

        // 下層のスポーンエリアの取得
        for (int i = 0; i < parentDownSpawnAreas.transform.childCount; i++)
        {
            childDownSpawnAreas[i] = parentDownSpawnAreas.transform.GetChild(i).gameObject;
        }

        // 生成個数がスポーンエリアの数を超えていたら、生成個数をスポーンエリアの数に設定
        if (spawnUpCount > childUpSpawnAreas.Length)
        {
            spawnUpCount = childUpSpawnAreas.Length;
        }
        if (spawnDownCount > childDownSpawnAreas.Length)
        {
            spawnDownCount = childDownSpawnAreas.Length;
        }

        // 上層の宝石生成
        for (int i = 0; i < spawnUpCount; i++)
        {
            SpawnJuwelObject_X(childUpSpawnAreas);
        }
        // 下層の宝石生成
        for (int i = 0; i < spawnDownCount; i++)
        {
            SpawnJuwelObject_X(childDownSpawnAreas);
        }

        Debug.Log("生成終了");
    }

    /// <summary>
    /// 宝石の重なりチェック
    /// </summary>
    /// <param name="checkPos"></param>
    /// <returns></returns>
    private bool CheckOverlap(Vector3 checkPos)
    {
        // PrefabについているBoxColliderのサイズを重なりのチェックに使う
        Vector3 boxSize = juwelPrefabs[juwelIndex].gameObject.GetComponent<BoxCollider>().size;
        Collider[] hitColls = Physics.OverlapBox(checkPos, boxSize / 2, Quaternion.identity, juwelLayerMask, QueryTriggerInteraction.UseGlobal);

        // 重なりチェック
        if (hitColls.Length == 0)
        {
            // 重なっていないので生成可能
            return false;
        }
        else
        {
            // 重なっているので再生成が必要
            Debug.LogWarning("再生成");
            return true;
        }
    }

    /// <summary>
    /// 宝石生成_改良後
    /// </summary>
    private void SpawnJuwelObject_X(GameObject[] spawnAreas)
    {
        int childIndex = Random.Range(0, spawnAreas.Length);
        juwelIndex = Random.Range(0, juwelPrefabs.Length);

        // スポーンエリアの数まで生成を試みる
        for (int i = 0; i < spawnAreas.Length; i++)
        {
            // 生成場所に他の宝石が無ければ生成
            if (!CheckOverlap(spawnAreas[childIndex].transform.position) == true)
            {
                Instantiate(juwelPrefabs[juwelIndex], spawnAreas[childIndex].transform);
                return;
            }
        }

        Debug.Log("生成出来ませんでした");
    }
}
