using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameHUD : MonoBehaviour
{
    public TMP_Text levelText;
    public Button restartButton;
    public Button levelsButton;
    public GameObject winPanel;
    public Button nextLevelButton;
    public Button winLevelsButton;

    private int currentLevel = 1;

    private void Start()
    {
        currentLevel = PlayerPrefs.GetInt("SelectedLevel", 1);
        UpdateLevelLabel();

        if (winPanel != null)
        {
            winPanel.SetActive(false);
        }

        if (restartButton != null)
        {
            restartButton.onClick.RemoveAllListeners();
            restartButton.onClick.AddListener(RestartLevel);
        }

        if (levelsButton != null)
        {
            levelsButton.onClick.RemoveAllListeners();
            levelsButton.onClick.AddListener(GoToLevelSelect);
        }

        if (nextLevelButton != null)
        {
            nextLevelButton.onClick.RemoveAllListeners();
            nextLevelButton.onClick.AddListener(LoadNextLevel);
        }

        if (winLevelsButton != null)
        {
            winLevelsButton.onClick.RemoveAllListeners();
            winLevelsButton.onClick.AddListener(GoToLevelSelect);
        }
    }

    private void UpdateLevelLabel()
    {
        if (levelText != null)
        {
            levelText.text = "BOLUM " + currentLevel;
        }
    }

    public void ShowWinPanel()
    {
        int unlocked = PlayerPrefs.GetInt("UnlockedLevel", 1);
        if (currentLevel + 1 > unlocked)
        {
            PlayerPrefs.SetInt("UnlockedLevel", Mathf.Min(currentLevel + 1, 15));
            PlayerPrefs.Save();
        }

        if (winPanel != null)
        {
            winPanel.SetActive(true);
        }
    }

    public void RestartLevel()
    {
        if (winPanel != null)
        {
            winPanel.SetActive(false);
        }

        GameObject manager = GameObject.Find("LevelManager");
        if (manager != null)
        {
            manager.SendMessage("RestartLevel", SendMessageOptions.DontRequireReceiver);
        }
        else
        {
            SceneManager.LoadScene("Game");
        }
    }

    public void LoadNextLevel()
    {
        if (currentLevel >= 15)
        {
            GoToLevelSelect();
            return;
        }

        currentLevel++;
        PlayerPrefs.SetInt("SelectedLevel", currentLevel);
        PlayerPrefs.Save();
        UpdateLevelLabel();

        if (winPanel != null)
        {
            winPanel.SetActive(false);
        }

        GameObject manager = GameObject.Find("LevelManager");
        if (manager != null)
        {
            manager.SendMessage("LoadNextLevel", SendMessageOptions.DontRequireReceiver);
        }
        else
        {
            SceneManager.LoadScene("Game");
        }
    }

    public void GoToLevelSelect()
    {
        SceneManager.LoadScene("LevelSelect");
    }
}