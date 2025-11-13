using UnityEngine;
using System.Collections.Generic;

public class MovementRecorder : MonoBehaviour
{
    public List<GhostFrame> frames = new List<GhostFrame>();
    private bool isRecording = false;

    void Start()
    {
        StartRecording();
    }

    public void StartRecording()
    {
        frames.Clear();
        isRecording = true;
    }

    public List<GhostFrame> StopAndReturn()
    {
        isRecording = false;

        List<GhostFrame> copy = new List<GhostFrame>(frames);
        frames.Clear();

        return copy;
    }

    void Update()
    {
        if (isRecording)
        {
            frames.Add(new GhostFrame
            {
                position = transform.position
            });
        }
    }
}
