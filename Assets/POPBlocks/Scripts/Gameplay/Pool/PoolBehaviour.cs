

using UnityEngine;
using UnityEngine.Serialization;

namespace POPBlocks.Scripts.Pool
{
    public class PoolBehaviour : MonoBehaviour
    {
        public string poolName;
        public int amountToPool;
        public bool shouldExpand = true;
        public string parentPath;
        [FormerlySerializedAs("name")] [HideInInspector]
        public string itemName;

        public ObjectPoolItem ConvertToObjectPoolItem()
        {
            var b = new ObjectPoolItem();
            b.poolName = poolName;
            b.amountToPool = amountToPool;
            b.shouldExpand = shouldExpand;
            b.objectToPool = gameObject;
            return b;
        }
    }
}