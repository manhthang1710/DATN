

using System;
using UnityEngine;

namespace POPBlocks.Scripts.Boosts
{

    
    [Serializable]
    public class BoostParameters
    {
        [HideInInspector]
        public string name;
        public BoostType boostType;
        [Header("Cost of the boost")]
        public int cost = 10;
        [Header("Number of purchased boosters")]
        public int purchasingAmount = 10;
        [Header("Start number of boost for free")]
        public int startCount= 3;
        [Header("Number of boosters that will appear on the game field")]
        public int countItems = 3;
        [Header("The level at which the booster will be available")]
        public int openLevel = 1;
        public string description;
    }
}