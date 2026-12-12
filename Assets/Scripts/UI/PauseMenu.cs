using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject pauseMenuPanel;
    [SerializeField] private GameObject settingsPanel;

    [Header("Input")]
    [SerializeField] private InputActionReference pauseReference;

    [Header("Scene Settings")]
    [SerializeField] private string mainMenuSceneName = "MainMenuScene";

    public static bool IsPaused { get; private set; }

    private void Start()
    {
        pauseMenuPanel.SetActive(false);
        settingsPanel.SetActive(false);
        IsPaused = false;
    }

    private void OnEnable()
    {
        pauseReference.action.Enable();
    }

    private void OnDisable()
    {
        pauseReference.action.Disable();
    }

    private void Update()
    {
        if (Time.timeScale == 0f && !IsPaused) return;
        if (pauseReference.action.WasPressedThisFrame())
        {
            if (settingsPanel.activeSelf)
            {
                CloseSettings();
            }
            else if (IsPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    public void PauseGame()
    {
        IsPaused = true;

        Time.timeScale = 0f;
        AudioListener.pause = true;

        pauseMenuPanel.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    public void ResumeGame()
    {
        IsPaused = false;

        Time.timeScale = 1f;
        AudioListener.pause = false;

        settingsPanel.SetActive(false);
        pauseMenuPanel.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void OpenSettings()
    {
        pauseMenuPanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
        pauseMenuPanel.SetActive(true);
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
    
        PlayerPrefs.Save();
        IsPaused = false;
        SceneManager.LoadScene(mainMenuSceneName);
    }
}