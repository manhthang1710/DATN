

using UnityEngine;
using UnityEngine.Events;

namespace POPBlocks.Scripts.GameGUI.Popups
{
    public class EnableEvent : MonoBehaviour
    {
        public UnityEvent onEnable;
        public UnityEvent onDisable;

        private void OnEnable()
        {
            onEnable?.Invoke();
        }

        private void OnDisable()
        {
            onDisable?.Invoke();
        }
    }
}