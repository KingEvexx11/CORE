using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    private bool _isPaused;

    [SerializeField] private GameObject _pauseMenu;
    public void Pause()
    {
        _isPaused = true;
        _pauseMenu.SetActive(true);

        Time.timeScale = 0;
    }

    public void TriggerPause(InputAction.CallbackContext ctx)
    {
        Pause();
    }

    public void TriggerResume(InputAction.CallbackContext ctx)
    {
        Resume();
    }

    public void Resume()
    {
        _isPaused = false;
        _pauseMenu.SetActive(false);

        Time.timeScale = 1;
    }

    public void Toggle()
    {
        _isPaused = !_isPaused;
        _pauseMenu.SetActive(_isPaused);
        Debug.Log("is Paused = " + _isPaused);

        Time.timeScale = _isPaused ? 0 : 1;
    }

    public void Quit()
    {
        Debug.Log("Quiting!");
        Application.Quit();
    }

    public void LoadLevel(string sceneName)
    {
        
        Debug.Log("Loading Scene " + sceneName);
        SceneManager.LoadScene(sceneName);
    }

    public void ResetLevel()
    {
        Time.timeScale = 1f;
        Debug.Log("Reseting Level");
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

}
