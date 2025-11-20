


using System;
using UnityEngine;
#if ADMOB
using GoogleMobileAds.Api;
#endif

namespace POPBlocks.Scripts.Integrations.Ads
{
    public class AdmobAdsHandler: IAdsHandler
    {
        private readonly AdmobController admobController;

#if ADMOB
        private InterstitialAd interstitial;
        private RewardedAd rewardedAd;
        private AdRequest request;
#endif
        public AdmobAdsHandler(string _id, AdmobController controller)
        {
            admobController = controller;
            
        }

        public void ShowAdsInterstitial()
        {
            if (admobController == null)
                return;
            #if ADMOB
            admobController.ShowInterstitialAd();
            #endif
        }

        
        public bool IsAvailable()
        {
            #if ADMOB
            if(admobController == null || admobController.interstitialAd == null)
                return false;
            return admobController.interstitialAd.CanShowAd();
            #endif
            return false;
        }

        public void ShowRewardedAds()
        {
            if (admobController == null)
                return;
            #if ADMOB
            admobController.ShowRewardedAd();
            #endif
        }

        public void LoadInterstitial()
        {
            #if ADMOB
            admobController.RequestAndLoadInterstitialAd();
            #endif
        }

        public void LoadRewardedAds()
        {
            #if ADMOB
            admobController.RequestAndLoadRewardedAd();
            #endif
        }
        
        public void SetListener(IAdsListener listener)
        {
            #if ADMOB
            admobController.RequestAndLoadInterstitialAd();
            admobController.RequestAndLoadRewardedAd();
            admobController.OnUserEarnedRewardEvent += listener.OnAdsRewarded;
            admobController.OnAdFailedToLoadEvent += listener.OnAdsRewardedFail;
            admobController.OnAdClosedEvent += listener.OnAdsRewardedFail;
            admobController.OnAdFailedToShowEvent += listener.OnAdsRewardedFail;
            admobController.OnInterstitialShownEvent += listener.OnAdsInterstitialShown;
            #endif
        }
    }
}