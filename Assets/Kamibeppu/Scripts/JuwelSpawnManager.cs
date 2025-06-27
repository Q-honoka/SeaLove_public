using System.Collections.Generic;
using UnityEngine;

public class JuwelSpawnManager : MonoBehaviour
{
    [SerializeField, Header("生成するPrefabの配列")]
    GameObject[] juweles;

    [SerializeField, Header("生成する範囲")]
    BoxCollider[] spawnArea;

    [SerializeField, Header("宝石のレイヤー")]
    LayerMask spawnLayer;

    [SerializeField, Header("生成する個数")]
    int spawnCount;

    public Vector3 spawnAreaSize;
    public Vector3 hitPos;

    List<GameObject>spawnJuweles = new List<GameObject>();
    Vector3 spawnPos;       // 生成場所
    Vector3 checkArea;      // 重なりを確認する範囲

    private void Start()
    {
        // 生成する範囲の取得
        spawnAreaSize = spawnArea[0].size;

        for(int i = 0; i < spawnCount; i++)
        {
            SpawnJuwelPrefab();
        }
    }

    /// <summary>
    /// 宝石を生成する
    /// </summary>
    void SpawnJuwelPrefab()
    {
        float x = Random.Range(-spawnAreaSize.x / 2, spawnAreaSize.x / 2);
        float y = Random.Range(-spawnAreaSize.y / 2, spawnAreaSize.y / 2) - 3;
        float z = Random.Range(-spawnAreaSize.z / 2, spawnAreaSize.z / 2);
        spawnPos = new Vector3(x, y, z);

        bool isHit = false;
        Collider[] hitCol = Physics.OverlapBox(spawnPos, checkArea, Quaternion.identity, spawnLayer);

        // 範囲内に宝石があるかチェック
        foreach(Collider col in hitCol)
        {
            if(col == true)
            {
                isHit = true;
                break;
            }
        }

        // コライダーと重なっていないなら生成
        if(!isHit)
        {
            GameObject spawnObj = Instantiate(juweles[0], spawnPos, Quaternion.identity);
            spawnJuweles.Add(spawnObj);
            JuwelOnGround();
        }
    }

    /// <summary>
    /// 宝石を地面に近づける
    /// </summary>
    void JuwelOnGround()
    {
        for(int i = 0; i < spawnJuweles.Count; i++)
        {
            Ray ray = new Ray(spawnJuweles[i].transform.position, Vector3.down);
            RaycastHit hit;

            Vector3 currentPos = spawnJuweles[i].transform.position;

            // レイがヒットした位置に移動
            if (Physics.Raycast(ray, out hit))
            {
                currentPos.y = hit.collider.gameObject.transform.position.y + 0.6f;
                spawnJuweles[i].transform.position = currentPos;
            }
            else
            {
                Debug.Log("レイがヒットしなかった");
            }
        }
    }
}
