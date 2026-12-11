using UnityEngine;

public class PlayerDodgeState : State
{
    [SerializeField] private Player player;
    [SerializeField] private PlayerInputComponent input;
    [SerializeField] private MovementComponent movement;
    [SerializeField] private StaminaComponent stamina;

    private float Timer = 1.5f;

    public override void Enter()
    {
        base.Enter();
        // add sprint multiplier
        movement.AddSpeedMultiplier((player.GetEntityData() as PlayerData).DodgeSpdIncrease);
        Timer = (player.GetEntityData() as PlayerData).DodgeTime;
        movement.SetDirection(input.GetMoveDirection());  // lock direction now
        stamina.HasDodged();
    }
    public override void Exit()
    {
        base.Exit();
        movement.SetDirection(Vector2.zero);
        // remove speed multiplier on exit
        movement.AddSpeedMultiplier(-(player.GetEntityData() as PlayerData).DodgeSpdIncrease);
    }
    public override void StateUpdate()
    {
        base.StateUpdate();

        if (Timer > 0)
        {
            Timer -= Time.deltaTime;
        }
        else
        {
            Transition.Invoke("Idle");
        }
    }
}
