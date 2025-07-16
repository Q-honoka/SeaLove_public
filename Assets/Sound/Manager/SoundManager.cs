using UnityEngine;

public class SoundManager : MonoBehaviour
{
    [Header("BGMのサウンドソース")]
    [SerializeField] private AudioSource[] bgmAudioSource;

    [Header("SEのサウンドソース")]
    [SerializeField] private AudioSource[] seAudioSource;

    public static float bgmVolume = 0.5f;
    public static float seVolume = 0.5f;

    float bgmVolumeChanger;
    float seVolumeChanger;

    void Start()
    {
        SetVolume();
    }

    private void FixedUpdate()
    {
        if (seVolumeChanger != seVolume || bgmVolumeChanger != bgmVolume)
        {
            SetVolume();

            bgmVolumeChanger = bgmVolume;
            seVolumeChanger = seVolume;
        }
    }

    void SetVolume()
    {
        for (int i = 0; i < seAudioSource.Length; i++)
            bgmAudioSource[i].volume = bgmVolume;

        for (int i = 0; i < seAudioSource.Length; i++)
            seAudioSource[i].volume = seVolume;
    }
}
