using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    public static GameController Instance;

    [SerializeField] private GameObject pauseButton;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject losePanel;
    [SerializeField] private GameObject winPanel;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void ResumeGame()
    {
        pauseButton.SetActive(true);
        Time.timeScale = 1.0f;
        pausePanel.SetActive(false);
    }

    public void PauseGame()
    {
        pauseButton.SetActive(false);
        Time.timeScale = 0.0f;
        pausePanel.SetActive(true);
    }

    public void EnterScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
        Time.timeScale = 1.0f;
    }

    public void ExitScene()
    {
        Application.Quit();
    }

    public void ResetGameScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        Time.timeScale = 1.0f;
    }

    public void LoseGame()
    {
        losePanel.SetActive(true);
        pauseButton.SetActive(false);
        Time.timeScale = 0.0f;
    }

    public void WinGame()
    {
        winPanel.SetActive(true);
        pauseButton.SetActive(false);
        Time.timeScale = 0.0f;
    }
}
