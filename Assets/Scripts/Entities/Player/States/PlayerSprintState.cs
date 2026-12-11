using UnityEngine;

public class PlayerSprintState : State
{
    [SerializeField] private Player player;
    [SerializeField] private MovementComponent movementComponent;
    [SerializeField] private PlayerInputComponent inputComponent;
    [SerializeField] private StaminaComponent stamina;
    [SerializeField] private EntityAttackComponent attackComponent;
    [SerializeField] private HealthComponent hp;

    public override void Enter()
    {
        base.Enter();
        // add sprint multiplier
        movementComponent.AddSpeedMultiplier((player.GetEntityData() as PlayerData).SprintSpdIncrease);
        stamina.SetSprint(true);
    }
    public override void Exit()
    {
        base.Exit();
        movementComponent.SetDirection(Vector2.zero);
        // remove speed multiplier on exit
        movementComponent.AddSpeedMultiplier(-(player.GetEntityData() as PlayerData).SprintSpdIncrease);
        stamina.SetSprint(false);
    }
    public override void StateUpdate()
    {

        if (hp.GetCurHealth() <= 0) { Transition.Invoke("Death"); }

        base.StateUpdate();
        movementComponent.SetDirection(inputComponent.GetMoveDirection());

        if (attackComponent.CanAttack() && inputComponent.isAttacking())
        {
            Transition.Invoke("Telegraph");
        }
        if (!inputComponent.isSprinting() || !stamina.CanSprintOnStillSprinting())
        {
            Transition.Invoke("Move");
        }
        if (inputComponent.GetMoveDirection().magnitude == 0)
        {
            Transition.Invoke("Idle");
        }
    }
}
