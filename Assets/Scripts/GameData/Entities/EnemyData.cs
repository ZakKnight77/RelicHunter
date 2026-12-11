using UnityEngine;


[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/EnemyData")]
public class EnemyData : EntityData
{
    [Header("Data Saving")]
    public string dataID;

    [Header("Death")]
    public float XPDrop;

    [Header("AI")]
    public float AttackPlayerRange = 3f;
    public float PlayerDetectRange = 20f;
}
