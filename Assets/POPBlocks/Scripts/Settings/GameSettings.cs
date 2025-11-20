

using System.Linq;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace POPBlocks.Scripts.Scriptables
{
    [CreateAssetMenu(fileName = "GameSettings", menuName = "GameSettings", order = 1)]
    public class GameSettings : ScriptableObject
    {
        [Header("Default settings")] 
        public int CapOfLife;
        public int coins;
        [Header("Life settings")] 
        public int refillLifeCost;
        public int TotalTimeForRestLifeHours;
        public int TotalTimeForRestLifeMin;
        public int TotalTimeForRestLifeSec;
        [Header("Failed settings")] public int failAttempts = 1;
        [Header("Pay to continue game after fail")]
        public int continuePrice; 
        [Header("Add Moves to continue game after fail")]
        public int movesContinue;
        [Header("Go map after win")]
        public bool goMap;
        public int afterLevel = 1;
        public bool openMenuPlay = false;
        public int showAdsAfterLevel = 10;
        public int spinLevelReach = 7;

        [HideInInspector]public int coinsReward = 10;
        [Header("Level selection")] public MapTypes mapType;
        
        public AnimationCurve fallingCurve = AnimationCurve.Linear(0, 0, 1, 0);

        public T GetAttribute<T> ( string _name ) {
            return (T)typeof(GameSettings).GetField( _name ).GetValue (this);
        } 
    }

    public enum MapTypes
    {
        NoMap,
        ScrollingsMap,
        GridLevels
    }
}