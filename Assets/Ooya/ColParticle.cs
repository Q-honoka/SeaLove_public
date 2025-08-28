
using UnityEngine;
//
//
//これはプレイヤーにアタッチするもの
//
//
public class ColParticle : MonoBehaviour
{
    private ParticleSystem particle;

    void Start()
    {
       particle = GetComponent<ParticleSystem>();
    }

    void OnCollisionEnter(Collision collision)
    {
        // 「壁」にぶつかったとき
        if (collision.gameObject.CompareTag("Player") ||
            collision.gameObject.CompareTag("Wall") ||
            collision.gameObject.CompareTag("JellyFish"))
        {
            if (particle != null)
            {
                particle.Play();
            }
        }
    }
}
