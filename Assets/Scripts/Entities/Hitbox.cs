using UnityEngine;

/// <summary>
/// Add this script to a game object with a trigger collider.
/// when active 'Hurtboxes' enter the hitbox, deal x damage to player.
/// </summary>
public class Hitbox : MonoBehaviour
{
    [SerializeField] private Entity parentEntity;
    [SerializeField] private HealthComponent healthComponent;

    private bool active = true;

    // return bool is success of hit
    public bool Hit(float Damage)
    {
        if (active)
        {
            healthComponent.Damage(Damage);
            return true;
        }
        return false;
    }
    public bool IsActive()
    {
        return active;
    }
    public void SetActive(bool b)
    {
        active = b;
    }
    // used to avoid self inflicting damage + friendly fire
    public Entity GetParentEntity()
    {
        return parentEntity;
    }
}
