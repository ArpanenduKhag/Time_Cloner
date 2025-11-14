using UnityEngine;

public class MobileInput : MonoBehaviour
{
    public static MobileInput Instance;

    [HideInInspector] public float horizontal = 0f;
    [HideInInspector] public bool jumpRequested = false;
    [HideInInspector] public bool cloneRequested = false;
    [HideInInspector] public bool resetRequested = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void HoldLeft() => horizontal = -1f;
    public void HoldRight() => horizontal = 1f;
    public void StopMoving() => horizontal = 0f;

    public void PressJump() => jumpRequested = true;
    public void PressClone() => cloneRequested = true;
    public void PressReset() => resetRequested = true;
}
