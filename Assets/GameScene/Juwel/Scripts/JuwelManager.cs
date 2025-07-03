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
        else
            UpdateUI();
    }

    void UpdateUI()
    {
        //Gems:0‚Æ•\Ž¦
        gemText.text = "Gems: " + gemCount.ToString();
    }
}
