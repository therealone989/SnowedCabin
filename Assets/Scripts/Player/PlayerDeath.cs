using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerDeath : MonoBehaviour
{
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private GameObject deathCanvas;

    [SerializeField] private MonoBehaviour[] playerControls;

    private void Start()
    {
        deathCanvas.SetActive(false);
    }

    private void OnEnable()
    {
        playerHealth.OnDeath += HandleDeath;
    }

    private void OnDisable()
    {
        playerHealth.OnDeath -= HandleDeath;
    }

    private void HandleDeath()
    {
        foreach (MonoBehaviour control in playerControls)
        {
            control.enabled = false;
        }

        deathCanvas.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

}
