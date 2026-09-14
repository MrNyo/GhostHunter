using System;
using TMPro;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class MainMenu : MonoBehaviour
{

    public TextAsset jsonFile;
    [SerializeField] private TextMeshProUGUI highscoreLabel;
    [SerializeField] private GameObject mainPage;
    [SerializeField] private GameObject highscorePage;
    private TextMeshPro highscoreText;

    /// <summary>
    /// Speichert einen einzelnen Highscore-Eintrag mit Spielername und Punktzahl.
    /// </summary>
    [System.Serializable]
    public class Highscore
    {
        public string name;
        public string highscore;
    }

    /// <summary>
    /// Fasst mehrere Highscore-Einträge zusammen, damit sie mit JsonUtility
    /// als ein Objekt serialisiert und deserialisiert werden können.
    /// </summary>
    [System.Serializable]
    public class Highscores
    {
        public Highscore[] highscores;
    }
    
    /// <summary>
    /// Lädt die Unity-Szene mit dem angegebenen Build-Index.
    /// </summary>
    /// <param name="levelIndex">
    /// Der Build-Index der zu ladenden Szene.
    /// </param>
    public void LoadLevel(int lvl)
    {
        SceneManager.LoadScene(lvl);
    }
    
    /// <summary>
    /// Öffnet die Highscore-Seite und stellt die im JSON-TextAsset gespeicherten
    /// Highscore-Einträge in der Benutzeroberfläche dar.
    /// </summary>
    public void LoadHighscore()
    {
        mainPage.SetActive(false);
        highscorePage.SetActive(true);

        Highscores highscoresInJson = JsonUtility.FromJson<Highscores>(jsonFile.text);

        string textBoxtext = "";
        foreach (var score in highscoresInJson.highscores)
        {
            textBoxtext += "Name: " + score.name + "    Score: " + score.highscore + "\n";
        }

        highscoreLabel.text = textBoxtext;
    }

    /// <summary>
    /// Kehrt von der Highscore-Seite zur Hauptmenü-Seite zurück.
    /// </summary>
    public void Back()
    {
        mainPage.SetActive(true);
        highscorePage.SetActive(false);
    }

    /// <summary>
    /// Beendet das Spiel. Im Unity Editor wird stattdessen der Play-Modus beendet.
    /// </summary>
    public void Exit()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
