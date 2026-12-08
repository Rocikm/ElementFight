using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameSettings : MonoBehaviour
{
    [SerializeField] private Slider SFXSlider;
    [SerializeField] private Toggle infoToggle;
    [SerializeField] private TMP_Dropdown dropdown;
    [SerializeField] private GameObject infoRoot;
    private AudioManager audioManager;
    void Awake()
    {
        audioManager = GameManager.Instance.audioManager;
        
        if (SFXSlider != null)
        {
            float value = PlayerPrefs.GetFloat("SFX_Volume", 1f);
            SFXSlider.value = value;
            audioManager.SetSFXVolume(value);
        }

        if (infoToggle != null)
        {
            bool value = Convert.ToBoolean(PlayerPrefs.GetInt("Info_Enabled", 1));
            infoToggle.isOn = value;
            infoRoot.SetActive(value);
        }

        if (dropdown != null)
        {
            int value = PlayerPrefs.GetInt("Difficulty", 1);
            dropdown.value = value;
        }
    }

    public void SetSFXVolume(float volume)
    {
        audioManager.SetSFXVolume(volume);
        PlayerPrefs.SetFloat("SFX_Volume", volume);
    }

    public void SetInfoEnabled(bool value)
    {
        infoRoot.SetActive(value);
        PlayerPrefs.SetInt("Info_Enabled", value ? 1 : 0);
    }

    public void SetDifficulty(int value)
    {
        PlayerPrefs.SetInt("Difficulty", value);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
