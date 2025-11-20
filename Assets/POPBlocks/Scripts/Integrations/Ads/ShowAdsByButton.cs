

using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace POPBlocks.Scripts.Integrations.Ads
{
    public class ShowAdsByButton : MonoBehaviour
    {
        public UnityEvent OnRewaredeShown;
        public UnityEvent OnRewardedFailed;
        public bool checkRewardedAvailable;
        private CanvasGroup canvasGroup;

        private void Awake()
        {
            canvasGroup = GetComponent<CanvasGroup>();
        }

        private void OnEnable()
        {
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 1;
                canvasGroup.blocksRaycasts = true;
                if (checkRewardedAvailable && GetComponent<Button>().onClick.GetPersistentMethodName(0) == "ShowRewardedAd" && !AdsManager.THIS.IsRewardedAvailable())
                {
                    canvasGroup.alpha = 0;
                    canvasGroup.blocksRaycasts = false;
                    StartCoroutine(WaitForAds());
                }
            }
        }

        private IEnumerator WaitForAds()
        {
            yield return new WaitUntil(()=>AdsManager.THIS.IsRewardedAvailable());
            canvasGroup.alpha = 1;
            canvasGroup.blocksRaycasts = true;
        }

        private void OnDisable()
        {

        }

        private void OnRewardedShown()
        {
            OnRewaredeShown?.Invoke();
            AdsManager.OnRewardedShownEvent -= OnRewardedShown;
        }

        public void ShowInterstitial(string placement)
        {
            if (PlayerPrefs.GetInt("tutorialShown", 0) == 0) return;
            AdsManager.THIS.ShowInterstitial();
        }

        public void ShowRewardedAd(string placement)
        {
            #if !UNITY_ANDROID && !UNITY_IPHONE
            Debug.LogError("Use a mobile platform to test ads");
            #endif
            AdsManager.OnRewardedShownEvent += OnRewardedShown;
            AdsManager.OnRewardedFailEvent += OnRewardedFail;
            AdsManager.THIS.ShowRewarded();
        }

        private void OnRewardedFail()
        {
            OnRewardedFailed?.Invoke();
            AdsManager.OnRewardedFailEvent -= OnRewardedFail;

        }
    }
}