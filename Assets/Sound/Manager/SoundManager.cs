using UnityEngine;

public class SoundManager : MonoBehaviour
{
    [Header("BGMのサウンドソース")]
    [SerializeField] private AudioSource bgmAudioSource;

    [Header("SEのサウンドソース")]
    [SerializeField] private AudioSource[] seAudioSource;

    public static float bgmVolume;
    public static float seVolume;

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
        bgmAudioSource.volume = bgmVolume;

        for (int i = 0; i < seAudioSource.Length; i++)
            seAudioSource[i].volume = seVolume;
    }
}
