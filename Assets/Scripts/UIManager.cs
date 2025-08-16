using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public GameObject PausePanel;

   
    public static UIManager Instance;

    // ✅ Pause flag for other scripts to check
    public static bool IsPaused { get; private set; } = false;

    private void Awake()
    {
        Instance = this;
    }

    public void PauseButtonPressed()
    {
        PausePanel.SetActive(true);
        Time.timeScale = 0f;
        IsPaused = true;
        
    }

    public void Resume()
    {
        PausePanel.SetActive(false);
        Time.timeScale = 1f;
        IsPaused = false;
    }

    public void Restart()
    {
     
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        Time.timeScale = 1f;
        IsPaused = false;
    }

    public void Exit()
    {
        
        SceneManager.LoadScene("MainMenu");
        Time.timeScale = 1f;
        IsPaused = false;

    }
}
