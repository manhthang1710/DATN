

namespace POPBlocks.Scripts.Integrations.Ads
{
    public interface IAdsListener
    {
        void OnAdsInitialized();
        void OnAdsRewarded();
        void OnAdsRewardedFail();
        void OnAdsInterstitialShown();
    }
}