using UnityEngine;


[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/PlayerData")]
public class PlayerData : EntityData
{
    [Header("Stamina")]
    public float Stamina;  // e.g max stamina
    public float DodgeStaminaCost;
    public float InSprintStamCost = 4f;  // when running out of stamina during sprinting
    public float EnterSprintStamCost = 30f;  // to start sprinting
    public float SprintStaminaCost;  // per second
    public float NaturalStaminaIncrease = 3f;

    [Header("Movement")]
    public float SprintSpdIncrease = 1.5f;
    public float CameraSensitivity = 1.5f;

    [Header("Dodging")]
    public float DodgeSpdIncrease = 2.0f;
    public float DodgeTime = 0.2f;

}
