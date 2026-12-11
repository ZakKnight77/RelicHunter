using UnityEngine;

public class EnemyIdleState : State
{
    [SerializeField] private Enemy enemy;
    [SerializeField] private EntityAttackComponent attackCmp;
    [SerializeField] private HealthComponent hp;

    public override void StateUpdate()
    {
        if (hp.GetCurHealth() <= 0) { Transition.Invoke("Death"); }

        if (enemy.GetTargetPlayer() == null || enemy.GetEntityData() == null)
        {
            return;
        }
        var dist = enemy.GetTargetPlayer().transform.position - enemy.transform.position;
        var data = enemy.GetEntityData() as EnemyData;

        // attack player if really close
        if (dist.magnitude <= data.AttackPlayerRange && attackCmp.CanAttack())
        {
            Transition.Invoke("Telegraph");
        }
        // chase player if else
        else if (dist.magnitude <= data.PlayerDetectRange && dist.magnitude > data.AttackPlayerRange)
        {
            Transition.Invoke("Move");
        }
    }
}
