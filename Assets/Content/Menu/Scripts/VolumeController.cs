using System;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Serialization;
using UnityEngine.UI;


public class VolumeController : MonoBehaviour
{
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private string exposedParam = "MasterVolume";
    [SerializeField] private Slider slider;

    private const string PREF_KEY = "MasterVolumePref";

    private void Start()
    {
        float savedValue = PlayerPrefs.GetFloat(PREF_KEY, 1f);
        slider.value = savedValue;
        SetVolume(savedValue);
        
        slider.onValueChanged.AddListener(SetVolume);
    }

    public void SetVolume(float sliderValue)
    {
        float dB = Mathf.Log10(Mathf.Max(sliderValue, 0.0001f)) * 20f;
        audioMixer.SetFloat(exposedParam, dB);
        
        PlayerPrefs.SetFloat(PREF_KEY, sliderValue);
    }
}
