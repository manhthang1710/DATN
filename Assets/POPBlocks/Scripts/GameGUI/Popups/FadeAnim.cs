

using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace POPBlocks.Scripts.GameGUI.Popups
{
    public class FadeAnim : MonoBehaviour
    {
        private Image fader;

        private void Awake()
        {
            fader = GetComponent<Image>();
        }

        private void OnEnable()
        {
            Popup.OnHidePopup += FadeOut;
            FadeIn();
        }

        private void OnDisable()
        {
            Popup.OnHidePopup -= FadeOut;
        }

        public void FadeIn()
        {
            fader.DOFade(0.8f, 1).SetLink(fader.gameObject);
        }

        public void FadeOut(string popupName)
        {
            fader.DOFade(0f, 1).SetLink(fader.gameObject);
        }
    }
}