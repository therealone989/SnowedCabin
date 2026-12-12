using UnityEngine;

public class TutorialUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject tutorialPanel;

    private void Start()
    {
        ShowTutorial();
    }

    public void ShowTutorial()
    {
        Time.timeScale = 0;
        tutorialPanel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void CloseTutorial()
    {
        Time.timeScale = 1f;
        tutorialPanel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}