

using UnityEngine;

namespace POPBlocks.Scripts.GameGUI.Popups.Tutorials
{
    public class FingerTutorial : MonoBehaviour
    {
        public Animator animator;

        private void Start()
        {
            animator.enabled = true;
        }
    }
}