using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class LevelGeneratorEditor
{
    [MenuItem("KristalRotasi/Generate 15 Levels")]
    public static void GenerateAllLevels()
    {
        string folderPath = "Assets/Muhammet_Levels/Levels";
        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }

        List<LevelData> generatedLevels = new List<LevelData>();

        for (int i = 1; i <= 15; i++)
        {
            string assetPath = $"{folderPath}/Level_{i:00}.asset";
            if (AssetDatabase.LoadAssetAtPath<LevelData>(assetPath) != null)
            {
                AssetDatabase.DeleteAsset(assetPath);
            }

            LevelData data = ScriptableObject.CreateInstance<LevelData>();
            ConfigureLevel(data, i);
            AssetDatabase.CreateAsset(data, assetPath);
            generatedLevels.Add(data);
        }

        LevelManager manager = Object.FindFirstObjectByType<LevelManager>();
        if (manager != null)
        {
            manager.allLevels = generatedLevels;
            EditorUtility.SetDirty(manager);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Selection.activeObject = generatedLevels[0];
        Debug.Log("15 levels generated in Assets/Muhammet_Levels/Levels");
    }

    private static void ConfigureLevel(LevelData data, int level)
    {
        data.levelNumber = level;
        data.levelTitle = $"Level {level}";
        data.parMoves = Mathf.Clamp(1 + (level / 2), 1, 8);

        data.emitters.Add(new LevelElementData
        {
            position = new Vector2(-6f, level % 2 == 0 ? 1.5f : -1.5f),
            rotationZ = 0f,
            beamColor = Color.cyan
        });

        if (level >= 11)
        {
            data.emitters.Add(new LevelElementData
            {
                position = new Vector2(-6f, -2.5f),
                rotationZ = 0f,
                beamColor = Color.magenta
            });
        }

        int mirrorCount = level <= 2 ? 1 : (level <= 6 ? 2 : (level <= 11 ? 3 : 4));
        for (int m = 0; m < mirrorCount; m++)
        {
            float x = -2.5f + (m * 2.2f);
            float y = (m % 2 == 0 ? 1.5f : -1.5f) * (1f - (level % 3) * 0.2f);
            float angle = (m % 2 == 0) ? 45f : -45f;
            data.mirrors.Add(new LevelElementData
            {
                position = new Vector2(x, y),
                rotationZ = angle,
                beamColor = Color.white
            });
        }

        int crystalCount = level <= 5 ? 1 : (level <= 11 ? 2 : 3);
        for (int c = 0; c < crystalCount; c++)
        {
            float yOffset = crystalCount == 1 ? 0f : (-2f + c * 2f);
            data.crystals.Add(new LevelElementData
            {
                position = new Vector2(5.5f, yOffset),
                rotationZ = 0f,
                beamColor = Color.cyan
            });
        }

        int obstacleCount = level <= 3 ? 0 : (level <= 8 ? 1 : (level <= 12 ? 2 : 3));
        for (int o = 0; o < obstacleCount; o++)
        {
            float x = -1f + (o * 2.5f);
            float y = (o % 2 == 0) ? 0f : 2.2f;
            data.obstacles.Add(new LevelElementData
            {
                position = new Vector2(x, y),
                rotationZ = 0f,
                beamColor = Color.gray
            });
        }
    }
}