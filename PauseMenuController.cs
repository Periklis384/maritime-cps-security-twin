using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuController : MonoBehaviour
{
    #region VARIABLES
    public GameObject pauseMenuUI;
    public PlayerMovement playerMovementScript;
    private bool isPaused = false;
    #endregion

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }

    public void TogglePause()
    {
        isPaused = !isPaused;
        pauseMenuUI.SetActive(isPaused);
        Time.timeScale = isPaused ? 0 : 1;

        if (playerMovementScript != null)
            playerMovementScript.enabled = !isPaused;

        Cursor.lockState = isPaused ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = isPaused;
    }

    public void Resume()
    {
        isPaused = false;

        // Hide pause menu
        pauseMenuUI.SetActive(false);

        // Resume game time
        Time.timeScale = 1;

        // Re-enable player controls
        if (playerMovementScript != null)
            playerMovementScript.enabled = true;

        // Lock and hide cursor for FPS control
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void Restart()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("MainMenu");
    }

    public void OptionsMenu()
    {
        SceneTracker.PreviousScene = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene("OptionsMenu");
        SceneManager.LoadScene("OptionsMenu");
    }
}