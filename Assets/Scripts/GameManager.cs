using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{

    public static GameManager instance;

    public GameObject VictoryScreen;
    public GameObject DefeatScreen;
    public GameObject PauseScreen;
    private bool isPaused = false;

    void Awake()
    {
        instance = this;
        Time.timeScale = 1f;
    }

    public void WinGame()
    {
        if (VictoryScreen != null) VictoryScreen.SetActive(true);
        Time.timeScale = 0f;
    }

    public void GameOver()
    {
        if (DefeatScreen != null) DefeatScreen.SetActive(true);
        Time.timeScale = 0f;
    }

    public void PauseGame()
    {
        if (Keyboard.current != null && Keyboard.current.pKey.wasPressedThisFrame) PauseScreen.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;
    }

    public void Resume()
    {
        PauseScreen.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
    }
    public void Retry()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void NextLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
    void Update()
    {
        // Detecta la P cada frame para pausar o reanudar
        if (Keyboard.current != null && Keyboard.current.pKey.wasPressedThisFrame)
        {
            if (isPaused)
            {
                Resume();
            }
            else
            {
                PauseGame();
            }
        }
    }
}
