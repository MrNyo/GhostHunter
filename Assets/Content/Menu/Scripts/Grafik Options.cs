using UnityEngine;
using UnityEngine.UI;

public class GrafikOptions : MonoBehaviour
{
    public Toggle fullscreenTog;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        fullscreenTog.isOn = Screen.fullScreen;
    }

    public void Low()
    {
        QualitySettings.SetQualityLevel(0, true);
    }

    public void Medium()
    {
        QualitySettings.SetQualityLevel(1, true);
        Debug.Log(QualitySettings.GetQualityLevel());
        
    }

    public void High()
    {
        QualitySettings.SetQualityLevel(2, true);
        Debug.Log(QualitySettings.GetQualityLevel());
    }

    public void FullScreen()
    {
        Screen.fullScreen = fullscreenTog.isOn;
    }
}
