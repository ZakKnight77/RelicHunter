using System.Collections.Generic;
using UnityEngine;

public class GameDataManager : MonoBehaviour
{
    // holds all the game data in one location

    static public GameDataManager Instance;

    [Header("Entities")]
    [SerializeField] private PlayerData playerData;
    [SerializeField] private EnemyData[] enemies;

    [Header("Levels")]
    [SerializeField] private LevelData[] levels;

    public void Awake()
    {
        DontDestroyOnLoad(gameObject);
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public PlayerData GetPlayerData() => playerData;
    
    public EnemyData GetEnemyData(string ID)
    {
        foreach (var enemy in enemies)
        {
            if (enemy.dataID == ID) { return enemy; }
        }
        return null;
    }
    public LevelData GetLvlData(string ID)
    {
        foreach (var level in levels)
        {
            if (level.ID == ID) { return level; }
        }
        return null;
    } 
}
