using UnityEngine;

public class ResetButton : MonoBehaviour
{
    public void PressReset()
    {
        if (MobileInput.Instance != null)
            MobileInput.Instance.resetRequested = true;
    }
}
