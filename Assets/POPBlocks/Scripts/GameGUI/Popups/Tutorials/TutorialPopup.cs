

using UnityEngine;
using UnityEngine.UI;

namespace POPBlocks.Scripts.GameGUI.Popups.Tutorials
{
    class TutorialPopup : Popup
    {
        public GameObject[] tutorials;
        int i;
        public Button next;
        public Button back;

        private void OnEnable()
        {
            i = 0;
            foreach (var item in tutorials)
            {
                item.SetActive(false);
            }

            SetTutorial();
        }

        public void Next()
        {
            tutorials[i].SetActive(false);
            i++;
            i = Mathf.Clamp(i, 0, tutorials.Length - 1);
            SetTutorial();
        }

        public void Back()
        {
            tutorials[i].SetActive(false);
            i--;
            i = Mathf.Clamp(i, 0, tutorials.Length - 1);
            SetTutorial();
        }

        void SetTutorial()
        {
            tutorials[i].SetActive(true);
            if (i >= tutorials.Length - 1) next.gameObject.SetActive(false);
            else if (i == 0) back.gameObject.SetActive(false);
            else
            {
                back.gameObject.SetActive(true);
                next.gameObject.SetActive(true);
            }
        }
    }
}