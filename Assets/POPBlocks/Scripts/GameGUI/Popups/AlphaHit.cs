

using UnityEngine;
using UnityEngine.UI;

namespace POPBlocks.Scripts.GameGUI.Popups
{
    public class AlphaHit : MonoBehaviour
    {
        private Image image;

        private void Start()
        {
            image = GetComponent<Image>();
        }

        private void Update()
        {
            if(image.color.a == 0f)
                image.raycastTarget = false;
            else
                image.raycastTarget = true;
        }
    }
}