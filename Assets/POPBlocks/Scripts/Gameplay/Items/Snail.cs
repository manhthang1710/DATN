

using UnityEngine;

namespace POPBlocks.Scripts.Items
{
    public class Snail : Item
    {
        public Animator eyeAnimator;
        private int hp = 2;
        public AudioSource audioSource;
        public override void DestroyItemStart(bool noScore, float delay, bool noEffect, string effectName, bool destroyAround)
        {
            if (hp > 0)
            {
                if (latestMoveCounter >= LevelManager.Instance.moveCounter && latestMoveCounter > 0) return;
                latestMoveCounter = LevelManager.Instance.moveCounter;
                DestroyObstacle(this);
            }
            else
            {
                latestMoveCounter = 0;
                base.DestroyItemStart(noScore, delay, noEffect, effectName, destroyAround);
            }
        }

        protected override void DestroyObstacle(Item itemDestroyed)
        {
            hp--;
            if (hp <= 0)
                base.DestroyObstacle(itemDestroyed);
            else
            {
                audioSource.PlayDelayed(0f);
                eyeAnimator.SetTrigger("wake");
            }
            animator.SetTrigger("scale");

        }
    }
}