using UnityEngine;

public class InstantiatePlayerPrefs : MonoBehaviour
{
    [Range (0, 100)]
    public int defaultMasterVolume;
    [Range(0, 100)]
    public int defaultMusicVolume;
    [Range(0, 100)]
    public int defaultSFXVolume;
    [Range(0, 100)]
    public int defaultVoiceVolume;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (!PlayerPrefs.HasKey("masterVolume"))
            PlayerPrefs.SetInt("masterVolume", defaultMasterVolume);
        if (!PlayerPrefs.HasKey("musicVolume"))
            PlayerPrefs.SetInt("musicVolume", defaultMusicVolume);
        if (!PlayerPrefs.HasKey("SFXVolume"))
            PlayerPrefs.SetInt("SFXVolume", defaultSFXVolume);
        if (!PlayerPrefs.HasKey("voiceVolume"))
            PlayerPrefs.SetInt("voiceVolume", defaultVoiceVolume);
    }
}
