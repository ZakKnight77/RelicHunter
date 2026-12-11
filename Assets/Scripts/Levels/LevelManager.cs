using System;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    [SerializeField] private string[] levelsInOrder;
    [SerializeField] private int defaultUnlocked = 1;

    private int unlockedLevel;

    private void Awake()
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
    private void Start()
    {
        unlockedLevel = defaultUnlocked;
    }
    // call from inside the level e.g. when all relics collected
    // call before loading a new level!
    public void CompletedLevel()
    {
        string curLvlID = GameStateManager.Instance.GetNextLevelToLoad();
        int idx = Array.IndexOf(levelsInOrder, curLvlID);
        // if the level is the current level, advance
        if (idx == unlockedLevel)
        {
            unlockedLevel = Math.Clamp(unlockedLevel + 1, 0, levelsInOrder.Length-1);
        }
    }
    public string[] GetUnlockedLevels()
    {
        List<string> levels = new List<string>();

        for (int i = 0; i <= unlockedLevel; i++)
        {
            levels.Add(levelsInOrder[i]);
        }

        return levels.ToArray();
    }

}
