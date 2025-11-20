

using System.Linq;
using DG.Tweening;
using POPBlocks.Scripts.LevelHandle;
using POPBlocks.Scripts.Utils;
using UnityEngine;

namespace POPBlocks.Scripts.Items
{
    public class JellySpreading : Item
    {
        private static bool jellyDestroyed;
        private static bool jellySpreaded;

        public override void OnEnable()
        {
            LevelManager.OnAfterMove += OnAfterMove;
            LevelManager.OnStartMove += OnStartMove;
            base.OnEnable();
        }

        public override void OnDisable()
        {
            LevelManager.OnAfterMove -= OnAfterMove;
            LevelManager.OnStartMove -= OnStartMove;
            base.OnDisable();
        }

        private void OnStartMove()
        {
            jellySpreaded = false;
            jellyDestroyed = false;
        }

        private void OnAfterMove()
        {
            if (!jellyDestroyed && !jellySpreaded)
            {
                jellySpreaded = true;
                var list = FindObjectsOfType<JellySpreading>().Select(i => i).OrderByDescending(i=>i.pos.y);
                foreach (var item1 in list)
                {
                    var crossItems = Field.Instance.GetItemsCross(item1).Where(i=>i != null && i.overlapItem==null).Randomize();
                    foreach (var crossItem in crossItems)
                    {
                        if (crossItem.simpleItem)
                        {
                            var item = crossItem.GetComponent<ItemTypeChanger>().SetType("JellySpreading");
                            item.transform.localScale = Vector3.zero;
                            item.transform.DOScale(Vector3.one, 0.5f).SetLink(item.gameObject);
                            LevelManager.Instance.UpdateTargets();
                            return;
                        }
                    }
                }
            }
        }

        public override void DestroyItemStart(bool noScore, float delay = 0, bool noEffect = false, string effectName = "", bool destroyAround = false)
        {
            jellyDestroyed = true;
            base.DestroyItemStart(noScore,  0, noEffect: noEffect);
        }

        protected override void DestroyObstacle(Item itemDestroyed)
        {
            base.DestroyObstacle(itemDestroyed);
            DestroyItemStart(false, 0);
        }
    }
}