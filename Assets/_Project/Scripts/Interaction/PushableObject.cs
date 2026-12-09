using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PushableObject : MonoBehaviour
{
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        LockMovement();
    }

    public void LockMovement()
    {
        rb.linearVelocity = new Vector2(
            0f,
            rb.linearVelocity.y
        );

        rb.constraints =
            RigidbodyConstraints2D.FreezePositionX |
            RigidbodyConstraints2D.FreezeRotation;
    }

    public void UnlockMovement()
    {
        rb.constraints =
            RigidbodyConstraints2D.FreezeRotation;
    }

    public void Push(Vector2 direction, float force)
    {
        UnlockMovement();

        rb.AddForce(
            direction * force,
            ForceMode2D.Force
        );
    }
}