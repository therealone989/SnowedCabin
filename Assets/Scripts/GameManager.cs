using UnityEngine;
using UnityEngine.SceneManagement;
public enum GameState
{
    Playing,
    Won,
    Lost
}
public class GameManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private MonoBehaviour[] playerControlScripts;
    [SerializeField] private PlayerHealth playerHealth;
    [Header("UI")]
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private GameObject gameOverPanel;
    [Header("Scene Settings")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";
    private void OnEnable()
    {
        playerHealth.OnDeath += LoseGame;
    }

    private void OnDisable()
    {
        playerHealth.OnDeath -= LoseGame;
    }
    public GameState CurrentState { get; private set; } = GameState.Playing;

    private void Awake()
    {
        victoryPanel.SetActive(false);
        gameOverPanel.SetActive(false);
    }

    public void WinGame()
    {
        EndGame(GameState.Won);
    }

    public void LoseGame()
    {
        EndGame(GameState.Lost);
    }

    private void EndGame(GameState state)
    {
        if (CurrentState != GameState.Playing)
            return;

        CurrentState = state;

        victoryPanel.SetActive(state == GameState.Won);
        gameOverPanel.SetActive(state == GameState.Lost);
        StopGameplay();
    }

    private void StopGameplay()
    {
        foreach (MonoBehaviour script in playerControlScripts)
        {
            if (script != null)
            {
                script.enabled = false;
            }
        }
        Time.timeScale = 0;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void RestartGame()
    {
        Time.timeScale = 1;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(mainMenuSceneName);
    }
}
