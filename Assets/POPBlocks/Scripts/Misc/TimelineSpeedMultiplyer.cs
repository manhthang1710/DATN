

using UnityEngine;
using UnityEngine.Playables;

namespace POPBlocks.Scripts
{
    public class TimelineSpeedMultiplyer : MonoBehaviour
    {
        public PlayableDirector playableDirector;
        public double speedMultiplyer = 1;

        private void Start()
        {
            playableDirector.playableGraph.GetRootPlayable(0).SetSpeed(speedMultiplyer);
        }
    }
}