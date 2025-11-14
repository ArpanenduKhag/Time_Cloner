using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 10f;

    public Transform groundCheckLeft;
    public Transform groundCheckRight;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private float moveInput;
    private bool jumpRequested;

    private float groundRadius = 0.12f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // 🎮 PC Keyboard input
        float keyboardInput = Input.GetAxisRaw("Horizontal");
        bool kbJump = Input.GetKeyDown(KeyCode.Space);

        // 📱 Mobile input from UI
        float mobileHorizontal = MobileInput.Instance != null ? MobileInput.Instance.horizontal : 0f;
        bool mobileJump = MobileInput.Instance != null && MobileInput.Instance.jumpRequested;

        // Combine both (mobile overrides keyboard)
        moveInput = Mathf.Abs(mobileHorizontal) > 0 ? mobileHorizontal : keyboardInput;

        if (kbJump || mobileJump)
            jumpRequested = true;

        // Consume jump from mobile input
        if (MobileInput.Instance != null)
            MobileInput.Instance.jumpRequested = false;
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);

        if (jumpRequested && IsGrounded())
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        jumpRequested = false;
    }

    bool IsGrounded()
    {
        bool groundedLeft = Physics2D.OverlapCircle(groundCheckLeft.position, groundRadius, groundLayer);
        bool groundedRight = Physics2D.OverlapCircle(groundCheckRight.position, groundRadius, groundLayer);

        return groundedLeft || groundedRight;
    }
}
