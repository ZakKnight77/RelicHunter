using UnityEngine;

public class MovementComponent : MonoBehaviour
{
    [SerializeField] private Entity entity;
    [SerializeField] private Rigidbody rb;

    private Vector2 direction = Vector2.zero;
    private float speedMultiplier = 1f;


    private void FixedUpdate()
    {
        if (entity.GetEntityData() == null)
        {
            return;
        }
        var moveDir = transform.forward * direction.y + transform.right * direction.x;
        // make a copy where y is the same
        var linVel = rb.linearVelocity;
        linVel.x = moveDir.x * entity.GetEntityData().Speed * speedMultiplier * Time.fixedDeltaTime;
        linVel.z = moveDir.z * entity.GetEntityData().Speed * speedMultiplier * Time.fixedDeltaTime;

        rb.linearVelocity = linVel;
    }
    public void SetDirection(Vector2 newDirection)
    {
        direction = newDirection;
        direction.Normalize();
    }
    public void AddSpeedMultiplier(float amt)
    {
        speedMultiplier += amt;
    }
}
