using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameUI : MonoBehaviour
{
    [Header("Üst Bilgi Çubuğu (HUD)")]
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private Button pauseButton;
    [SerializeField] private Button restartButton;

    [Header("Duraklatma Paneli")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button pauseRestartButton;
    [SerializeField] private Button pauseLevelSelectButton;

    [Header("Bölüm Sonu Paneli")]
    [SerializeField] private GameObject winPanel;
    [SerializeField] private Button nextLevelButton;
    [SerializeField] private Button winRestartButton;
    [SerializeField] private Button winLevelSelectButton;

    private bool isWinShown;

    private void Start()
    {
        Time.timeScale = 1f;

        int currentLevel = 1;
        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetState(GameState.Playing);
            currentLevel = GameManager.Instance.CurrentLevel;
        }
        else
        {
            currentLevel = PlayerPrefs.GetInt("SelectedLevel", 1);
        }

        if (levelText != null)
        {
            levelText.text = "BÖLÜM " + currentLevel;
        }

        if (pausePanel != null) pausePanel.SetActive(false);
        if (winPanel != null) winPanel.SetActive(false);

        if (pauseButton != null) pauseButton.onClick.AddListener(OnPauseClicked);
        if (restartButton != null) restartButton.onClick.AddListener(OnRestartClicked);

        if (resumeButton != null) resumeButton.onClick.AddListener(OnResumeClicked);
        if (pauseRestartButton != null) pauseRestartButton.onClick.AddListener(OnRestartClicked);
        if (pauseLevelSelectButton != null) pauseLevelSelectButton.onClick.AddListener(OnLevelSelectClicked);

        if (nextLevelButton != null) nextLevelButton.onClick.AddListener(OnNextLevelClicked);
        if (winRestartButton != null) winRestartButton.onClick.AddListener(OnRestartClicked);
        if (winLevelSelectButton != null) winLevelSelectButton.onClick.AddListener(OnLevelSelectClicked);
    }

    private void Update()
    {
        if (!isWinShown && GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.LevelComplete)
        {
            ShowWinPanel();
        }

        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame && !isWinShown && pausePanel != null)
        {
            if (pausePanel.activeSelf)
            {
                OnResumeClicked();
            }
            else
            {
                OnPauseClicked();
            }
        }
    }

    public void OnPauseClicked()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.PauseGame();
        }
        else
        {
            Time.timeScale = 0f;
        }

        if (pausePanel != null)
        {
            pausePanel.SetActive(true);
        }
    }

    public void OnResumeClicked()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResumeGame();
        }
        else
        {
            Time.timeScale = 1f;
        }

        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }
    }

    public void OnRestartClicked()
    {
        Time.timeScale = 1f;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.RestartLevel();
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    public void OnNextLevelClicked()
    {
        Time.timeScale = 1f;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.LoadNextLevel();
        }
        else
        {
            SceneManager.LoadScene("LevelSelect");
        }
    }

    public void OnLevelSelectClicked()
    {
        Time.timeScale = 1f;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.LoadLevelSelect();
        }
        else
        {
            SceneManager.LoadScene("LevelSelect");
        }
    }

    public void ShowWinPanel()
    {
        isWinShown = true;
        if (pausePanel != null) pausePanel.SetActive(false);
        if (winPanel != null) winPanel.SetActive(true);
    }
}