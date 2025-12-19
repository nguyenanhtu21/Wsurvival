using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuManager : MonoBehaviour
{
    public static bool IsPaused = false;

    [Header("References")]
    public GameObject pauseUI;
    public GameObject saveUI;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (IsPaused) ResumeGame();
            else PauseGame();
        }
    }

    public void PauseGame()
    {
        if( PlayerStatus.Instance.isDead) return;
        IsPaused = true;
        Time.timeScale = 0f;

        pauseUI.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ResumeGame()
    {
        IsPaused = false;
        Time.timeScale = 1f;

        pauseUI.SetActive(false);
        if (saveUI != null) saveUI.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void OpenSaveMenu()
    {
        pauseUI.SetActive(false);
        if (saveUI != null)
            saveUI.SetActive(true);
    }

    public void BackToPause()
    {
        saveUI.SetActive(false);
        pauseUI.SetActive(true);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenuScene");
    }
}
