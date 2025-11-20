

using UnityEngine;

namespace POPBlocks.Scripts.GameGUI.Popups
{
    public class AnyPopupActivation : MonoBehaviour
    {
        public GameObject panel;
        public PopupManager popupManager;
        private void OnEnable()
        {
            Popup.OnShowPopup += OnShowPopup;
            Popup.OnHidePopup += OnHidePopup;
        }

        private void OnHidePopup(string popupname)
        {
            if (!popupManager.IsAnyPopupOpen()) panel.SetActive(true);
        }

        private void OnDisable()
        {
            Popup.OnShowPopup -= OnShowPopup;
            Popup.OnHidePopup -= OnHidePopup;
        }

        private void OnShowPopup(string popupname)
        {
            panel.SetActive(false);
        }
    }
}