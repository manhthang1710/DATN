using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace POPBlocks.Scripts.GameGUI.Popups
{
    public class PopupManager : MonoBehaviour
    {
        public static PopupManager Instance;
        public List<Popup> loadingLevels;
        public Popup settings;
        public Popup rateUs;
        public Popup win;
        public Popup lose;
        public Popup chest;
        public Popup openChest;
        public Popup episodeUnlocked;
        public Popup purchaseNotification;
        public Popup notEnoughCoins;
        public Popup exit;
        public Popup life_shop;
        public Popup outOfMoves;
        public Popup play1;
        public Popup play2;
        public Popup boostShop;
        public Popup preComplete;
        public Popup bonusSpin;
        public Popup openDailyReward;
        public Popup noMatches;
        public Popup[] tutorial;
        public NoAdsPopup noAds;
        public Popup shop;
        public bool noFade;
        public Image fader;
        public RectTransform unmask;
        private string lastPopup;
        private DebugSettings debugSettings;
        
        public UnityEvent OnPopupShowed;
        public UnityEvent OnPopupHided;

        private void Awake()
        {
            Instance = this;
        }
        
        public void ShowRandDomLoadingLevel(Action cb = null)
        {
            var rand = UnityEngine.Random.Range(0, loadingLevels.Count);
            var loading = loadingLevels[rand];
            loading.Show();
            DOVirtual.DelayedCall(1, () =>
            {
                cb?.Invoke();
            }).SetLink(gameObject);
        }

        private void Start()
        {
            debugSettings = Resources.Load<DebugSettings>("Settings/DebugSettings");
            ShowDailyReward();
        }
        private void OnEnable()
        {
            Popup.OnShowPopup += OnShowPopup;
            Popup.OnHidePopup += OnHidePopup;
        }
        
        private void OnDisable()
        {
            Popup.OnShowPopup -= OnShowPopup;
            Popup.OnHidePopup -= OnHidePopup;
        }

        private void OnHidePopup(string popupname)
        {
            OnPopupHided?.Invoke();
        }

        private void OnShowPopup(string popupname)
        {
            lastPopup = popupname;
            OnPopupShowed?.Invoke();
        }

        public void FadeIn()
        {
            if (!noFade)
            {
                fader.gameObject.SetActive(true);
                fader.DOFade(0.8f, 0.3f).SetLink(fader.gameObject);
            }
        }

        public void FadeOut(string popupName = "", TweenCallback callback = null)
        {
            if (popupName == "") popupName = lastPopup;
            if (!noFade /*&& popupName == lastPopup*/)
                fader.DOFade(0f, 0.3f).OnComplete(()=>
                {
                    callback?.Invoke();
                }).SetLink(fader.gameObject);
        }

        private void Update()
        {
            
        }

        public void Show(string menuName)
        {
            GetAttribute<Popup>(menuName).Show();
        }

        public T GetAttribute<T>(string _name)
        {
            return (T) typeof(PopupManager).GetField(_name).GetValue(this);
        }

        public bool IsAnyPopupOpen()
        {
            return transform.childCount > 2;
        }

        private void ShowDailyReward()
        {
            // if (!ServerTime.THIS.dateReceived)
            // {
            //     ServerTime.OnDateReceived += ShowDailyReward;
            // }
            //
            // var DateReward = PlayerPrefs.GetString("DateReward", default(DateTime).ToString());
            // var dateTimeReward = DateTime.Parse(DateReward);
            // DateTime testDate = ServerTime.THIS.serverTime;
            //
            // if (SceneManager.GetActiveScene().name == "main")
            // {
            //     if (DateReward == "" || DateReward == default(DateTime).ToString())
            //         PopupManager.Instance.dailyReward.Show(false,CheckMainMenu);
            //     else
            //     {
            //         var timePassedDaily = testDate.Subtract(dateTimeReward).TotalDays;
            //         if (timePassedDaily >= 1)
            //             PopupManager.Instance.dailyReward.Show(false,CheckMainMenu);
            //         else PopupManager.Instance.mainMenu.Show();
            //     }
            // }
        }

        public void HideMask()
        {
            unmask.gameObject.SetActive(false);
        }

        public void SetUnMask(Rect rect)
        {
            unmask.gameObject.SetActive(true);
            unmask.anchoredPosition = rect.min;
            unmask.sizeDelta = rect.size;
        }
        
        public void SetUnMask(Vector2 position, Vector2 size)
        {
            unmask.gameObject.SetActive(true);
            unmask.position = position;
            unmask.sizeDelta = size;
        }
    }
}