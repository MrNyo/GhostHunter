using System;
using Unity.Behavior;
using UnityEngine;

public class GameLogik : MonoBehaviour
{
    [SerializeField] private GameObject[] enemies;
    private GameObject[] _spawns;
    private GameObject[] _trapperspawns;
    
    private void Start()
    {
        _spawns = GameObject.FindGameObjectsWithTag("Spawn");
        _trapperspawns = GameObject.FindGameObjectsWithTag("CornerSpawn");
    }

    private void SpawnEnemies()
    {
        int randomEnemySpawn = UnityEngine.Random.Range(0, 2);
        
    }
}
