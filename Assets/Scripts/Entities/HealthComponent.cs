using UnityEngine;
using UnityEngine.Events;

public class HealthComponent : MonoBehaviour
{
    public UnityEvent<float, float> HealthChanged = new UnityEvent<float, float>();

    [SerializeField] private Entity entity;
    private float CurHp = 1f;

    private void Start()
    {
        entity.dataSet.AddListener(OnDataSet);
    }
    public void Damage(float amt)
    {
        CurHp -= amt;
        CurHp = Mathf.Max(CurHp, 0);
        HealthChanged.Invoke(CurHp, GetMaxHealth());
    }
    public void Heal(float amt)
    {
        CurHp += amt;
        CurHp = Mathf.Min(CurHp, GetMaxHealth());
        HealthChanged.Invoke(CurHp, GetMaxHealth());
    }
    public float GetCurHealth()
    {
        return CurHp;
    }
    public float GetMaxHealth()
    {
        if (entity.GetEntityData() == null) { return 0f; }
        return entity.GetEntityData().Health;
    }
    private void OnDataSet()
    {
        CurHp = GetMaxHealth();
        HealthChanged.Invoke(CurHp, GetMaxHealth());
    }
}
