using UnityEngine;
using UnityEngine.UI;

public class TimerGageController : SingletonMonoBehaviour<TimerGageController>
{
    [SerializeField] private Slider sl;

    private const float timeLimit = 300;

    private float t;

    void Update()
    {
        sl.value = t / timeLimit;
    }

    /// <summary>
    /// time‚Í•b”‚Å“ü—Í‚µ‚Ä‰º‚³‚¢
    /// </summary>
    public void SetTime(float time)
    {
        t = time;
    }

    /// <summary>
    /// c‚è1•ª‚É‚È‚Á‚½‚çtrue‚ğ•Ô‚·
    /// </summary>
    public bool LastMinite()
    {
        if (t < 60)
            return true;

        return false;
    }
}
