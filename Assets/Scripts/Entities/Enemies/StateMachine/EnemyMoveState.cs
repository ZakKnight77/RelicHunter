using UnityEngine;

public class EnemyMoveState : State
{
    [SerializeField] private Enemy enemy;
    [SerializeField] private EnemyNavigator nav;
    [SerializeField] private MovementComponent movementComponent;
    [SerializeField] private EntityAttackComponent attackCmp;
    [SerializeField] private HealthComponent hp;

    public override void Exit()
    {
        movementComponent.SetDirection(Vector3.zero);
    }
    public override void StateUpdate()
    {
        if (hp.GetCurHealth() <= 0) { Transition.Invoke("Death"); }

        if (enemy.GetEntityData() == null) { return; }

        // if player exists and in range
        if (enemy.GetTargetPlayer() != null && 
            (enemy.GetTargetPlayer().transform.position - transform.position).magnitude <= 
            (enemy.GetEntityData() as EnemyData).PlayerDetectRange)
        {
            nav.SetTargetPosition(enemy.GetTargetPlayer().transform.position);
        }

        // set direction
        movementComponent.SetDirection((enemy.transform.position - nav.GetNextPoint()).normalized);

        var dist = enemy.GetTargetPlayer().transform.position - enemy.transform.position;
        var data = enemy.GetEntityData() as EnemyData;

        // attack player if really close
        if (dist.magnitude < data.AttackPlayerRange)
        {
            if (!attackCmp.CanAttack())
            {
                Transition.Invoke("Idle");
            }
            else
            {
                Transition.Invoke("Telegraph");
            }
        }
        // return to idle if far away
        if (dist.magnitude > data.PlayerDetectRange || nav.HasReachedTarget())
        {
            Transition.Invoke("Idle");
        }
    }
}
