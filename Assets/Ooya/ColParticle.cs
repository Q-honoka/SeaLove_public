
using UnityEngine;
//
//
//これはプレイヤーにアタッチするもの
//
//
public class ColParticle : MonoBehaviour
{
    public GameObject collider;
    private ParticleSystem particle;

    void Start()
    {
       particle = collider.GetComponent<ParticleSystem>();
        if(particle == null)
        {
            Debug.Log("パーティクルがない");
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        Debug.Log(collision.gameObject.name);
        // 「壁」にぶつかったとき
        if (collision.gameObject.CompareTag("Player") ||
            collision.gameObject.CompareTag("Wall") ||
            collision.gameObject.CompareTag("JellyFish"))
        {
            Debug.Log("あたり");
            if (particle != null)
            {
                Debug.Log("パーティクル");
                particle.Play();
            }
        }
    }
}
