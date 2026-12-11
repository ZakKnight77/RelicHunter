using UnityEngine;

public class PlayerMoveState : State
{
    [SerializeField] private MovementComponent movementComponent;
    [SerializeField] private PlayerInputComponent inputComponent;
    [SerializeField] private StaminaComponent stamina;
    [SerializeField] private EntityAttackComponent attackComponent;
    [SerializeField] private HealthComponent hp;

    public override void Exit()
    {
        base.Exit();
        movementComponent.SetDirection(Vector2.zero);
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
        if (inputComponent.isSprinting() && stamina.CanSprintOnNotSprinting())
        {
            Transition.Invoke("Sprint");
        }
        if (inputComponent.GetMoveDirection().magnitude == 0)
        {
            Transition.Invoke("Idle");
        }
        if (inputComponent.isDodging() && stamina.CanDodge())
        {
            Transition.Invoke("Dodge");
        }
    }
}
