using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelSelectUI : MonoBehaviour
{
    public Transform levelGrid;
    public Button backButton;

    private void Start()
    {
        if (backButton != null)
        {
            backButton.onClick.RemoveAllListeners();
            backButton.onClick.AddListener(BackToMainMenu);
        }

        int unlockedLevel = GameManager.Instance != null
            ? GameManager.Instance.GetUnlockedLevel()
            : PlayerPrefs.GetInt("UnlockedLevel", 1);

        if (levelGrid == null)
        {
            return;
        }

        for (int i = 0; i < levelGrid.childCount; i++)
        {
            int levelNumber = i + 1;
            Transform child = levelGrid.GetChild(i);
            Button button = child.GetComponent<Button>();

            if (button == null)
            {
                continue;
            }

            TMP_Text label = child.GetComponentInChildren<TMP_Text>();
            if (label != null)
            {
                label.text = "BÖLÜM " + levelNumber;
            }

            bool isUnlocked = levelNumber <= unlockedLevel;
            button.interactable = isUnlocked;

            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => SelectLevel(levelNumber));
        }
    }

    public void SelectLevel(int levelNumber)
    {
        PlayerPrefs.SetInt("SelectedLevel", levelNumber);
        PlayerPrefs.Save();

        if (GameManager.Instance != null)
        {
            GameManager.Instance.LoadLevel(levelNumber);
        }
        else
        {
            SceneManager.LoadScene("Game");
        }
    }

    public void BackToMainMenu()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.LoadMainMenu();
        }
        else
        {
            SceneManager.LoadScene("MainMenu");
        }
    }
}