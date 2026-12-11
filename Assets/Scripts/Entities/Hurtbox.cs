using System.Collections.Generic;
using UnityEngine;

public class Hurtbox : MonoBehaviour
{
    [SerializeField] private Entity parentEntity;
    private List<Hitbox> hitboxes = new List<Hitbox>();

    // add hitbox ref if inside range
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Hitbox"))
        {
            return;
        }
        if (!hitboxes.Contains(other.GetComponent<Hitbox>()) && 
            other.GetComponent<Hitbox>().GetParentEntity() != parentEntity)  // stop self affliction
        {
            hitboxes.Add(other.GetComponent<Hitbox>());
            //Debug.Log("Add hitbox");
        }
    }
    // remove hitbox if left range
    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Hitbox"))
        {
            return;
        }
        if (hitboxes.Contains(other.GetComponent<Hitbox>()))
        {
            //Debug.Log("Remove hitbox");
            hitboxes.Remove(other.GetComponent<Hitbox>());
        }
    }
    public void AttackNearHitboxes()
    {
        foreach (Hitbox h in hitboxes)
        {
            if (h == null) { continue; }
            h.Hit(parentEntity.GetEntityData().Damage);
        }
    }
}
