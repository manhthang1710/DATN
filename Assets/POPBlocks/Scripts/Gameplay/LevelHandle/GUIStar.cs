

using UnityEngine;

namespace POPBlocks.Scripts.LevelHandle
{
    public class GUIStar : MonoBehaviour
    {
        public GameObject star;

        public void Hide()
        {
            star.SetActive(false);
        }

        public void Show()
        {
            if (!star.activeSelf)
                star.SetActive(true);
        }

        public bool isShown() => star.activeSelf;
    }
}