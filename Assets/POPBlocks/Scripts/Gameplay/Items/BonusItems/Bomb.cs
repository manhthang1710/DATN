

using System;
using System.Collections;
using DG.Tweening;
using POPBlocks.Scripts.LevelHandle;
using Taxi.Core;
using UnityEngine;
using UnityEngine.Timeline;

namespace POPBlocks.Scripts.Items.BonusItems
{
    public class Bomb : BonusItem
    {
        public override void ActivateBonus(bool byTouch, Action callback)
        {
            base.ActivateBonus(byTouch, callback);
            if (doubleBonus) return;
            if (LevelManager.Instance.GameState != GameState.PreWinAnimation && byTouch)
                Field.Instance.cameraHandler.Shake();
            LevelManager.Instance.moveCounter++;
            Field.Instance.DestroyAround(this);
            callback?.Invoke();
        }

        public override void DoubleBonusStartAnimation(BonusItem secondBonus, Action callback, float time)
        {
            activated = true;
            secondBonus.activated = true;
            if (bonus.type == BonusItemTypes.Bomb && secondBonus.bonus.type == BonusItemTypes.Bomb)
                StartCoroutine(AnimateBombBomb(secondBonus, callback, time));
            else if (bonus.type == BonusItemTypes.Rocket && secondBonus.bonus.type == BonusItemTypes.Bomb ||
                     secondBonus.bonus.type == BonusItemTypes.Rocket && bonus.type == BonusItemTypes.Bomb)
                Field.Instance.DestroyBombRocket(this, (Rocket)secondBonus, callback, time);
            base.DoubleBonusStartAnimation(secondBonus, callback, time);
        }

        private IEnumerator AnimateBombBomb(Item secondBonus, Action callback, float time)
        {
            var v1 = transform.position;
            secondBonus.transform.DOMove(v1, time).SetLink(secondBonus.gameObject);
            yield return new WaitForSeconds(time);
            var bombBombAnimation = Instantiate(Resources.Load("DoubleBonusPrefabs/BombBomb") as GameObject);
            bombBombAnimation.transform.position = v1;
            bombBombAnimation.GetComponent<AnimationEventReceiver>().AnimationCompleted.AddListener(() => ActivateDoubleBonus(secondBonus, callback));
            // bombBombAnimation.GetComponent<SignalReceiver>().GetReactionAtIndex(1).AddListener(() => ActivateDoubleBonus(secondBonus, callback));
            this.PutBackIntoPool();
            secondBonus.PutBackIntoPool();
        }
    }
}