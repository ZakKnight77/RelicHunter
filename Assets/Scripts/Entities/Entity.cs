using UnityEngine;
using UnityEngine.Events;


[DefaultExecutionOrder(100000)]
public class Entity : MonoBehaviour
{
    public UnityEvent dataSet = new UnityEvent();

    [SerializeField] private EntityData data;

    virtual public void Start()
    {
        if (data != null)
        {
            SetEntityData(data);
        }
    }
    public void SetEntityData(EntityData newData)
    {
        data = newData;
        dataSet.Invoke();
    }
    public virtual EntityData GetEntityData() { return data; }
}
