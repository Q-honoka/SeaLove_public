using UnityEngine;
using UnityEngine.UI;

public class SettingController : MonoBehaviour
{
    public Slider sensitivitySlider;
    public Slider volumeSlider;
    public Toggle autoRunToggle;
    public GameObject player;
    // Start is called before the first frame update
    void Start()
    {
        sensitivitySlider.onValueChanged.AddListener(OnSensitivityChanged);
        autoRunToggle.onValueChanged.AddListener(OnAutoRunClicked);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnSensitivityChanged(float sensitivity)
    {
        if(player != null)
        {
            player.GetComponent<PlayerController>().sensitivity = sensitivity;
        }
    }

    public void OnAutoRunClicked(bool isAutoRun)
    {
        if(player != null)
        {
            player.GetComponent<PlayerController>().isAutoRun = isAutoRun;
        }
    }
}
