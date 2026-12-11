using UnityEngine;

public class EntityAttackState : State
{
    [SerializeField] private Entity entity;
    [SerializeField] private Hurtbox hurtbox;
    [SerializeField] private MovementComponent movement;
    [SerializeField] private EntityAttackComponent attackCmp;
    private float Timer = 0f;

    public override void Enter()
    {
        base.Enter();
        hurtbox.AttackNearHitboxes();
        Timer = entity.GetEntityData().AttackTime;
        // set movement
        movement.SetDirection(Vector2.up);
        movement.AddSpeedMultiplier(entity.GetEntityData().AttackMoveMultiplier);
        attackCmp.HasAttacked();
    }
    public override void Exit()
    {
        base.Exit();
        // reset movement
        movement.SetDirection(Vector2.zero);
        movement.AddSpeedMultiplier(-entity.GetEntityData().AttackMoveMultiplier);
    }
    public override void StateUpdate()
    {
        base.StateUpdate();
        if (Timer > 0f)
        {
            Timer -= Time.deltaTime;
        }
        else
        {
            // return to idle when attack is over
            Transition.Invoke("Idle");
        }
    }
}
