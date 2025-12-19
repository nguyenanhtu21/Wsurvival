using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    public GameObject loadGameUI;
    public void OnStartNewGameClicked()
    {
        SaveGameCache.loadedData = null;
        SaveGameCache.lastLoadedSlot = -1;

        LoadingScreen.Instance.LoadScene("MainScene");
    }

    public void OnQuitGameClicked()
    {
        Application.Quit();
    }

    public void OnLoadGameClicked()
    {
        loadGameUI.SetActive(true);
    }

    public void OnContinuteGameClicked()
    {
        if (SaveGameCache.lastLoadedSlot == -1)
        {
            Debug.Log("No saved game to continue!");
            return;
        }

        SceneManager.LoadScene("MainScene");
    }

    public void OnBackButtonClicked()
    {
        loadGameUI.SetActive(false);
    }
}