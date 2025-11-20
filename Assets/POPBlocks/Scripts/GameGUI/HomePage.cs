using System;
using System.Collections;
using DG.Tweening;
using POPBlocks.Scripts;
using POPBlocks.Scripts.Boosts;
using POPBlocks.Scripts.GameGUI.Popups;
using Taxi.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HomePage : MonoBehaviour
{
    [SerializeField] private GameObject buttonDailyReward;
    [SerializeField] private Button buttonPlay;
    [SerializeField] private ChestProgress starChest;
    [SerializeField] private ChestProgress levelChest;
    [SerializeField] private CoinCollection coinPrefab;
    [SerializeField] private Transform coinParent;
    [SerializeField] private Transform coinMoveTo;
    [SerializeField] private Transform coinBar;
    [SerializeField] private GameObject coinEffect;
    [SerializeField] private TextMeshProUGUI coinText;
    [SerializeField] private TextMeshProUGUI progressText;
    [SerializeField] private Slider progressSlider;
    [SerializeField] private DotNotification buttonSpinNotification;

    [SerializeField] private BoosterCollection boosterPrefab;
    [SerializeField] private Transform boosterParent;

    private bool IsNotificationDaily;
    private bool IsNotificationLevel;
    
    public void CheckRateUs()
    {
        var rateUs = PlayerPrefs.GetInt("RateUs", 0);
        var currentLevel = PlayerData.Instance.CurrentLevel;
        if (rateUs == 0 && currentLevel == 5)
        {
            PopupManager.Instance.rateUs.Show(false, () =>
            {
                PlayerPrefs.SetInt("RateUs", 1);
            });
        }
    }

    private void CheckDay()
    {   
        if (!ServerTime.THIS.dateReceived)
        {
            ServerTime.OnDateReceived += CheckDay;
        }

        var DateReward = PlayerData.Instance.DateReward;
        var dateTimeReward = DateTime.Parse(DateReward);
        DateTime testDate = ServerTime.THIS.serverTime;
        buttonDailyReward.gameObject.SetActive(false);

        if (DateReward == "" || DateReward == default(DateTime).ToString())
        {
            buttonDailyReward.gameObject.SetActive(true);
        }
        else
        {
            var timePassedDaily = testDate.Subtract(dateTimeReward).TotalDays;
            if (!(timePassedDaily >= 1)) return;
            buttonDailyReward.gameObject.SetActive(true);
        }
    }

    private void CheckDaySpin()
    {
        if (!ServerTime.THIS.dateReceived)
        {
            ServerTime.OnDateReceived += CheckDaySpin;
        }

        var dateSpin = PlayerData.Instance.DateSpin;
        var dateTimeSpin = DateTime.Parse(dateSpin);
        DateTime testDate = ServerTime.THIS.serverTime;
        IsNotificationDaily = false;

        if (dateSpin == "" || dateSpin == default(DateTime).ToString())
        {
            PlayerPrefs.SetInt("FreeSpin", 1);
            IsNotificationDaily = true;
        }
        else
        {
            var timePassedDaily = testDate.Subtract(dateTimeSpin).TotalDays;
            if (timePassedDaily >= 1)
            {
                PlayerPrefs.SetInt("FreeSpin", 1);
                IsNotificationDaily = true;
            }
        }        
        ShowNotification();
    }

    private void UpdateSpinProgress()
    {
        var spinLevelCount = PlayerData.Instance.SpinCount;
        if (spinLevelCount >= GameManager.Instance.gameSettings.spinLevelReach)
        {
            spinLevelCount = GameManager.Instance.gameSettings.spinLevelReach;
            IsNotificationLevel = true;
        }
        else
        {
            IsNotificationLevel = false;
        }
        progressText.text = spinLevelCount + "/" + GameManager.Instance.gameSettings.spinLevelReach;
        progressSlider.value = spinLevelCount / (float)GameManager.Instance.gameSettings.spinLevelReach;
        ShowNotification();
    }

    private void ShowNotification()
    {
        if(IsNotificationLevel || IsNotificationDaily)
        {
            buttonSpinNotification.gameObject.SetActive(true);
        }
        else
        {
            buttonSpinNotification.gameObject.SetActive(false);
        }
    }

    private void Start()
    {
        CheckRateUs();
        UpdateSpinProgress();
        Popup.OnHidePopup += OnCheckReward;
        buttonPlay.interactable = true;
        buttonDailyReward.gameObject.SetActive(false);
        SoundBase.Instance.PlayMusic(SoundBase.Instance.musicMainMenu);
        starChest.Tapped.AddListener(() =>
        {
            if (starChest.IsFull)
            {
                var popup = (OpenChest) PopupManager.Instance.openChest.Show();
                popup.ChestData = starChest.ChestData;
                popup.PlayChestAnimation();
                popup.OnButtonOpenClicked += () =>
                {
                    starChest.OnCollect();
                    levelChest.CheckData();
                };
            }
            else
            {
                var popup = (ChestPopup) PopupManager.Instance.chest.Show();
                popup.SetChest(false, starChest.ChestData.Title, starChest.ChestData.Description);
            }
        });
        levelChest.Tapped.AddListener(() =>
        {
            if(levelChest.IsFull)
            {
                var popup = (OpenChest) PopupManager.Instance.openChest.Show();
                popup.ChestData = levelChest.ChestData;
                popup.PlayChestAnimation();
                popup.OnButtonOpenClicked += () =>
                {
                    levelChest.OnCollect();
                    levelChest.CheckData();
                };
            }
            else
            {
                var popup = (ChestPopup) PopupManager.Instance.chest.Show();
                popup.SetChest(true, levelChest.ChestData.Title, levelChest.ChestData.Description);
            }
        });
        levelChest.CheckData();
        CheckData();
    }
    
    void OnEnable()
    {
        if (ServerTime.THIS.dateReceived)
        {
            CheckDay();
            CheckDaySpin();
        }
        else
        {
            ServerTime.OnDateReceived += CheckDay;
            ServerTime.OnDateReceived += CheckDaySpin;
        }
    }
    
    private void OnCheckReward(string popupName)
    {
        if (popupName == "open_daily_reward_popup" || popupName == "BonusSpin" || popupName == "open_chest_popup")
        {
            CheckData();
            UpdateSpinProgress();
        }

        if (popupName == "open_daily_reward_popup")
        {
            CheckDay();
        }

        if (popupName == "BonusSpin")
        {
            CheckDaySpin();
        }
    }

    public void CheckData()
    {
        var needCheck = PlayerPrefs.GetInt("NeedCheck", 0);
        if (needCheck == 1)
        {
            starChest.PlayAnimation();
        }
        else
        {
            starChest.CheckData();
        }
        
        StartCoroutine(OnBonusCoin());
        StartCoroutine(OnBonusBooster());
    }
    
    private IEnumerator OnBonusBooster()
    {
        for (int i = 0; i < Enum.GetNames(typeof(BoostType)).Length; i++)
        {
            var boosterType = (BoostType) i;
            if(boosterType == BoostType.None)
                continue;
            // test
            // PlayerPrefs.SetInt("IncreaseBooster" + boosterType, 1);
            var increaseBooster = PlayerPrefs.GetInt("IncreaseBooster" + boosterType, 0);
            if (increaseBooster > 0)
            {
                buttonPlay.interactable = false;
                yield return new WaitForSeconds(0.1f);
                var booster = Instantiate(boosterPrefab, coinParent);
                booster.SetData(increaseBooster, boosterType);
                booster.StartSpawn(boosterParent, () =>
                {
                    buttonPlay.GetComponent<AnimationEventReceiver>().OnAnimationCompleted();
                    PlayerPrefs.SetInt("IncreaseBooster" + boosterType, 0);
                    Destroy(booster.gameObject);
                });   
                
            }
        }
    }

    private IEnumerator OnBonusCoin()
    {
        var coinBonus = PlayerPrefs.GetInt("IncreaseCoin", 0);
        if (coinBonus > 0)
        {
            GameManager.Instance.coins.DecrementValue(coinBonus);
            coinText.text = "+" + coinBonus;
            coinText.gameObject.SetActive(true);
            DOVirtual.DelayedCall(2f, () => 
            {
                coinText.gameObject.SetActive(false);
            }).SetLink(gameObject);
            SoundBase.Instance.PlayOneShot(SoundBase.Instance.coinSpawn);

            for (int i = 0; i < coinBonus; i++)
            {
                yield return new WaitForSeconds(0.03f);
                var coin = Instantiate(coinPrefab, coinParent);
                coin.StartSpawn(coinMoveTo, () =>
                {
                    GameManager.Instance.coins.IncrementValue(1);
                    SoundBase.Instance.PlayOneShot(SoundBase.Instance.coin);
                    PlayerPrefs.SetInt("IncreaseCoin", PlayerPrefs.GetInt("IncreaseCoin") - 1);
                    Instantiate(coinEffect, coinMoveTo);
                    coinBar.DOScale(0.9f, 0.1f).OnComplete(() =>
                    {
                        coinBar.transform.localScale = Vector3.one * 0.8f;
                    }).SetLink(coinBar.gameObject);
                    Destroy(coin.gameObject);
                });
            }
        } 
    }

    private void OnApplicationQuit()
    {
        PlayerPrefs.SetInt("NeedCheck", 0);
        PlayerPrefs.SetInt("FirstLoaded", 0);
        PlayerPrefs.SetInt("IncreaseCoin", 0);
    }

    private void OnDisable()
    {
        starChest.Tapped.RemoveAllListeners();
        levelChest.Tapped.RemoveAllListeners();
        Popup.OnHidePopup -= OnCheckReward;
        ServerTime.OnDateReceived -= CheckDay;
        ServerTime.OnDateReceived -= CheckDaySpin;
    }
}
