using UnityEngine;
using System.Collections.Generic;

public class CloneController : MonoBehaviour
{
    public List<GhostFrame> playbackFrames;
    private int index = 0;

    private CharacterMotor motor;
    private CharacterMotor playerMotor;

    void Awake()
    {
        motor = GetComponent<CharacterMotor>();
        FindPlayerAgain();
    }

    public void FindPlayerAgain()
    {
        GameObject p = GameObject.FindWithTag("Player");
        if (p != null)
            playerMotor = p.GetComponent<CharacterMotor>();
    }

    public void ResetPlayback()
    {
        index = 0;
        motor.inputHorizontal = 0f;
        motor.inputJumpPressed = false;
        motor.inputJumpHeld = false;
    }

    void FixedUpdate()
    {
        if (playbackFrames == null || playbackFrames.Count == 0) return;
        if (index >= playbackFrames.Count) return;

        GhostFrame f = playbackFrames[index];

        float horiz = f.horizontal;

        // Anti-crush protection
        if (playerMotor != null && playerMotor.InCrushDanger())
            horiz = 0f;

        motor.inputHorizontal = horiz;
        motor.inputJumpPressed = f.jumpPressed;
        motor.inputJumpHeld = f.jumpHeld;

        index++;
    }
}
