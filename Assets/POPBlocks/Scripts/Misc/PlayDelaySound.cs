

using UnityEngine;

namespace POPBlocks.Scripts
{
    public class PlayDelaySound : MonoBehaviour
    {
        public float delay;

        private void OnEnable()
        {
            GetComponent<AudioSource>().PlayDelayed(delay);
        }
    }
}