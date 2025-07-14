using UnityEngine;
using UnityEngine.UI;

public class BubbleController : SingletonMonoBehaviour<BubbleController>
{
    private Image im;
    private float t = 180;

    void FixedUpdate()
    {
        if (120 <= t)
        {
            im = this.transform.GetChild(0).GetComponent<Image>();
        }
        else if (60 <= t)
        {
            im = this.transform.GetChild(1).GetComponent<Image>();
        }
        else if (0 <= t)
        {
            im = this.transform.GetChild(2).GetComponent<Image>();
        }
        else
        {
            this.transform.GetChild(0).gameObject.SetActive(true);
            this.transform.GetChild(1).gameObject.SetActive(true);
            this.transform.GetChild(2).gameObject.SetActive(true);
        }

        im.fillAmount = (t % 60) / 60;
    }

    public void SetTime(float time)
    {
        t = time;
    }
}
