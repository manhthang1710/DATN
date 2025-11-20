

using UnityEngine;

namespace POPBlocks.Animations.Scripts
{
    public class AutomaticBlinkerBehaviour : StateMachineBehaviour
    {
        private readonly float blinkMaxTime = 3;

        private readonly float blinkMinTime = 1;
        private float blinkTimer;

        private bool doubleBlink;
        // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
        //override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        //{
        //    
        //}

        // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
        public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            if (blinkTimer <= 0)
            {
                animator.SetTrigger("blink");
                blinkTimer = Random.Range(blinkMinTime, blinkMaxTime);
                if (doubleBlink)
                {
                    blinkTimer = blinkMaxTime;
                    doubleBlink = false;
                }

                if (blinkTimer < 1.5f)
                {
                    blinkTimer = 0f;
                    doubleBlink = true;
                }
            }
            else
            {
                blinkTimer -= Time.deltaTime;
            }
        }


        // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
        //override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        //{
        //    
        //}

        // OnStateMove is called right after Animator.OnAnimatorMove()
        //override public void OnStateMove(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        //{
        //    // Implement code that processes and affects root motion
        //}

        // OnStateIK is called right after Animator.OnAnimatorIK()
        //override public void OnStateIK(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        //{
        //    // Implement code that sets up animation IK (inverse kinematics)
        //}
    }
}