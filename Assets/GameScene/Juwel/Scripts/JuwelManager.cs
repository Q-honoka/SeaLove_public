using UnityEngine;
using TMPro;

public class JuwelManager : MonoBehaviour
{
    public static JuwelManager instance;

    public int gemCount = 0;
    public TextMeshProUGUI gemText;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        UpdateUI();
    }

    private void FixedUpdate()
    {
        if (TimerGageController.Instance.LastMinite() == true)
        {
            gemText.text = "?";
        }
    }

    public void AddGem()
    {
        //カウントアップ
        gemCount++;
        if (TimerGageController.Instance.LastMinite() == false)
            UpdateUI();
    }

    void UpdateUI()
    {
        //Gems:0と表示
        gemText.text = "Gems: " + gemCount.ToString();
    }
}
