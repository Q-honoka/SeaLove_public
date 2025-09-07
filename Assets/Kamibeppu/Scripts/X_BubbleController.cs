using UnityEngine;
using UnityEngine.UI;

public class X_BubbleController : MonoBehaviour
{
    private Image im;
    private float gageTime = 90f;
    private float gage = 90;
    private bool recovering = false;

    private void Update()
    {
        TestBubble();

        GageUpdate();

        if (60 <= gage)      // 大サイズの泡
        {
            im = this.transform.GetChild(0).GetComponent<Image>();
        }
        else if (30 <= gage && gage < 60) // 中サイズの泡
        {
            im = this.transform.GetChild(1).GetComponent<Image>();
        }
        else if (0 <= gage && gage < 30)
        {
            im = this.transform.GetChild(2).GetComponent<Image>();
        }
        else
        {
            im = this.transform.GetChild(0).GetComponent<Image>();
            this.transform.GetChild(0).gameObject.SetActive(true);
            this.transform.GetChild(1).gameObject.SetActive(true);
            this.transform.GetChild(2).gameObject.SetActive(true);
        }

        if (im != null)
        {
            im.fillAmount = gage / gageTime;
        }

    }

    // キー操作でゲージを操作する
    public void TestBubble()
    {
        if (Input.GetKeyDown(KeyCode.T))
        {
            StartRecover();
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            StopRecover();
        }
    }

    private void GageUpdate()
    {
        float decreaseValue = 1f * Time.deltaTime;
        float increaseValue = 2f * Time.deltaTime;

        if (recovering)
        {
            Debug.Log("増える");
            gage = Mathf.Clamp(gage + increaseValue, 0, gageTime);
        }
        else
        {
            Debug.Log("減る");
            gage = Mathf.Clamp(gage - decreaseValue, 0, gageTime);
        }
    }


    public void StartRecover()
    {
        recovering = true;
    }

    public void StopRecover()
    {
        recovering = false;
    }
}
