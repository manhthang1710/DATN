

using System;

namespace POPBlocks.Scripts.Integrations.Ads
{
    public interface IAdsHandler
    {
        void ShowAdsInterstitial();
        bool IsAvailable();
        void ShowRewardedAds();
        void LoadInterstitial();
        void LoadRewardedAds();
        
        void SetListener(IAdsListener listener);
    }
}