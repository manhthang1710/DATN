

using UnityEngine;

namespace POPBlocks.Scripts
{
    public class AutoDestroySignal : MonoBehaviour
    {
        public void Destroy()
        {
            Destroy(gameObject);
        }
    }
}