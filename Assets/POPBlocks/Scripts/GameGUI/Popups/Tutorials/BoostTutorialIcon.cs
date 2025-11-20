

using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace POPBlocks.Scripts.GameGUI.Popups.Tutorials
{
    public class BoostTutorialIcon : MonoBehaviour
    {
        public TutorialGamePopup popup;
        public Image image;
        private void Start()
        {
            StartCoroutine(WaitFor());
        }

        private IEnumerator WaitFor()
        {
            yield return new WaitUntil(()=>popup.hightLightedUIObject != null);
            Debug.Log("WaitFor");
            var original = popup.hightLightedUIObject.GetChild(0).GetChild(0);
            var go = Instantiate(original, image.transform);
            go.transform.localPosition = Vector3.zero;
            go.transform.localScale = original.localScale*3.5f;
            // image.SetNativeSize();
        }
    }
}