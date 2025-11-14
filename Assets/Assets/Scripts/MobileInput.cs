using UnityEngine;

public class MobileInput : MonoBehaviour
{
    public static MobileInput Instance;

    [HideInInspector] public float horizontal = 0f;

    [HideInInspector] public bool jumpPressed = false; // one frame
    [HideInInspector] public bool jumpHeld = false;     // continuous

    [HideInInspector] public bool cloneRequested = false;
    [HideInInspector] public bool resetRequested = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // ------------------------------
    // Movement
    // ------------------------------
    public void HoldLeft()  => horizontal = -1f;
    public void HoldRight() => horizontal = 1f;
    public void StopMoving() => horizontal = 0f;

    // ------------------------------
    // Jump
    // ------------------------------
    public void JumpDown()
    {
        jumpPressed = true;  // one frame
        jumpHeld = true;     // held
    }

    public void JumpUp()
    {
        jumpHeld = false;
    }

    // ------------------------------
    // Clone + Reset buttons
    // ------------------------------
    public void PressClone() => cloneRequested = true;
    public void PressReset()
    {
        resetRequested = true;
    }
    // Reset single-frame events
    void LateUpdate()
    {
        jumpPressed = false;
    }
}
