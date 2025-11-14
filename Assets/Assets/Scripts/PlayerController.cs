using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private CharacterMotor motor;

    void Awake()
    {
        motor = GetComponent<CharacterMotor>();
    }

    void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        bool jumpPressed = Input.GetKeyDown(KeyCode.Space);
        bool jumpHeld = Input.GetKey(KeyCode.Space);

        // -------------------------
        // MOBILE INPUT (only override if active)
        // -------------------------
        if (MobileInput.Instance != null)
        {
            // Only override if player actually pressed mobile button
            if (MobileInput.Instance.horizontal != 0f)
                horizontal = MobileInput.Instance.horizontal;

            if (MobileInput.Instance.jumpPressed)
                jumpPressed = true;

            if (MobileInput.Instance.jumpHeld)
                jumpHeld = true;
        }

        motor.inputHorizontal = horizontal;
        motor.inputJumpPressed = jumpPressed;
        motor.inputJumpHeld = jumpHeld;

        if (MobileInput.Instance != null)
            MobileInput.Instance.jumpPressed = false;
    }
}
