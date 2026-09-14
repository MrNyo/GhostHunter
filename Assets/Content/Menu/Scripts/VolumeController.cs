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

    /// <summary>
    /// Lädt die gespeicherte Master-Lautstärke, übernimmt sie in den Slider und
    /// registriert die Methode zur Verarbeitung zukünftiger Slider-Änderungen.
    /// </summary>
    private void Start()
    {
        float savedValue = PlayerPrefs.GetFloat(PREF_KEY, 1f);
        slider.value = savedValue;
        SetVolume(savedValue);
        
        slider.onValueChanged.AddListener(SetVolume);
    }

    /// <summary>
    /// Rechnet einen linearen Sliderwert in Dezibel um, setzt den zugehörigen
    /// Audio-Mixer-Parameter und speichert den Wert persistent.
    /// </summary>
    /// <param name="sliderValue">
    /// Lautstärkewert des Sliders im Bereich von 0 bis 1.
    /// </param>
    public void SetVolume(float sliderValue)
    {
        float dB = Mathf.Log10(Mathf.Max(sliderValue, 0.0001f)) * 20f;
        audioMixer.SetFloat(exposedParam, dB);
        
        PlayerPrefs.SetFloat(PREF_KEY, sliderValue);
    }
}
