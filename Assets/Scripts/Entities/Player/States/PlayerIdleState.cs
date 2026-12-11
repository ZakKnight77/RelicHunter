using UnityEngine;

public class PlayerIdleState : State
{
    [SerializeField] private MovementComponent movementComponent;
    [SerializeField] private PlayerInputComponent inputComponent;
    [SerializeField] private EntityAttackComponent attackComponent;
    [SerializeField] private HealthComponent hp;

    public override void Enter()
    {
        base.Enter();
        // make sure direction is none so doesnt move
        movementComponent.SetDirection(Vector3.zero);

    }
    public override void StateUpdate()
    {

        if (hp.GetCurHealth() <= 0) { Transition.Invoke("Death"); }

        base.StateUpdate();

        if (attackComponent.CanAttack() && inputComponent.isAttacking())
        {
            Transition.Invoke("Telegraph");
        }
        if (inputComponent.GetMoveDirection().magnitude != 0)
        {
            Transition.Invoke("Move");
        }
    }
}
