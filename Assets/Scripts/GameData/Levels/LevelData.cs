using UnityEngine;


// A level is any loaded area, e.g the home, relic levels and the boss fight level
[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/LevelData")]
public class LevelData : ScriptableObject
{
    public enum LevelType
    {
        HUB,
        RELIC,
        BOSS
    }

    public string ID;  // unique identifier
    public string DisplayName;
    public LevelType levelType;
    public GameObject levelPrefab;  //  the path to the level to load
    public Vector3 playerSpawn = Vector3.zero;

}
