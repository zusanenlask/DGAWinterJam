using UnityEngine;
using UnityEngine.InputSystem;

public class golem : MonoBehaviour
{
    
    [SerializeField] Rigidbody2D rb;

    [Header("Movement")]
    [SerializeField] float speed;
    [SerializeField] float jump;

    [Header("Ground")]
    [SerializeField] LayerMask groundLayer;
    [SerializeField] Transform checkGround;

    private float horizontal;

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(horizontal*speed,rb.linearVelocity.y);
    }


    // Movement
   
    public void Move(InputAction.CallbackContext context)
    {
        horizontal = context.ReadValue<Vector2>().x;
    }

    public void Jump(InputAction.CallbackContext context)
    {
        if (context.performed && IsGrounded())
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jump);
        }
    }
    private bool IsGrounded()
    {
        return Physics2D.OverlapCapsule(checkGround.position, new Vector2(1f, 0.1f), CapsuleDirection2D.Horizontal, 0, groundLayer);
    }
}