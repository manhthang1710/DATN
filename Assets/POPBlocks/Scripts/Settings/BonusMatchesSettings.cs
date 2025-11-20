

using UnityEngine;

namespace POPBlocks.Scripts.Scriptables
{
    // [CreateAssetMenu(fileName = "BonusMatchesSettings", menuName = "BonusMatchesSettings", order = 1)]
    public class BonusMatchesSettings : ScriptableObject
    {
        public BonusMatch[] BonusMatches;
    }

    [System.Serializable]
    public class BonusMatch
    {
        public int minMatches;
        public int maxMatches;
        public int bonusNum;
        public GameObject prefab;
    }
}