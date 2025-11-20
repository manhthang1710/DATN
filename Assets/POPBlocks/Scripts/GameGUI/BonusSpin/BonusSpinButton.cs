using POPBlocks.Scripts.GameGUI.Popups;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace POPBlocks.Scripts.GameGUI.BonusSpin
{
    /// <summary>
    /// Opens spinning wheel bonus game
    /// </summary>
    public class BonusSpinButton : MonoBehaviour {
        public UnityEvent OnSpinEvent;
        
        private void Start()
        {
                CheckSpin();
        }
        
        /// <summary>
        /// Check server to show or hide the button
        /// </summary>
        private void CheckSpin()
        {
            
        }

        public void OnClick()
        {
            Debug.Log("OnClick");
            PopupManager.Instance.bonusSpin.Show();
        }

        public void OnSpin()
        {
            SetDate();
            CheckSpin();
        }

        void SetDate(){
            
        }
    }
}