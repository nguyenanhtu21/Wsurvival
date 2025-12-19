using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public PlayerController player;

   public GameObject gameOverUI;

    private void Awake()
    {
        Instance = this;
    }

    public void ShowGameOver()
    {
        gameOverUI.SetActive(true);

        // Dừng game
        Time.timeScale = 0f;
        gameOverUI.GetComponent<GameOverUI>().PlayFadeIn();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenuScene");
    }
}
