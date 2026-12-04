using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    public List<LevelData> allLevels = new List<LevelData>();
    public GameObject emitterPrefab;
    public GameObject mirrorPrefab;
    public GameObject crystalPrefab;
    public GameObject obstaclePrefab;

    private int currentLevelIndex;
    private bool isLevelCompleted;
    private readonly List<GameObject> spawnedObjects = new List<GameObject>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        int selectedLevel = PlayerPrefs.GetInt("SelectedLevel", 1);
        LoadLevelByNumber(selectedLevel);
    }

    public void LoadLevelByNumber(int levelNumber)
    {
        int index = Mathf.Clamp(levelNumber - 1, 0, Mathf.Max(0, allLevels.Count - 1));
        LoadLevel(index);
    }

    public void LoadLevel(int index)
    {
        ClearCurrentLevel();
        isLevelCompleted = false;

        if (allLevels == null || allLevels.Count == 0)
        {
            return;
        }

        currentLevelIndex = Mathf.Clamp(index, 0, allLevels.Count - 1);
        LevelData data = allLevels[currentLevelIndex];

        SpawnGroup(emitterPrefab, data.emitters);
        SpawnGroup(mirrorPrefab, data.mirrors);
        SpawnGroup(crystalPrefab, data.crystals);
        SpawnGroup(obstaclePrefab, data.obstacles);
    }

    private void SpawnGroup(GameObject prefab, List<LevelElementData> items)
    {
        if (prefab == null || items == null)
        {
            return;
        }

        for (int i = 0; i < items.Count; i++)
        {
            LevelElementData item = items[i];
            Quaternion rotation = Quaternion.Euler(0f, 0f, item.rotationZ);
            GameObject obj = Instantiate(prefab, item.position, rotation, transform);
            spawnedObjects.Add(obj);
        }
    }

    public void ClearCurrentLevel()
    {
        for (int i = 0; i < spawnedObjects.Count; i++)
        {
            if (spawnedObjects[i] != null)
            {
                Destroy(spawnedObjects[i]);
            }
        }
        spawnedObjects.Clear();
    }

    public void CompleteCurrentLevel()
    {
        if (isLevelCompleted)
        {
            return;
        }

        isLevelCompleted = true;
        int currentNumber = currentLevelIndex + 1;
        int unlocked = PlayerPrefs.GetInt("UnlockedLevel", 1);
        if (currentNumber + 1 > unlocked)
        {
            PlayerPrefs.SetInt("UnlockedLevel", Mathf.Min(currentNumber + 1, allLevels.Count));
            PlayerPrefs.Save();
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.CompleteLevel(3);
        }
    }

    public void LoadNextLevel()
    {
        if (currentLevelIndex + 1 < allLevels.Count)
        {
            LoadLevel(currentLevelIndex + 1);
        }
        else
        {
            SceneManager.LoadScene("LevelSelect");
        }
    }

    public void RestartLevel()
    {
        LoadLevel(currentLevelIndex);
    }

    public int GetCurrentLevelNumber()
    {
        return currentLevelIndex + 1;
    }
}