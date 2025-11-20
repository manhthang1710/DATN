

using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using POPBlocks.Scripts.Items;
using POPBlocks.Scripts.Pool;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace POPBlocks.Scripts.LevelHandle
{
    public class TargetObject : MonoBehaviour
    {
        public TextMeshProUGUI countUI;
        private int count;
        public GameObject check;
        public TargetSprite targetBind;
        public int Type;
        public List<Sprite> sprites;
        public Image image;
        private bool done;
        public bool updatable = true;
        public bool isPlayAnimation;
        public int Count
        {
            get => count;
            set
            {
                count = value;
                UpdateTarget();
            }
        }

        public TargetSprite TargetBind
        {
            get => targetBind;
            set
            {
                targetBind = value;
                targetBind.hash = targetBind.sprites.Select(i => i.GetHashCode()).ToArray();
                Count = targetBind.count;
                UpdateTargetFromField();
                UpdateTarget();
                if (check != null) check.SetActive(false);
            }
        }

        public void UpdateTargetFromField()
        {
            if (targetBind.countFromField && updatable)
            {
                Count = CountFromField(targetBind.hash);
                // if (Count == 0) gameObject.SetActive(false);
                // /*else*/ countUI?.gameObject.SetActive(true);
            }
        }

        private int CountFromField(int[] targetBindSprites)
        {
            var items = FindObjectsByType<Item>(FindObjectsSortMode.None);
            var countFromField = items.SelectMany(i => i.spritesHash).Count(i => targetBindSprites.Any(x => x == i));
            if (countFromField == 0)
            {
                var overlapItems = FindObjectsByType<OverlapItem>(FindObjectsSortMode.None);
                countFromField = overlapItems.Select(i => i.spritesHash[0]).Count(i => targetBindSprites.Any(x => x == i));
            }
            return countFromField;
        }

        private void UpdateTarget()
        {
            if (countUI != null)
            {
                countUI.text = Count.ToString();
                if (Count <= 0)
                {
                    if (check != null) check.SetActive(true);
                    countUI.gameObject.SetActive(false);
                    done = true;
                }
                else
                {
                    done = false;
                    countUI.gameObject.SetActive(true);
                }
            }
        }

        private void OnEnable()
        {
            LevelManager.OnDestroySprite += OnCheck;
        }

        private void OnDisable()
        {
            LevelManager.OnDestroySprite -= OnCheck;
        }

        private void OnCheck(Sprite spr, Vector2 pos, Item item, Action<bool> action, bool isCreateSpriteTarget)
        {
            if ((item.colorComponent.Length == 0 && TargetBind.hash.Intersect(item.spritesHash).Any()) || TargetBind.hash.Any(i => i == spr.GetHashCode()) ||
                (item.Type == Type && item.CanUseColor))
            {
                if(Count > 0)
                {
                    if (TargetBind.prefab != null)
                    {
                        spr = image.sprite;
                    }

                    if (isCreateSpriteTarget)
                    {
                        AnimateSprite(spr, pos, 1f, item, transform.position,
                            Vector3.down * 0.5f + new Vector3(Random.Range(-.5f, .5f), 0),
                            () => OnAnimationCompleted(action));
                    }
                    else
                    {
                        DOVirtual.DelayedCall(0.2f, () => OnAnimationCompleted(action)).SetLink(gameObject);
                    }

                    isPlayAnimation = true;
                }
                else
                {
                    LevelManager.Instance.CheckMovesAndTargets();
                }
            }
            else if(item.fallAfter && !item.fallAnimated)
            {
                var v = new Vector3(-item.transform.position.x * Random.Range(0.1f, 0.5f), 2,0);
                AnimateSprite(spr, pos, 1f, item, (item.transform.position+v) + Vector3.down * 10, v);
            }
            
        }

        private void OnAnimationCompleted(Action<bool> action)
        {
            if (TargetBind.countFromField)
            {
                Count = CountFromField(TargetBind.hash);
            }
            else
            {
                Count--;
            }
            
            var obj = ObjectPooler.Instance.GetPooledObject("ComboCreationParticle");
            obj.transform.position = transform.position;
            var particlePoolHandler = obj.GetComponentInChildren<ParticlePoolHandler>();
            if (particlePoolHandler != null)
            {
                particlePoolHandler.Completed.AddListener(() =>
                {
                    ObjectPooler.Instance.PutBack(obj);
                });
            }

            DOVirtual.DelayedCall(0.1f, () =>
            {
                isPlayAnimation = false;
            });
            action?.Invoke(false);
        }

        private void AnimateSprite(Sprite spr, Vector2 pos, float time, Item item, Vector3 targetPosition, Vector3 randomOffset, Action callback = null)
        {
            item.fallAnimated = true;
            var itemCollection = ObjectPooler.Instance.GetPooledObject("TargetCollectSprite");
            var collectItemAnimation = itemCollection.GetComponent<CollectItemAnimation>();
            if (collectItemAnimation != null)
            {
                collectItemAnimation.spriteRenderer.sprite = spr;
                collectItemAnimation.transform.localScale = item.transform.localScale * 0.9f;
                collectItemAnimation.transform.position = pos;
                collectItemAnimation.StartCollectAnimation(targetPosition, () =>
                {
                    callback?.Invoke();
                    ObjectPooler.Instance.PutBack(itemCollection.gameObject);
                });
            }
        }

        public bool IsDone() => done;
    }
}