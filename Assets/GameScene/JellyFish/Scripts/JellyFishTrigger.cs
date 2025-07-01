using UnityEngine;

public class JellyFishTrigger : MonoBehaviour
{
    [Header("ƒXƒ^ƒ“‚·‚éŠÔ")]
    [SerializeField] private float stunDuration;

    private void OnCollisionEnter(Collision other)
    {
        //tag‚ªplayer‚Ìê‡
        if (other.transform.tag == "Player")
        {
            PlayerEffectController player = other.transform.GetComponent<PlayerEffectController>();
            if (player != null)
            {
                player.ApplyStun(this.transform.position, stunDuration);
            }
        }
    }
}
