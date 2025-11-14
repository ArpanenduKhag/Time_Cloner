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
    public static List<Vector3> cloneStartPositions = new List<Vector3>();


    void Start()
    {
        recorder = FindAnyObjectByType<MovementRecorder>();
        SceneManager.sceneLoaded += OnSceneLoaded;
    }


    void Update()
    {
        // 💥 MOBILE FULL RESET
        if (MobileInput.Instance != null && MobileInput.Instance.resetRequested)
        {
            MobileInput.Instance.resetRequested = false;
            FullReset(); // SAME AS PC RESET
        }
    
        // 💻 PC FULL RESET
        if (Input.GetKeyDown(KeyCode.R))
            FullReset();
    
        // CLONE CREATION
        if (MobileInput.Instance != null && MobileInput.Instance.cloneRequested)
        {
            MobileInput.Instance.cloneRequested = false;
            TryCreateClone();
        }
    
        if (Input.GetKeyDown(KeyCode.C))
            TryCreateClone();
    }


    public void FullReset()
    {
        for (int i = 0; i < clones.Count; i++)
        {
            if (clones[i] != null)
                Destroy(clones[i]);
        }

        clones.Clear();
        recordings.Clear();
        cloneStartPositions.Clear();
        cloneCount = 0;

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }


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

        cloneStartPositions.Add(recorder.startPosition);

        SpawnClone(newRec, recorder.startPosition);

        cloneCount++;

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }


    void SpawnClone(List<GhostFrame> frames, Vector3 startPos)
    {
        GameObject clone = Instantiate(clonePrefab, startPos, Quaternion.identity);

        CloneController cc = clone.GetComponent<CloneController>();
        cc.playbackFrames = frames;
        cc.ResetPlayback();

        DontDestroyOnLoad(clone);
        clones.Add(clone);
    }


    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        recorder = FindAnyObjectByType<MovementRecorder>();
        recorder.StartRecording();

        for (int i = 0; i < clones.Count; i++)
        {
            GameObject clone = clones[i];
            clone.transform.position = cloneStartPositions[i];

            CloneController cc = clone.GetComponent<CloneController>();
            cc.FindPlayerAgain();
            cc.playbackFrames = recordings[i];
            cc.ResetPlayback();
        }
    }
}
