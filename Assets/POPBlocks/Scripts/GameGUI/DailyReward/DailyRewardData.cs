using System;
using System.Collections;
using System.Collections.Generic;
using POPBlocks.Scripts.Boosts;
using UnityEngine;

[CreateAssetMenu(fileName = "DailyRewardData", menuName = "DailyRewardData", order = 1)]
public class DailyRewardData : ScriptableObject
{
    public List<Reward> DailyRewards;
}
