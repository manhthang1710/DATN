using System;
using Malee.List;
using UnityEngine;

namespace POPBlocks.Scripts.Boosts
{
    // [CreateAssetMenu(fileName = "BoostSettings", menuName = "POP Blocks/Boost Parameters", order = 0)]
    public class BoostSettings : ScriptableObject
    {
        private void OnValidate()
        {
            foreach (var boost in boosts)
            {
                boost.name = boost.boostType.ToString();
            }
        }
        
        [Reorderable(expandByDefault = true)]
        public BoostParametersList boosts;
    }
    [Serializable]
    public class BoostParametersList: ReorderableArray<BoostParameters>{}
}