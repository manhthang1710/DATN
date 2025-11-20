

using POPBlocks.Scripts.Scriptables;
using UnityEngine;
using UnityEngine.Events;

namespace POPBlocks.Scripts.GameGUI
{
    // Hide object by selected map type
    public class HideMapCondition : MonoBehaviour
    {
        public MapTypes mapType;
        public UnityEvent conditionTrue;
        public Vector3 localPosition;

        private void Start()
        {
            var settings = Resources.Load<GameSettings>("Settings/GameSettings");
            if (settings != null && settings.mapType == mapType)
            {
                conditionTrue?.Invoke();
                transform.localPosition = localPosition;
            }
        }
    }

}