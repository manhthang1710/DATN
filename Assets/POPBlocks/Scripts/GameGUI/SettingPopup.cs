using System;
using System.Collections;
using System.Collections.Generic;
using POPBlocks.Scripts.GameGUI.Popups;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SettingPopup : Popup
{
    [SerializeField] private AudioMixer soundMixer;
    [SerializeField] private AudioMixer musicMixer;
    [SerializeField] private Button soundButton;
    [SerializeField] private Button musicButton;
    [SerializeField] private GameObject soundOff;
    [SerializeField] private GameObject musicOff;
    public string volumeVariable = "soundVolume";
    public string musicVariable = "musicVolume";

    private void Start()
    {
        soundButton.onClick.AddListener(MuteSound);
        musicButton.onClick.AddListener(MuteMusic);
        
        SetSound(PlayerPrefs.GetInt(volumeVariable));
        SetMusic(PlayerPrefs.GetInt(musicVariable));
    }
    
    public void MuteSound()
    {
        var getInt = PlayerPrefs.GetInt(volumeVariable);
        if(getInt < 0) PlayerPrefs.SetInt(volumeVariable,0);
        else PlayerPrefs.SetInt(volumeVariable,-80);
        PlayerPrefs.Save();
        SetSound(PlayerPrefs.GetInt(volumeVariable));
    }
    
    public void MuteMusic()
    {
        var getInt = PlayerPrefs.GetInt(musicVariable);
        if(getInt < 0) PlayerPrefs.SetInt(musicVariable,0);
        else PlayerPrefs.SetInt(musicVariable,-80);
        PlayerPrefs.Save();
        SetMusic(PlayerPrefs.GetInt(musicVariable));
    }

    private void SetSound(int getInt)
    {
        soundMixer.SetFloat(volumeVariable, getInt);
        soundOff.SetActive(getInt < 0);
    }
    
    private void SetMusic(int getInt)
    {
        musicMixer.SetFloat(musicVariable, getInt);
        musicOff.SetActive(getInt < 0);
    }
}
