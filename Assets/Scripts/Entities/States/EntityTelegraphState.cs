using UnityEngine;

// State existing as a brief moment of commitment by the player or enemies before an attack.
public class EntityTelegraphState : State
{
    [SerializeField] private Entity entity;
    private float Timer = 0f;

    public override void Enter()
    {
        Timer = entity.GetEntityData().TelegraphTime;
    }
    public override void StateUpdate()
    {
        if (Timer > 0f)
        {
            Timer -= Time.fixedDeltaTime;
        }
        else
        {
            Transition.Invoke("Attack");
        }
    }
}
