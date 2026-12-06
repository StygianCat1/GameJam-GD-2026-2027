using UnityEngine;
using TMPro;
using UnityEngine.Audio;
using UnityEngine.UI;
using System.Collections.Generic;

public class SettingsMenu : MonoBehaviour
{
    [SerializeReference] public GameObject mainMenuRef;
    
    public AudioMixer mixer;
    public Slider volumeSlider;
    public Slider MusicVolumeSlider;
    public Slider SFXVolumeSlider;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        volumeSlider.onValueChanged.AddListener(SetVolume);
        MusicVolumeSlider.onValueChanged.AddListener(SetMusicVolume);
        SFXVolumeSlider.onValueChanged.AddListener(SetSFXVolume);
        LoadSettings();
    }
    
    public void returnToMainMenu()
    {
        mainMenuRef.SetActive(true);
        gameObject.SetActive(false);
    }
    
    

    void LoadSettings()
    {
        float Volume = PlayerPrefs.GetFloat("Volume");
        float VolumeMusic = PlayerPrefs.GetFloat("VolumeMusic");
        float VolumeSFX = PlayerPrefs.GetFloat("VolumeSFX");
        
        SetVolume(Volume);
        SetMusicVolume(VolumeMusic);
        SetSFXVolume(VolumeSFX);
    }
    public void SetVolume(float value)
    {
        mixer.SetFloat("Volume", value);
        volumeSlider.value = value;
        PlayerPrefs.SetFloat("Volume", value);
    }

    public void SetMusicVolume(float value)
    {
        mixer.SetFloat("VolumeMusic", value);
        MusicVolumeSlider.value = value;
        PlayerPrefs.SetFloat("VolumeMusic", value);
    }

    public void SetSFXVolume(float value)
    {
        mixer.SetFloat("VolumeSFX", value);
        SFXVolumeSlider.value = value;
        PlayerPrefs.SetFloat("VolumeSFX", value);
    }

    
}
