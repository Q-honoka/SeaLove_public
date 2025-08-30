using UnityEngine;
using UnityEngine.UI;

public class SettingController : MonoBehaviour
{
    public Toggle autoRunToggle;
    public Slider sensitivitySlider;
    public Slider volumeSlider;
    public GameObject player;

    private void OnEnable()
    {
        autoRunToggle.isOn = GameSettings.isAutoRun;
        sensitivitySlider.value = GameSettings.sensitivity;
        volumeSlider.value = GameSettings.volume;
    }

    private void OnDisable()
    {
        GameSettings.isAutoRun = autoRunToggle.isOn;
        GameSettings.sensitivity = sensitivitySlider.value;
        GameSettings.volume = volumeSlider.value;
    }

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
