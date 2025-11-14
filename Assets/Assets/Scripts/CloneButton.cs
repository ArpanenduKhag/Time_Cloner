using UnityEngine;

public class CloneButton : MonoBehaviour
{
    public void PressClone()
    {
        if (MobileInput.Instance != null)
            MobileInput.Instance.cloneRequested = true;
    }
}
