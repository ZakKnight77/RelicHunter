using UnityEngine;

// component to regulate 
public class EntityAttackComponent : MonoBehaviour
{
    [SerializeField] private Entity entity;
    private float AttackCooldown;

    private void Start()
    {
        entity.dataSet.AddListener(() => { AttackCooldown = entity.GetEntityData().AttackCooldown; });
    }
    private void Update()
    {
        if (AttackCooldown > 0)
        {
            AttackCooldown -= Time.deltaTime;
        }
    }
    public bool CanAttack()
    {
        return AttackCooldown <= 0;
    }
    public void HasAttacked()
    {
        if (entity.GetEntityData() == null) { return; }
        AttackCooldown = entity.GetEntityData().AttackCooldown;
    }
}
