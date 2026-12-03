using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState
{
    MainMenu,
    LevelSelect,
    Playing,
    Paused,
    LevelComplete
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Oyun Ayarları")]
    [SerializeField] private int totalLevels = 6;

    public GameState CurrentState { get; private set; }
    public int CurrentLevel { get; private set; } = 1;
    public int TotalLevels => totalLevels;

    private const string UnlockedLevelKey = "UnlockedLevel";
    private const string LevelStarsPrefix = "LevelStars_";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void SetState(GameState newState)
    {
        CurrentState = newState;
        Time.timeScale = (newState == GameState.Paused) ? 0f : 1f;
    }

    public void LoadMainMenu()
    {
        SetState(GameState.MainMenu);
        SceneManager.LoadScene("MainMenu");
    }

    public void LoadLevelSelect()
    {
        SetState(GameState.LevelSelect);
        SceneManager.LoadScene("LevelSelect");
    }

    public void LoadLevel(int levelNumber)
    {
        CurrentLevel = Mathf.Clamp(levelNumber, 1, totalLevels);
        SetState(GameState.Playing);
        SceneManager.LoadScene("Game");
    }

    public void RestartLevel()
    {
        LoadLevel(CurrentLevel);
    }

    public void LoadNextLevel()
    {
        if (CurrentLevel < totalLevels)
        {
            LoadLevel(CurrentLevel + 1);
        }
        else
        {
            LoadLevelSelect();
        }
    }

    public void PauseGame()
    {
        if (CurrentState == GameState.Playing)
        {
            SetState(GameState.Paused);
        }
    }

    public void ResumeGame()
    {
        if (CurrentState == GameState.Paused)
        {
            SetState(GameState.Playing);
        }
    }

    public void CompleteLevel(int earnedStars)
    {
        if (CurrentState == GameState.LevelComplete)
        {
            return;
        }

        SetState(GameState.LevelComplete);

        int clampedStars = Mathf.Clamp(earnedStars, 1, 3);
        int previousStars = GetLevelStars(CurrentLevel);
        if (clampedStars > previousStars)
        {
            PlayerPrefs.SetInt(LevelStarsPrefix + CurrentLevel, clampedStars);
        }

        int unlockedLevel = GetUnlockedLevel();
        if (CurrentLevel >= unlockedLevel && CurrentLevel < totalLevels)
        {
            PlayerPrefs.SetInt(UnlockedLevelKey, CurrentLevel + 1);
        }

        PlayerPrefs.Save();
    }

    public int GetUnlockedLevel()
    {
        return PlayerPrefs.GetInt(UnlockedLevelKey, 1);
    }

    public int GetLevelStars(int levelNumber)
    {
        return PlayerPrefs.GetInt(LevelStarsPrefix + levelNumber, 0);
    }

    public void ResetProgress()
    {
        PlayerPrefs.DeleteKey(UnlockedLevelKey);
        for (int i = 1; i <= totalLevels; i++)
        {
            PlayerPrefs.DeleteKey(LevelStarsPrefix + i);
        }
        PlayerPrefs.Save();
    }
}