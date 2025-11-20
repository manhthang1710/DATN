using System.Collections;
using POPBlocks.Scripts.Scriptables;
using UnityEngine;
#if EPSILON || PLAYFAB
using POPBlocks.Server.Network;
using POPBlocks.Server.Network.Leadboard;
#endif

namespace POPBlocks.Scripts.GameGUI.Popups
{
    class MenuComplete : Popup
    {
        public GameObject star;
        #if EPSILON || PLAYFAB
        public LeadboardManager LeadboardManager;
        #endif
        private void OnEnable()
        {
            if (Time.timeScale == 100) Time.timeScale = 1;
            star.SetActive(false);
        }
        
        protected override void AfterShowAnimation()
        {
            ShowLeadboard();
            base.AfterShowAnimation();
            ShowStars();
        }
        
        void ShowLeadboard()
        {
            #if EPSILON || PLAYFAB
            LeadboardManager.level = GameManager.Instance._mapProgressManager.CurrentLevel;
            LeadboardManager.gameObject.SetActive(true);
            #endif
        }

        public void LoginOnComplete()
        {
            #if EPSILON
            NetworkManager.dataManager.DownloadPlayerData();
            #endif
        }

        private void ShowStars()
        {
            star.SetActive(true);
        }

        public void Home()
        {
            var settings = Resources.Load<GameSettings>("Settings/GameSettings");
            switch (settings.mapType)
            {
                case MapTypes.GridLevels:
                    OpenScene("grid");
                    break;
                case MapTypes.ScrollingsMap:
                    OpenScene("map");
                    break;
                case MapTypes.NoMap:
                    OpenScene("main");
                    break;
            }
        }

        public void Next()
        {
            if (LevelManager.Instance.gameSettings.afterLevel <= PlayerData.Instance.CurrentLevel)
            {
                GameManager.Instance.openNextLevel = true;
                PlayerData.Instance.CurrentLevel++;
                PopupManager.Instance.ShowRandDomLoadingLevel(Home);
            }
            else
            {
                GameManager.Instance.openNextLevel = true;
                PlayerData.Instance.CurrentLevel++;
                PopupManager.Instance.ShowRandDomLoadingLevel(() =>
                {
                    OpenScene("game");
                });
            }
            UpdateChestData();
            PlayerPrefs.SetInt("FirstLoaded", 1);
        }

        private void UpdateChestData()
        {
            PlayerPrefs.SetInt("NeedCheck", 1);
            PlayerData.Instance.StarChestCount++;
            PlayerData.Instance.LevelChestCount++;
            PlayerData.Instance.SpinCount++;
            PlayerPrefs.Save();
            
        }
    }
}