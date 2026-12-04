using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct LevelElementData
{
    public Vector2 position;
    public float rotationZ;
    public Color beamColor;
}

[CreateAssetMenu(fileName = "Level_01", menuName = "KristalRotasi/Level Data")]
public class LevelData : ScriptableObject
{
    public int levelNumber = 1;
    public string levelTitle = "Level 1";
    public int parMoves = 3;
    public List<LevelElementData> emitters = new List<LevelElementData>();
    public List<LevelElementData> mirrors = new List<LevelElementData>();
    public List<LevelElementData> crystals = new List<LevelElementData>();
    public List<LevelElementData> obstacles = new List<LevelElementData>();
}