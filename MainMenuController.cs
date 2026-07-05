using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public void StartSimulation()
    {
        SceneManager.LoadScene("SimulationScene");
    }

    public void OptionsMenu()
    {
        SceneTracker.PreviousScene = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene("OptionsMenu");
        SceneManager.LoadScene("OptionsMenu");
    }

    public void QuitApplication()
    {
        Application.Quit();
        Debug.Log("Quit Pressed");
    }
}