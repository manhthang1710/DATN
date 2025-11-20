using System.Collections.Generic;
using DG.Tweening;
using POPBlocks.Scripts.LevelHandle;
using UnityEngine;

namespace POPBlocks.Scripts.Items.BonusItems
{
    public class RocketTrigger : MonoBehaviour
    {
        public Vector2 dir;
        public int wide = 1;
        [HideInInspector] public Vector2Int startPos;
        private bool start;
        public List<int> items;

        private BoxCollider2D box;
        public bool isVertical;
        [HideInInspector] public BonusRocketEffectData thisBonusParent;

        private BoxCollider2D Box
        {
            get
            {
                if (!box) box = GetComponent<BoxCollider2D>();
                return box;
            }
            set => box = value;
        }

        private void Awake()
        {
            Box = GetComponent<BoxCollider2D>();
            if (!isVertical)
                isVertical = dir.y != 0;
        }

        public void StartTrigger(BonusRocketEffectData _bonusParent)
        {
            if (!(_bonusParent is null))
            {
                thisBonusParent = _bonusParent;
            }
            items = new List<int>();
            // items[startPos.x,startPos.y] = true;
            start = true;
            Box.enabled = true;
        }

        public void Finish()
        {
            start = false;
            Box.enabled = false;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.gameObject != gameObject)
                CheckItem(other);
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (other.gameObject != gameObject)
                CheckItem(other);
        }
        
        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.gameObject != gameObject)
                CheckItem(other);
        }

        private void CheckItem(Collider2D other)
        {
            if (!start) return;
            var item = other.GetComponent<Item>();
            if (item)
            {
                var overlapItem = item.GetComponent<OverlapItem>();
                if (overlapItem != null)
                {
                    return;
                }
            }
            if (item && item.explodable && !IsItemCollided(item))
            {
                items.Add(item.GetHashCode());
                if (item.GetComponent<Rocket>() && item.GetComponent<Rocket>().IgnoreTrigger)
                {
                    item.GetComponent<Rocket>().IgnoreTrigger = false;
                    return;
                }
                if (!IsValidItem(isVertical ? item.pos.x : item.pos.y, isVertical ? startPos.x : startPos.y))
                    return;
                item.latestMoveCounter = 0;
                var tmp = item.canCreateSpriteTarget;
                item.canCreateSpriteTarget = false;
                if (thisBonusParent != null)
                {
                    if (isVertical)
                    {
                        Field.Instance.blockColumn[item.pos.x] = gameObject;
                    }
                    item.DestroyItemStart(false, thisBonusParent.delayToDestroy);

                }
                else
                {
                    item.DestroyItemStart();
                }

                DOVirtual.DelayedCall(1f, () =>
                {
                    item.canCreateSpriteTarget = tmp;
                });
            }
        }

        private bool IsItemCollided(Item item)
        {
            return items.Contains(item.GetHashCode());
        }

        bool IsValidItem(int n, int startPosParams)
        {
            return Mathf.Abs(startPosParams - n) <= wide/2;
        }
    }
}