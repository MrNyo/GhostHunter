using System;
using Unity.Behavior;
using UnityEngine;

public class GameLogik : MonoBehaviour
{
    [SerializeField] private GameObject[] enemies;
    private GameObject[] _spawns;
    private GameObject[] _trapperspawns;
    
    /// <summary>
    /// Sucht beim Start alle normalen Spawnpunkte sowie alle Eck-Spawnpunkte
    /// für den Trapper in der aktuellen Szene.
    /// </summary>
    private void Start()
    {
        _spawns = GameObject.FindGameObjectsWithTag("Spawn");
        _trapperspawns = GameObject.FindGameObjectsWithTag("CornerSpawn");
        SpawnEnemies();
    }

    /// <summary>
    /// Wählt ein zufälliges Gegner-Prefab und erzeugt es an einem passenden Spawnpunkt.
    /// Trapper werden ausschließlich an Eck-Spawnpunkten erzeugt.
    /// </summary>
    private void SpawnEnemies()
    {
        int randomEnemySpawn = UnityEngine.Random.Range(0, 2);
        
        if (enemies[randomEnemySpawn].transform.name == "Trapper")
        {
            int randomSpawn = UnityEngine.Random.Range(0, _trapperspawns.Length - 1);
            Instantiate(enemies[randomEnemySpawn], _trapperspawns[randomSpawn].transform.position, Quaternion.identity);
        }
        else
        {
            int randomSpawn = UnityEngine.Random.Range(0, _spawns.Length - 1);
            Instantiate(enemies[randomEnemySpawn], _spawns[randomSpawn].transform.position, Quaternion.identity);
        }
        

    }

    /// <summary>
    /// Prüft, ob der aktuelle Gegner entfernt wurde, und erzeugt in diesem Fall einen neuen Gegner.
    /// </summary>
    private void Update()
    {
        if (GameObject.FindGameObjectWithTag("Enemy") == null)
        {
            SpawnEnemies();
        }
    }
}
