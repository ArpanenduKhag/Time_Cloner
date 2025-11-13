using UnityEngine;
using System.Collections.Generic;

public class CloneController : MonoBehaviour
{
    public List<GhostFrame> playbackFrames;
    private int index = 0;

    public void ResetPlayback()
    {
        index = 0;
        if (playbackFrames != null && playbackFrames.Count > 0)
            transform.position = playbackFrames[0].position;
    }

    void Update()
    {
        if (playbackFrames == null || playbackFrames.Count == 0) return;
        if (index >= playbackFrames.Count) return;

        transform.position = playbackFrames[index].position;
        index++;
    }
}
