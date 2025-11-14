using UnityEngine;
using System.Collections.Generic;

public class MovementRecorder : MonoBehaviour
{
    public List<GhostFrame> frames = new List<GhostFrame>();
    public Vector3 startPosition;

    private CharacterMotor motor;

    void Awake()
    {
        motor = GetComponent<CharacterMotor>();
    }

    public void StartRecording()
    {
        frames.Clear();
        startPosition = transform.position;
    }

    void FixedUpdate()
    {
        // Record physics-frame-perfect inputs
        frames.Add(new GhostFrame
        {
            horizontal = motor.inputHorizontal,
            jumpPressed = motor.inputJumpPressed,
            jumpHeld = motor.inputJumpHeld
        });
    }
}
