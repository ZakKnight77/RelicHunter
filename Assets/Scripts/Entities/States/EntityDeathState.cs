using UnityEngine;

public class EntityDeathState : State
{
    [SerializeField] private Entity entity;
    [SerializeField] private Hitbox hBox;
    [SerializeField] private Collider ncollider;
    [SerializeField] private bool doRemove = false;
    [SerializeField] private bool doCompleteLevel = false;  // used for bosses
    [SerializeField] private HealthComponent hp;

    private float DeathTime = 0.5f;
    private float Timer = 0f;

    public override void Enter()
    {
        hBox.SetActive(false);
        Timer = DeathTime;
    }
    // if brought back to life -- e.g. player
    public override void Exit()
    {
        ncollider.enabled = true;
        hBox.enabled = true;
    }
    public override void StateUpdate()
    {
        if (hp.GetCurHealth() <= 0) { Transition.Invoke("Death"); }

        if (Timer > 0)
        {
            Timer -= Time.deltaTime;

            if (Timer <= 0)
            {
                Die();
            }
        }
    }
    private void Die()
    {
        ncollider.enabled = false;

        if (doRemove)
        {
            Destroy(entity.gameObject);
        }
        if (entity is Player)
        {
            GameStateManager.Instance.ChangeState("Death");
        }
        if (doCompleteLevel)
        {
            LevelManager.Instance.CompletedLevel();
            GameStateManager.Instance.ChangeState("LevelSelect");
        }
    }
}
