using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class CloneManager : MonoBehaviour
{
    public GameObject clonePrefab;
    public static int maxClones = 5;

    private MovementRecorder recorder;

    public static int cloneCount = 0;
    public static List<List<GhostFrame>> recordings = new List<List<GhostFrame>>();
    public static List<GameObject> clones = new List<GameObject>();

    void Start()
    {
        recorder = FindAnyObjectByType<MovementRecorder>();
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void Update()
    {        
        if (MobileInput.Instance != null && MobileInput.Instance.cloneRequested)
        {
            MobileInput.Instance.cloneRequested = false;
            TryCreateClone();
        }


        // C = Time-loop clone
        if (Input.GetKeyDown(KeyCode.C))
        {
            TryCreateClone();
        }

        // R = Full game reset (destroy everything)
        if (Input.GetKeyDown(KeyCode.R))
        {
            FullReset();
        }
        
    }

    // HARD RESET: Destroy all clones & recordings
    public void FullReset()
    {
        for (int i = 0; i < clones.Count; i++)
        {
            if (clones[i] != null)
                Destroy(clones[i]);
        }

        clones.Clear();
        recordings.Clear();
        cloneCount = 0;

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // C key logic: create clone + loop reset
    void TryCreateClone()
    {
        if (cloneCount >= maxClones)
        {
            Debug.Log("❌ MAX CLONES REACHED");
            return;
        }

        if (recorder.frames.Count == 0)
        {
            Debug.LogWarning("⚠ No movement recorded.");
            return;
        }

        List<GhostFrame> newRec = new List<GhostFrame>(recorder.frames);
        recordings.Add(newRec);

        SpawnClone(newRec);

        cloneCount++;

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void SpawnClone(List<GhostFrame> frames)
    {
        GameObject clone = Instantiate(clonePrefab, frames[0].position, Quaternion.identity);

        CloneController cc = clone.GetComponent<CloneController>();
        cc.playbackFrames = frames;
        cc.ResetPlayback();

        DontDestroyOnLoad(clone);
        clones.Add(clone);
    }

    // After scene reload, restore clones & restart recording
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        recorder = FindAnyObjectByType<MovementRecorder>();
        recorder.StartRecording();

        for (int i = 0; i < clones.Count; i++)
        {
            GameObject clone = clones[i];
            List<GhostFrame> path = recordings[i];

            clone.transform.position = path[0].position;

            CloneController cc = clone.GetComponent<CloneController>();
            cc.playbackFrames = path;
            cc.ResetPlayback();
        }
    }
}
