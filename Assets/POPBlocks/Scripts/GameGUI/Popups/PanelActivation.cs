

using System;
using UnityEngine;
using UnityEngine.Events;

namespace POPBlocks.Scripts.GameGUI.Popups
{
    public class PanelActivation : MonoBehaviour
    {
        public ActivationEvents[] events;
        private string lastPopup;
        private void OnEnable()
        {
            Popup.OnShowPopup += OnShowPopup;
            Popup.OnHidePopup += OnHidePopup;
        }

        private void OnHidePopup(string popupname)
        {
            foreach (var activationEventse in events)
            {
                if (popupname == activationEventse.activatingPopup && lastPopup == activationEventse.activatingPopup) activationEventse.OnHidePopupEvent?.Invoke();
            }
        }

        private void OnDisable()
        {
            Popup.OnShowPopup -= OnShowPopup;
            Popup.OnHidePopup -= OnHidePopup;
        }

        private void OnShowPopup(string popupname)
        {
            lastPopup = popupname;
            foreach (var activationEventse in events)
            {
                if (popupname == activationEventse.activatingPopup) activationEventse.OnShowPopupEvent?.Invoke();
                else gameObject.transform.GetChild(0).gameObject.SetActive(false);
            }
        }
    }

    [Serializable]
    public class ActivationEvents
    {
        public string activatingPopup;
        public UnityEvent OnShowPopupEvent;
        public UnityEvent OnHidePopupEvent;
    }
}