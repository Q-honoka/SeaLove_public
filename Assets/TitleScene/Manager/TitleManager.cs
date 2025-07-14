using UnityEngine;

public class TitleManager : MonoBehaviour
{
    private void Awake()
    {
        Screen.SetResolution(1920, 1080, true);
        Application.targetFrameRate = 60;
    }
}