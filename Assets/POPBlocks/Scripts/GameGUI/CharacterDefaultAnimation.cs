

using System;
using System.Collections;
using UnityEngine;

namespace POPBlocks.Scripts.GameGUI
{
    public class CharacterDefaultAnimation : MonoBehaviour
    {
        [SerializeField] private string triggerName;
        [SerializeField] private string stateName;
        public float delay;
        private Animator animator;

        private void Awake()
        {
            animator = GetComponent<Animator>();
            if (stateName != String.Empty)
            {
                animator.Play(stateName);
            }
            else
            {
                if (delay > 0)
                    StartCoroutine(Delay(delay));
                else if (!string.IsNullOrEmpty(triggerName))
                    animator.SetTrigger(triggerName);
            }
        }

        private IEnumerator Delay(float f)
        {
            yield return new WaitForSeconds(f);
            if (triggerName != null) animator.SetTrigger(triggerName);
        }
    }
}