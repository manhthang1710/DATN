

#if UNITY_INAPP
using POPBlocks.Scripts.Integrations;
#endif
using System;
using POPBlocks.Scripts.Popups;
using TMPro;
using UnityEngine;

namespace POPBlocks.Scripts.GameGUI.Popups
{
    public class ShopItem : MonoBehaviour
    {
        public string productID;
        public TextMeshProUGUI productName;
        public TextMeshProUGUI prices;
        public TextMeshProUGUI coin;
        public TextMeshProUGUI rocket;
        public TextMeshProUGUI bomb;
        public TextMeshProUGUI disco;
        public TextMeshProUGUI hammer;
        public TextMeshProUGUI boxingGlove;
        public TextMeshProUGUI anvil;
        public TextMeshProUGUI random;
        public TextMeshProUGUI offerText;

        private string prefix = "x";
        
        private ShopItemData data;

        public ShopItemData Data
        {
            set
            {
                data = value;
                if(productName != null)
                    productName.text = value.bundle.displayName;
                
                if(coin != null)
                    coin.text = value.bundle.coins.value.ToString();
                
                if(rocket != null)
                    rocket.text = prefix + value.bundle.rocket.value;
                
                if(bomb != null)
                    bomb.text = prefix + value.bundle.bomb.value;
                
                if(disco != null)
                    disco.text = prefix + value.bundle.disco.value;
                
                if(hammer != null)
                    hammer.text = prefix + value.bundle.hammer.value;
                
                if(boxingGlove != null)
                    boxingGlove.text = prefix + value.bundle.boxingGlove.value;
                
                if(anvil != null)
                    anvil.text = prefix + value.bundle.anvil.value;
                
                if(random != null)
                    random.text = prefix + value.bundle.random.value;

                if (offerText != null)
                {
                    if(string.IsNullOrEmpty(value.bundle.offerText))
                        offerText.transform.parent.gameObject.SetActive(false);
                    else
                    {
                        offerText.text = value.bundle.offerText;
                        offerText.transform.parent.gameObject.SetActive(true);
                    }
                }
                
#if UNITY_INAPP

                if (UnityInAppsIntegration.THIS.m_StoreController.products.WithID(productID).metadata.localizedPrice >
                    new decimal(0.01))
                {
                    prices.text = UnityInAppsIntegration.THIS.m_StoreController.products.WithID(productID).metadata.localizedPrice + " " +
                                  UnityInAppsIntegration.THIS.m_StoreController.products.WithID(productID).metadata.isoCurrencyCode;
                }
                else
                {
                    prices.text = "$" + value.bundle.price;
                }
#endif
            }
            
            
            
            get => data;
        }

        public void Buy()
        {
#if UNITY_INAPP
            UnityInAppsIntegration.THIS.BuyProductID(productID);
#endif
        }
    }
}