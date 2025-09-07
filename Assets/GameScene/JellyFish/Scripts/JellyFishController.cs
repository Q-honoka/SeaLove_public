using UnityEngine;

public class JellyFishController : MonoBehaviour
{
    [Header("ƒXƒ^ƒ“‚·‚éŽžŠÔ")]
    [SerializeField] private float stunDuration;

    private Animator an;

    private void Start()
    {
        an = GetComponent<Animator>();
        an.speed = Random.Range(0.8f, 1.2f);
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.transform.tag == "Player")
        {
            other.transform.GetComponent<PlayerAnimationController>().Stun();   // 9/7’Ç‹L
            PlayerEffectController playerEffect = other.transform.GetComponent<PlayerEffectController>();
            if (playerEffect != null)
            {
                playerEffect.ApplyStun(this.transform.position, stunDuration);
            }
        }
    }
}
