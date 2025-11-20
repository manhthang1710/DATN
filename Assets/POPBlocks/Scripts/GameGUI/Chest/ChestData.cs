using System;
using System.Collections;
using System.Collections.Generic;
using POPBlocks.Scripts.Boosts;
using UnityEngine;

[Serializable]
public enum ChestType
{
    Star,
    Level
}

[Serializable]
public class Reward
{
    public BoostType BoostType;
    public Sprite Icon;
    public int Count;
    public string Description;
}

[CreateAssetMenu(fileName = "ChestData", menuName = "ChestData", order = 1)]
public class ChestData : ScriptableObject
{
    public ChestType ChestType;
    public string Title;
    public string Description;
    public int Target;
    public string ChestKey;
    public string Prefix;
    public List<Reward> Rewards;
}
