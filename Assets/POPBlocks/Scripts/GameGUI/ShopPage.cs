using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using POPBlocks.Scripts;
using POPBlocks.Scripts.Boosts;
using POPBlocks.Scripts.GameGUI.Popups;
using POPBlocks.Scripts.Integrations;
using POPBlocks.Scripts.Popups;
using POPBlocks.Scripts.Scriptables;
using POPBlocks.Scripts.Utils;
using UnityEngine;
using UnityEngine.Purchasing;
using Random = UnityEngine.Random;

public class ShopPage : MonoBehaviour
{
        public ShopItem[] shopItems;
        private ShopSettings shopSettings;
        private RewardPopup instanceRewardPopup;

        private void Start()
        {
            if (UnityInAppsIntegration.THIS.m_StoreController != null)
            {
                UpdateData();
            }
            else
            {
                UnityInAppsIntegration.THIS.onInitialized.AddListener(UpdateData);
            }
        }
        
        
        public void UpdateData()
        {
            shopSettings = Resources.Load<ShopSettings>("Settings/ShopSettings");
            shopItems.ForEachY(shopItem =>
            {
                shopItem.Data = shopSettings.shopItems.First(i => i.productID == shopItem.productID);
            });
        }

        private void OnEnable()
        {
            #if UNITY_INAPP
            UnityInAppsIntegration.OnPurchaseSucceed += OnPurchased;
            UnityInAppsIntegration.PurchaseFailed += OnPurchaseFailed;
            #endif
        }

        private void OnDisable()
        {
#if UNITY_INAPP

            UnityInAppsIntegration.OnPurchaseSucceed -= OnPurchased;
            UnityInAppsIntegration.PurchaseFailed -= OnPurchaseFailed;
            UnityInAppsIntegration.THIS.onInitialized.RemoveListener(UpdateData);
#endif

        }

#if UNITY_INAPP
        void OnPurchased(PurchaseEventArgs args)
        {
            var shopItem = shopItems.First(i => i.productID == args.purchasedProduct.definition.id);
            SpawnItems(shopItem);
        }

        void SpawnItems(ShopItem shopItem)
        {
            if (shopItem.Data.bundle == null)
            {
                Debug.LogError("ShopItem bundle is null for " + shopItem.productID);
                return;
            }
            SoundBase.Instance.PlayOneShot(SoundBase.Instance.cash);
            if (shopItem.Data.bundle.coins.value > 0)
            {
                GameManager.Instance.coins.IncrementValue(shopItem.Data.bundle.coins.value);
                SpawnBonusItem(shopItem.Data.bundle.coins.icon, shopItem.Data.bundle.coins.value);
            }
            
            if (shopItem.Data.bundle.rocket.value > 0)
            {
                SpawnBonusItem(shopItem.Data.bundle.rocket.icon, shopItem.Data.bundle.rocket.value);
                PlayerPrefs.SetInt(BoostType.Rocket.ToString(),
                    PlayerPrefs.GetInt(BoostType.Rocket.ToString()) + shopItem.Data.bundle.rocket.value);
            }
            
            if (shopItem.Data.bundle.bomb.value > 0)
            {
                SpawnBonusItem(shopItem.Data.bundle.bomb.icon, shopItem.Data.bundle.bomb.value);
                PlayerPrefs.SetInt(BoostType.Bomb.ToString(),
                    PlayerPrefs.GetInt(BoostType.Bomb.ToString()) + shopItem.Data.bundle.bomb.value);
            }
            
            if (shopItem.Data.bundle.disco.value > 0)
            {
                SpawnBonusItem(shopItem.Data.bundle.disco.icon, shopItem.Data.bundle.disco.value);
                PlayerPrefs.SetInt(BoostType.Disco.ToString(),
                    PlayerPrefs.GetInt(BoostType.Disco.ToString()) + shopItem.Data.bundle.disco.value);
            }
            
            if (shopItem.Data.bundle.hammer.value > 0)
            {
                SpawnBonusItem(shopItem.Data.bundle.hammer.icon, shopItem.Data.bundle.hammer.value);
                PlayerPrefs.SetInt(BoostType.Hammer.ToString(),
                    PlayerPrefs.GetInt(BoostType.Hammer.ToString()) + shopItem.Data.bundle.hammer.value);
            }
            
            if (shopItem.Data.bundle.boxingGlove.value > 0)
            {
                SpawnBonusItem(shopItem.Data.bundle.boxingGlove.icon, shopItem.Data.bundle.boxingGlove.value);
                PlayerPrefs.SetInt(BoostType.BoxingGlove.ToString(),
                    PlayerPrefs.GetInt(BoostType.BoxingGlove.ToString()) + shopItem.Data.bundle.boxingGlove.value);
            }
            
            if (shopItem.Data.bundle.anvil.value > 0)
            {
                SpawnBonusItem(shopItem.Data.bundle.anvil.icon, shopItem.Data.bundle.anvil.value);
                PlayerPrefs.SetInt(BoostType.Anvil.ToString(),
                    PlayerPrefs.GetInt(BoostType.Anvil.ToString()) + shopItem.Data.bundle.anvil.value);
            }
            
            if (shopItem.Data.bundle.random.value > 0)
            {
                SpawnBonusItem(shopItem.Data.bundle.random.icon, shopItem.Data.bundle.random.value);
                PlayerPrefs.SetInt(BoostType.Shuffle.ToString(),
                    PlayerPrefs.GetInt(BoostType.Shuffle.ToString()) + shopItem.Data.bundle.random.value);
            }
        }

        void SpawnBonusItem(Sprite icon, int count)
        {
            var randomPosition = Random.insideUnitCircle *  0.5f;
            var itemBonus = UIObjectPooler.Instance.SpawnFromPool("UIBonusItem", randomPosition, Quaternion.identity);
            var uiBonusItem = itemBonus.GetComponent<UiBonusItem>();
            uiBonusItem.SetItem(icon, count);
            uiBonusItem.PlayAnimation();
        }
        
        void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
        {
            var popup = (PurchaseNotification)PopupManager.Instance.purchaseNotification.Show();
            popup.SetNotification("Failed!", GetErrorMessage(failureReason));
        }
        
        private string GetErrorMessage(PurchaseFailureReason reason)
        {
            switch (reason)
            {
                case PurchaseFailureReason.PurchasingUnavailable:
                    return "Purchasing is currently unavailable on this device.";
                case PurchaseFailureReason.ExistingPurchasePending:
                    return "Another purchase is still being processed. Please wait.";
                case PurchaseFailureReason.ProductUnavailable:
                    return "The product is currently not available.";
                case PurchaseFailureReason.SignatureInvalid:
                    return "Transaction is invalid. Please try again.";
                case PurchaseFailureReason.UserCancelled:
                    return "You cancelled the purchase.";
                case PurchaseFailureReason.PaymentDeclined:
                    return "Payment was declined. Please check your payment method.";
                case PurchaseFailureReason.DuplicateTransaction:
                    return "Duplicate transaction detected.";
                case PurchaseFailureReason.Unknown:
                default:
                    return "An unknown error occurred. Please try again later.";
            }
        }
#endif
}
