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

    [System.Serializable]
    public class Highscore
    {
        public string name;
        public string highscore;
    }

    [System.Serializable]
    public class Highscores
    {
        public Highscore[] highscores;
    }
    
    public void LoadLevel(int lvl)
    {
        SceneManager.LoadScene(lvl);
    }
    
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

    public void Back()
    {
        mainPage.SetActive(true);
        highscorePage.SetActive(false);
    }

    public void Exit()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
