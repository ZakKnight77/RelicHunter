using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayingState : State
{
    public override async void Enter()
    {
        await SceneManager.LoadSceneAsync("MainScene");  // load the level scene

        // then load the level
        string lvlToLoadID = GameStateManager.Instance.GetNextLevelToLoad();
        LevelData lvlToLoad = GameDataManager.Instance.GetLvlData(lvlToLoadID);
        if (lvlToLoad == null)
        {
            Debug.LogError("Level to load should not be null on entering game state");
            return;
        }
        // gets the parent of the level
        Transform worldBasePrefab = GameObject.FindGameObjectWithTag("LevelParent").transform;
        GameObject lvl = Instantiate(lvlToLoad.levelPrefab, worldBasePrefab, false);

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
        {
            p.transform.position = lvlToLoad.playerSpawn;
        }

        RelicManager relicManager = FindAnyObjectByType<RelicManager>();
        if (relicManager != null && lvlToLoad.levelType == LevelData.LevelType.RELIC) 
        {
            relicManager.StartRelicCollecting();
            return; 
        }
    }
}
