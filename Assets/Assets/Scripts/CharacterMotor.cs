using UnityEngine;

public class CharacterMotor : MonoBehaviour
{
    [Header("Movement Settings")]
    public float speed = 5f;
    public float jumpForce = 10f;

    [Header("Ground Check")]
    public Transform groundCheckLeft;
    public Transform groundCheckRight;
    public LayerMask groundLayer;
    public LayerMask objectLayer;
    private float groundRadius = 0.12f;

    private Rigidbody2D rb;

    // Inputs (assigned externally)
    [HideInInspector] public float inputHorizontal;
    [HideInInspector] public bool inputJumpPressed;
    [HideInInspector] public bool inputJumpHeld;

    // Crush detection
    public bool touchingWallLeft;
    public bool touchingWallRight;
    public bool touchingObject;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.freezeRotation = true;
    }

    void FixedUpdate()
    {
        UpdateCrushChecks();

        // Horizontal movement
        rb.linearVelocity = new Vector2(inputHorizontal * speed, rb.linearVelocity.y);

        // Jump action
        if (inputJumpPressed && IsGrounded())
        {
           rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

    }

    // --------------------------
    // WALL + OBJECT CHECKS
    // --------------------------
    void UpdateCrushChecks()
    {
        // Wall touching detection
        touchingWallLeft = Physics2D.OverlapCircle(groundCheckLeft.position, groundRadius, groundLayer);
        touchingWallRight = Physics2D.OverlapCircle(groundCheckRight.position, groundRadius, groundLayer);

        // Object touching detection
        touchingObject = 
            Physics2D.OverlapCircle(groundCheckLeft.position, groundRadius, objectLayer) ||
            Physics2D.OverlapCircle(groundCheckRight.position, groundRadius, objectLayer);
    }

    // --------------------------
    // CRUSH DANGER: Wall + Box
    // --------------------------
    public bool InCrushDanger()
    {
        bool touchingWall = touchingWallLeft || touchingWallRight;
        return touchingWall && touchingObject;
    }

    public bool IsGrounded()
    {
        bool leftGround = Physics2D.OverlapCircle(groundCheckLeft.position, groundRadius, groundLayer);
        bool rightGround = Physics2D.OverlapCircle(groundCheckRight.position, groundRadius, groundLayer);

        bool leftObj = Physics2D.OverlapCircle(groundCheckLeft.position, groundRadius, objectLayer);
        bool rightObj = Physics2D.OverlapCircle(groundCheckRight.position, groundRadius, objectLayer);

        return leftGround || rightGround || leftObj || rightObj;
    }
}
