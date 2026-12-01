using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelSelectUI : MonoBehaviour
{
    [Header("Butonlar")]
    [SerializeField] private Button level1Button;
    [SerializeField] private Button level2Button;
    [SerializeField] private Button level3Button;
    [SerializeField] private Button backButton;

    [Header("Ayarlar")]
    [SerializeField] private bool useLevelLocking = false;

    private void Start()
    {
        if (level1Button != null)
        {
            level1Button.onClick.AddListener(() => SelectLevel(1));
        }

        if (level2Button != null)
        {
            level2Button.onClick.AddListener(() => SelectLevel(2));
        }

        if (level3Button != null)
        {
            level3Button.onClick.AddListener(() => SelectLevel(3));
        }

        if (backButton != null)
        {
            backButton.onClick.AddListener(GoBack);
        }

        UpdateLockStates();
    }

    private void UpdateLockStates()
    {
        if (!useLevelLocking || GameManager.Instance == null)
        {
            return;
        }

        int unlockedLevel = GameManager.Instance.GetUnlockedLevel();

        if (level2Button != null)
        {
            level2Button.interactable = unlockedLevel >= 2;
        }

        if (level3Button != null)
        {
            level3Button.interactable = unlockedLevel >= 3;
        }
    }

    private void SelectLevel(int levelNumber)
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.LoadLevel(levelNumber);
        }
        else
        {
            SceneManager.LoadScene("Game");
        }
    }

    private void GoBack()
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