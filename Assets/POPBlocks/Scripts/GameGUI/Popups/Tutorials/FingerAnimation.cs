

using UnityEngine;

namespace POPBlocks.Scripts.GameGUI.Popups.Tutorials
{
    public class FingerAnimation : MonoBehaviour
    {
        public string trigger;
        private void Start()
        {
            if (trigger != "") GetComponent<Animator>().SetTrigger(trigger);
        }
    }
}