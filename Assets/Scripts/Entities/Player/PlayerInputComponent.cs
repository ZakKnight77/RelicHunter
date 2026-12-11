using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Class to easily parse player input's for other component's use, without needing to worry about
/// specific input systems.
/// 
/// This class is not responsible for any rules related to inputs, e.g. can only dodge with stamina - that is
/// all handled within a state machine.
/// </summary>
public class PlayerInputComponent : MonoBehaviour
{
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference lookAction;
    [SerializeField] private InputActionReference sprintAction;
    [SerializeField] private InputActionReference dodgeAction;
    [SerializeField] private InputActionReference attackAction;
    
    public Vector2 GetMoveDirection()
    {
        return moveAction.action.ReadValue<Vector2>();
    }
    public Vector2 GetLookDirection()
    {
        return lookAction.action.ReadValue<Vector2>();
    }
    public bool isSprinting()
    {
        return sprintAction.action.IsPressed();
    }
    public bool isDodging()
    {
        return dodgeAction.action.IsPressed();
    }
    public bool isAttacking()
    {
        return attackAction.action.IsPressed();
    }
}
