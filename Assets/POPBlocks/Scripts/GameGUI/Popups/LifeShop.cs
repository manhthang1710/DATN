

using System.Collections.Generic;
using POPBlocks.Scripts.Scriptables;
using TMPro;
using UnityEngine;

namespace POPBlocks.Scripts.GameGUI.Popups
{
    class LifeShop : Popup
    {
        private GameSettings gameSettings;
        public TextMeshProUGUI price;
        private RewardPopup instanceRewardPopup;
        [SerializeField] private List<GameObject> lives;

        private void OnEnable()
        {
            gameSettings = Resources.Load<GameSettings>("Settings/GameSettings");
            price.text = gameSettings.refillLifeCost.ToString();
            OnFillLive(GameManager.Instance.lives.GetValue());
            if(GameManager.Instance.lives.GetValue() == gameSettings.CapOfLife) Hide();
        }

        public void OnFillLive(int life)
        {
            for (int i = 0; i < life; i++)
            {
                lives[i].SetActive(true);
            }
        }

        public void BuyLife()
        {
            if (GameManager.Instance.Purchasing(gameSettings.refillLifeCost))
            {
                GameManager.Instance.lives.RestoreDefault();
                Hide();
            }
        }
        
        public void FailedToShowOrClosed()
        {
            
        }
        
        public void StartRewarded()
        {
            
        }

        public void OnRewarded()
        {
            GameManager.Instance.lives.RestoreDefault();
            Hide();
        }
    }
}