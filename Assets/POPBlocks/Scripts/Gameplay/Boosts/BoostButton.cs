using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using POPBlocks.Scripts.GameGUI.Popups;
using POPBlocks.Scripts.Items;
using POPBlocks.Scripts.Items.BonusItems;
using POPBlocks.Scripts.LevelHandle;
using POPBlocks.Scripts.Pool;
using POPBlocks.Scripts.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace POPBlocks.Scripts.Boosts
{
    /// <summary>
    /// Boost activation button, used in play_01_menu popup and game scene
    /// </summary>
    public class BoostButton : MonoBehaviour
    {
        //boost type
        public Canvas canvas;
        public GameObject selectEffect;
        public BoosterShower boosterShower;
        public BoostType boostType;
        //GUI element for boost count
        public TextMeshProUGUI guiCounter;

        public TextMeshProUGUI levelText;
        //count variable
        public int count;
        //boost parameters from settings
        [HideInInspector]public BoostParameters parameters;
        //icon GUI object transform
        public Transform icon;
        //lock object reference
        public GameObject lockObject;
        //Event triggers if boost selected
        public UnityEvent OnSelected;
        //Event triggers if boost unselected
        public UnityEvent OnUnSelected;
        //true if boost selected
        [HideInInspector] public bool selected;
        [SerializeField] private GameObject buyButton;
        [SerializeField] private GameObject countObject;
        public GameObject checkObject;

        private static bool IsSpending;
        private static bool IsBuying;
        private static bool IsProcessing;

        //count property
        public int Count
        {
            get => count;
            set
            {
                count = value;
                PlayerData.Instance.UpdateBooster(boostType, count);
                UpdateText();
            }
        }

        private void Start()
        {
            parameters = Resources.Load<BoostSettings>("Settings/BoostSettings").boosts.First(i => i.boostType == boostType);
            int instanceLevelNum = PlayerData.Instance.CurrentLevel;
            if (LevelManager.Instance != null) instanceLevelNum = LevelManager.Instance.levelNum;
            levelText.text = "Level " + parameters.openLevel;
            if(instanceLevelNum < parameters.openLevel) Lock();
        }

        private void OnEnable()
        {
            UpdateCount();
        }

        //Update GUI valueP
        public void UpdateText()
        {
            buyButton.SetActive(count <= 0 && !selected);
            countObject.SetActive(count > 0 && !selected);

            guiCounter.text = Count.ToString();
        }

        //spend boost from play popup
        public void SpendBoost()
        {
            if(LevelManager.Instance && (LevelManager.Instance.GameState == GameState.Win ||
                                         LevelManager.Instance.GameState == GameState.PreWin ||
                                         LevelManager.Instance.GameState == GameState.PreWinAnimation))
            {
                return;
            }
            IsBuying = false;
            if (!selected)
            {
                if (Count > 0)
                {
                    selected = true;
                    OnSelected?.Invoke();
                }
                else
                {
                    var popup = (BoostShop) PopupManager.Instance.boostShop.Show();
                    popup.SetBoost(parameters, icon, Vector3.one);
                    popup.Show();
                    popup.OnHide += UpdateCount;
                }
            }
            else
            {
                selected = false;
                OnUnSelected?.Invoke();
            }
            UpdateCount();
        }

        //spend boost from game scene
        public void SpendBoostGame()
        {
            if((LevelManager.Instance && (LevelManager.Instance.GameState == GameState.Win ||
                                          LevelManager.Instance.GameState == GameState.PreWin ||
                                          LevelManager.Instance.GameState == GameState.PreWinAnimation)) 
               || IsProcessing
               || (LevelManager.Instance && LevelManager.Instance.IsBonusItemActivating))
            {
                return;
            }
            IsBuying = false;
            if (lockObject.activeSelf) return;
            if (Count > 0 && !selected)
            {
                Select();
            }
            else if (Count >= 0 && selected && LevelManager.Instance.GameState == GameState.Playing)
            {
                Count++;
                Unselect();
            }
            else if (Count <= 0)
            {
                var popup = (BoostShop) PopupManager.Instance.boostShop.Show();
                popup.SetBoost(parameters, icon, Vector3.one * 0.6f);
                IsBuying = true;
                popup.Show();
                popup.OnHide += ()=>
                {
                    UpdateCount();
                    if (Count > 0)
                    {
                        Select();
                    } else
                    {
                        Unselect();
                    }
                };
            }
        }

        private void Select()
        {
            if(IsBuying && boostType == BoostType.Shuffle) return;
            selected = true;
            if (boostType == BoostType.Shuffle)
            {
                if (!IsSpending)
                {
                    Count--;
                }
            }
            else
            {
                Count--;
            }
            if(checkObject) checkObject.SetActive(true);
            if(selectEffect) selectEffect.SetActive(true);
            if(canvas) canvas.sortingOrder = 10;
            GameManager.Instance.boostTypesGame.Add(boostType);
            if (boosterShower && boostType != BoostType.Shuffle)
            {
                LevelManager.Instance.HighlightItems(true);
                LevelManager.Instance.StopHintAll();
                if (LevelManager.Instance.GameState == GameState.Playing)
                {
                    boosterShower.Show();
                    boosterShower.UpdateDetail(parameters, icon, Vector3.one * 0.6f);
                }
            }
            OnSelected?.Invoke();
            if (boostType == BoostType.Shuffle)
            {
                ProceedBoost(boostType, null);
                Unselect();
            }
        }

        //unselect boost
        public void Unselect()
        {
            if (boosterShower)
            {
                boosterShower.Hide();
                LevelManager.Instance.HighlightItems(false);
                LevelManager.Instance.Hint();
            }
            if(checkObject) checkObject.SetActive(false);
            selected = false;
            if(selectEffect) selectEffect.SetActive(false);
            GameManager.Instance.boostTypesGame.Clear();
            if (canvas)
            {
                canvas.sortingOrder = 1;
                canvas.sortingLayerName = "UI";
            }
            OnUnSelected?.Invoke();
        }

        //lock boost
        public void Lock()
        {
            lockObject.SetActive(true);
            countObject.SetActive(false);
            buyButton.SetActive(false);
            GetComponent<Button>().interactable = false;
            icon.gameObject.SetActive(false);
        }

        //unlock boost
        public void Unlock()
        {
            if (LevelManager.Instance.levelNum < parameters.openLevel) return;
            GetComponent<Button>().interactable = true;
            lockObject.SetActive(false);
            icon.gameObject.SetActive(true);
            UpdateCount();
        }

        //update count value
        private void UpdateCount()
        {
            count = PlayerData.Instance.GetBoosterCount(boostType);
            UpdateText();
        }

        //activate boost
        public static void ProceedBoost(BoostType boostType, Item item, Action callback = null)
        {
            TinySauce.TrackCustomEvent("BoostUsed", new Dictionary<string, object>()
            {
                {"BoostType", boostType.ToString()},
                {"Level", LevelManager.Instance.levelNum}
            });
            GameObject o;
            IsProcessing = true;
            switch (boostType)
            {
                case BoostType.Hammer:
                    o = Instantiate(Resources.Load<GameObject>("Prefabs/booster_hammer_effect"), item.transform.position + new Vector3(1f, -0.5f), Quaternion.identity);
                    LevelManager.Instance.blockFalling = true;
                    var hammer = o.GetComponent<HammerBooster>();
                    hammer.Prepare();
                    hammer.OnHit += () =>
                    {
                        Field.Instance.AnimateWave(item.transform.position);
                        BoostAnimationFinished(boostType, item);
                    };
                    hammer.OnComplete += () =>
                    {
                        DOVirtual.DelayedCall(1f, () =>
                        {
                            IsProcessing = false;
                            callback?.Invoke();
                            Destroy(o);
                        }).SetLink(o.gameObject);
                    };
                    hammer.Use();
                    break;
                case BoostType.BoxingGlove:
                    o = Instantiate(Resources.Load<GameObject>("Prefabs/car_booster"), new Vector3(-8, item.transform.position.y-0.3f), Quaternion.Euler(0,0,0));
                    var glove = o.GetComponent<BoxingGloveBooster>();
                    var y = item.transform.position.y;
                    var squareInRow = Field.Instance.GetSquareRow(item.pos.y);
                    glove.PushIn();
                    LevelManager.Instance.blockFalling = true;
                    var lastItem = squareInRow[^1];
                    glove.rocketTrigger.startPos = item.pos;
                    glove.rocketTrigger.StartTrigger(null);
                    o.transform.DOMove(new Vector3(lastItem.transform.position.x, y), 0.7f).SetEase(Ease.InQuint).SetLink(o.gameObject).OnComplete(()=>
                    {
                        glove.Stop();
                        glove.OnPushInAnimationEnd();
                        Camera.main.transform.DOShakePosition(0.2f, new Vector3(2, 0, 0), 100, 180);
                        DOVirtual.DelayedCall(0.5f, () =>
                        {
                            glove.PushOut();
                            o.transform.DOMove(new Vector3(-10, y), 0.5f).SetLink(o.gameObject).OnComplete(() =>
                            {
                                LevelManager.Instance.blockFalling = false;
                                IsProcessing = false;
                                callback?.Invoke();
                                Destroy(o);
                            });
                        }).SetLink(o.gameObject);
                    });
                    break;
                case BoostType.Anvil:
                    var itemSize = item.size;
                    var itemX = itemSize.x > 1 ? item.transform.position.x - (itemSize.x - 1) * 0.5f : item.transform.position.x;
                    LevelManager.Instance.blockFalling = true;
                    o = Instantiate(Resources.Load<GameObject>("Prefabs/rocket_booster"), new Vector3(itemX, 8), Quaternion.identity);
                    if (LevelManager.Instance.GameState == GameState.Tutorial) o.GetComponent<SpriteRenderer>().sortingLayerName = "Popups";
                    o.transform.DOMove(new Vector3(itemX, -10), 15.5f).SetLink(o.gameObject).SetEase(Ease.InQuint).SetSpeedBased().OnComplete(()=>
                    {
                        var fx = ObjectPooler.Instance.GetPooledObject("AnvilHitExplosionParticle");
                        var particlePoolHandler = fx.GetComponentInChildren<ParticlePoolHandler>();
                        if (particlePoolHandler != null)
                        {
                            particlePoolHandler.Completed.AddListener(() =>
                            {
                                ObjectPooler.Instance.PutBack(fx);
                            });
                        }
                        fx.transform.position = new Vector3(itemX, -10);
                        Camera.main.transform.DOShakePosition(0.2f, new Vector3(0, 2, 0), 100, 180);
                        DOVirtual.DelayedCall(0.5f, () =>
                        {
                            LevelManager.Instance.blockFalling = false;
                            o.gameObject.SetActive(false);
                        }).SetLink(o.gameObject);
                        DOVirtual.DelayedCall(1.5f, () =>
                        {
                            IsProcessing = false;
                            callback?.Invoke();
                            Destroy(o);
                        }).SetLink(o.gameObject);
                    });
                    var rocketTrigger = o.GetComponent<RocketTrigger>();
                    rocketTrigger.startPos = item.pos;
                    rocketTrigger.StartTrigger(null);
                    break;
                case BoostType.Shuffle:
                    if (IsSpending) return;
                    SoundBase.Instance.PlayOneShot(SoundBase.Instance.shuffle);
                    IsSpending = true;
                    var list = Field.Instance.items.Where(i =>!(i is null) && i.colorComponent != null && i.CompareTag("Item") && i.colorComponent.Length > 0);
                    list.ForEachY(i => i.SqueezeAnimation(()=>i.colorComponent[0].RandomizeColor(new int[0]), ()=>
                    {
                        callback?.Invoke();
                        IsSpending = false;
                        IsProcessing = false;
                        LevelManager.Instance.FinishDestroy();
                    }, 0.2f));

                    break;
            }

            var boostButtons = FindObjectsOfType<BoostButton>().Where(i => i.selected);
            if(boostButtons.Any())
                boostButtons.First().Unselect();
        }

        static IEnumerator WaitFor(float sec, Action action)
        {
            yield return new WaitForSeconds(sec);
            action?.Invoke();
        }

        //Boost animation finished
        static void BoostAnimationFinished(BoostType boostType, Item item)
        {
            switch (boostType)
            {
                case BoostType.Hammer:
                    if (item.overlapItem)
                    {
                        if (item.name != "Toy")
                        {
                            LevelManager.Instance.moveCounter++;
                            item.overlapItem.DestroyItemStart();
                        }
                    }
                    else switch (item.explodable)
                    {
                        case false:
                            LevelManager.Instance.moveCounter++;
                            item.DestroyObstacles(item);
                            break;
                        case true:
                            LevelManager.Instance.moveCounter++;
                            item.DestroyItemStart();
                            break;
                    }

                    break;
                case BoostType.Shuffle:
                    var list = Field.Instance.items.Where(i => i.CompareTag("Item") && i.colorComponent.Length > 0);
                    foreach (var item1 in list)
                    {
                        item1.colorComponent[0].RandomizeColor(new int[0]);
                    }

                    break;
            }
        }
    }


    public enum BoostType
    {
        Rocket,
        Bomb,
        Disco,
        Hammer,
        BoxingGlove,
        Anvil,
        Shuffle,
        None
    }
}