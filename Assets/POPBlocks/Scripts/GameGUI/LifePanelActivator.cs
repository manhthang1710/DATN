

using System;
using UnityEngine;
using UnityEngine.Events;

namespace POPBlocks.Scripts.GameGUI
{
    public class LifePanelActivator : MonoBehaviour
    {
        public UnityEvent IsLifeFull;
        public UnityEvent IsLifeNonFull;
        private void OnEnable()
        {
            if(GameManager.Instance.IsLifeFull()) IsLifeFull?.Invoke();
            else IsLifeNonFull?.Invoke();
        }

        public void OnCheck()
        {
            if(GameManager.Instance.IsLifeFull()) IsLifeFull?.Invoke();
            else IsLifeNonFull?.Invoke();
        }
    }
}