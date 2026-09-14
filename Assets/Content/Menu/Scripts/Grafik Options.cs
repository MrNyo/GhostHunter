using UnityEngine;
using UnityEngine.UI;

public class GrafikOptions : MonoBehaviour
{
    /// <summary>
    /// Stellt die Grafikqualität auf die im Projekt definierte niedrige Qualitätsstufe ein.
    /// </summary>
    public void Low()
    {
        QualitySettings.SetQualityLevel(0, true);
    }

    /// <summary>
    /// Stellt die Grafikqualität auf die im Projekt definierte mittlere Qualitätsstufe ein.
    /// </summary>
    public void Medium()
    {
        QualitySettings.SetQualityLevel(1, true);
    }

    /// <summary>
    /// Stellt die Grafikqualität auf die im Projekt definierte hohe Qualitätsstufe ein.
    /// </summary>
    public void High()
    {
        QualitySettings.SetQualityLevel(2, true);
    }

}
