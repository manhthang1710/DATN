using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class LevelProgress
{
    public int StartLevel;
    public int EndLevel;
    public bool IsLocked;
    public bool IsCompleted;
    public Sprite LevelIcon;
    public string StageName;
}

[CreateAssetMenu(fileName = "LevelProgressData", menuName = "POPBlocks/LevelProgressData", order = 1)]
public class LevelProgressData : ScriptableObject
{
    public List<LevelProgress> LevelProgresses;
}
