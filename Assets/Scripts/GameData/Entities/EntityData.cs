using System;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.U2D.Animation;


[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/EntityData")]
[Serializable]
public class EntityData : ScriptableObject
{
    [Header("Visuals")]
    public SpriteLibraryAsset spriteLibrary;
    public Vector3 assetOffset;

    [Header("Stats")]
    public float Health;
    public float Damage;

    [Header("Combat")]
    public float TelegraphTime = 0.5f;
    public float AttackTime = 0.2f;
    public float AttackMoveMultiplier = -1f;  // for adding a little bit of movement during an attack
    public float AttackCooldown = 1f;

    [Header("Movement")]
    public float Speed;
}
