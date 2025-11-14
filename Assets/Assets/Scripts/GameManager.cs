using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    private void Awake()
    {
        // Simple Singleton
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Update()
    {
        // Reset Level (R key)
        if (Input.GetKeyDown(KeyCode.R))
        {
            ResetLevel();
        }

        // ESC (Exit Play Mode in Editor or Quit in build)
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            #if UNITY_EDITOR
                        UnityEditor.EditorApplication.isPlaying = false;
            #else
                        Application.Quit();
            #endif
        }

        if (MobileInput.Instance != null && MobileInput.Instance.resetRequested)
        {
            MobileInput.Instance.resetRequested = false;
            ResetLevel();
        }

    }

    public void ResetLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
