using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using POPBlocks.Scripts.Effects;
using POPBlocks.Scripts.LevelHandle;
using POPBlocks.Scripts.Pool;
using POPBlocks.Scripts.Utils;
using UnityEngine;
using UnityEngine.Rendering;

namespace POPBlocks.Scripts.Items.BonusItems
{
    public class Pinwheel : BonusItem
    {
        public GameObject normalPinwheel;
        public GameObject doublePinwheel;
        public GameObject LightningPrefab;
        public DoubleDiscoExplosion doubleDiscoExplosion;
        public ColorComponent[] colorComponents;
        public GameObject startExplosionEffect;
        public GameObject explosionEffect;
        public Animator discoAnimator;
        public SpriteColorChanged spriteColorChanged;
        
        private List<Lightning> lightnings = new List<Lightning>();

        public override void OnEnable()
        {
            base.OnEnable();
            discoAnimator.Rebind();
            normalPinwheel.SetActive(true);
            doublePinwheel.SetActive(false);
            startExplosionEffect.SetActive(false);
            explosionEffect.SetActive(false);
            spriteColorChanged.SetColor(Color);
            StopAllCoroutines();
        }

        public override int Color
        {
            get => base.Color;
            set
            {
                base.Color = value;
                spriteColorChanged.SetColor(value);
            }
        }

        public override void ActivateBonus(bool byTouch, Action callback)
        {
            base.ActivateBonus(byTouch, callback);
            if (doubleBonus || !gameObject.activeSelf) return;
            LevelManager.Instance.moveCounter++;
            StartCoroutine(ActivationEffect(callback));
        }

        IEnumerator ActivationEffect(Action callback, Item secondBonus=null)
        {
            if (!(secondBonus is null) && secondBonus.bonus.type == BonusItemTypes.Disco)
            {
                normalPinwheel.SetActive(false);
                doublePinwheel.SetActive(true);
                SoundBase.Instance.PlayOneShot(SoundBase.Instance.pinWheelSound[2]);
            }
            else
            {
                SoundBase.Instance.PlayOneShot(SoundBase.Instance.pinWheelSound[1]);
            }
            int sc = 0;
            GetComponent<SortingGroup>().sortingOrder = 1000;
            startExplosionEffect.SetActive(true);
            SetLayer(1, "UI");
            discoAnimator.SetBool("explode", true);
            falling = true;
            yield return new WaitForSeconds(1f);

            List<Item> list2 = new List<Item>();
            var list = Field.Instance.items.Where(i => i != null && i.CanUseColor && i.Color == Color && i.bonus?.type != BonusItemTypes.Disco && i.matchable && Field.Instance.IsItemValidate(i) && !i.falling);
            if(secondBonus == null || secondBonus.bonus.type != BonusItemTypes.Disco)
            {
                int i = 0;
                foreach (var item1 in list)
                {
                    if (item1 != null && item1.explodable)
                    {
                        CreateLightning(transform.position, item1.transform.position);
                        item1.Shake();
                        SoundBase.Instance.PlayOneShot(SoundBase.Instance.pinWheelSound[0]);

                        yield return new WaitForSeconds(0.1f);
                        sc += item1.score;
                        item1.latestMoveCounter = 0;
                        if (item1.overlapItem != null) item1.overlapItem.destroyWithItem = true;
                        // item1.DestroyItemStart(false, 0, noEffect: false, effectName: "", destroyAround: true);
                        if (secondBonus != null)
                        {
                            var item = Field.Instance.CreateItem(secondBonus.name, item1.index, item1.pos);
                            list2.Add(item);
                            LevelManager.Instance.destroyingBonusesList.Add(item);
                        }
                    }
                    i++;
                }
                for ( i = 0; i < 10; i++)
                {
                    if(!Field.Instance.items.Any(z => z != null && z.matchable && z.Color == Color)) break;
                    var item1 = Field.Instance.items.Where(z => z != null  && z.CanUseColor && z.Color == Color && z.gameObject.activeSelf).NextRandom();
                    if (item1 != null && item1.explodable && Field.Instance.IsItemValidate(item1) && !item1.falling)
                    {
                        CreateLightning(transform.position, item1.transform.position);
                        SoundBase.Instance.PlayOneShot(SoundBase.Instance.pinWheelSound[0]);
                        item1.Shake();

                        yield return new WaitForSeconds(0.1f);
                        sc += item1.score;
                        item1.latestMoveCounter = 0;
                        if (item1.overlapItem != null) item1.overlapItem.destroyWithItem = true;
                        // item1.DestroyItemStart(false, 0, noEffect: false, effectName: "", destroyAround: true);
                        if (secondBonus != null)
                        {
                            var item = Field.Instance.CreateItem(secondBonus.name, item1.index, item1.pos);
                            list2.Add(item);
                            LevelManager.Instance.destroyingBonusesList.Add(item);
                        }
                    }
                }
                secondBonus?.DestroyItemFinish();
            }
            else if (secondBonus != null && secondBonus.bonus.type == BonusItemTypes.Disco)
            {
                secondBonus.bonus.activated = true;
                bonus.activated = true;
                yield return new WaitForSeconds(1.3f);
                Instantiate(doubleDiscoExplosion, transform.position, Quaternion.identity);
                yield return new WaitForSeconds(1f);
                secondBonus.DestroyItemFinish();
                DestroyItemFinish();
            }
            ExplosionEffect();
            lightnings.ForEachY(i => i.Kill());
            lightnings.Clear();
            list.ForEachY(i => i.DestroyItemStart(false, 0, noEffect: false, effectName: "", destroyAround: true));
            Field.Instance.PinwheelEffectFinish(callback, list2, sc, this, secondBonus);
            callback?.Invoke();
        }

        public override void DoubleBonusStartAnimation(BonusItem secondBonus, Action callback, float time)
        {
            activated = true;
            secondBonus.activated = true;
            StartCoroutine(AnimateDouble(secondBonus, time, callback));
            base.DoubleBonusStartAnimation(secondBonus, callback, time);
        }

        IEnumerator AnimateDouble(Item secondBonus, float time, Action callback)
        {
            secondBonus.SetLayer(99);
            SetLayer(200);
            var v2 = secondBonus.transform.position;
            var v1 = transform.position;
            var rocketPos = v1 + (v2 - v1) / 2f;
            var rotatedRocketPos = v2 + (v1 - v2) / 2f;
            secondBonus.transform.DOMove(rotatedRocketPos, time).SetLink(secondBonus.gameObject);
            transform.DOMove(rocketPos, time).SetLink(gameObject);
            yield return new WaitForSeconds(time);
            StartCoroutine(ActivationEffect(callback, secondBonus));
        }
        
        private void ExplosionEffect()  
        {
            explosionEffect.SetActive(true);
            var obj = ObjectPooler.Instance.GetPooledObject("DiscoExplodeParticle");
            var particlePoolHandler = obj.GetComponentInChildren<ParticlePoolHandler>();
            if (particlePoolHandler != null)
            {
                particlePoolHandler.Completed.AddListener(() =>
                {
                    ObjectPooler.Instance.PutBack(obj);
                });
            }
            obj.transform.position = transform.position;
        }

        private void CreateLightning(Vector3 pos1, Vector3 pos2)
        {
            var go = Instantiate(LightningPrefab, Vector3.zero, Quaternion.identity);
            var lightning = go.GetComponent<Lightning>();
            lightnings.Add(lightning);
            lightning.SetLight(pos1, pos2);
        }
    }
}