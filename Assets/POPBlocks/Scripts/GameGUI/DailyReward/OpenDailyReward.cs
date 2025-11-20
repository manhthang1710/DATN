using System.Collections.Generic;
using DG.Tweening;
using POPBlocks.Scripts;
using POPBlocks.Scripts.GameGUI.Popups;
using UnityEngine;

public class OpenDailyReward : Popup
{
    [SerializeField] private List<DailyRewardItem> rewardItems;
    [SerializeField] private List<Transform> targets;
    [SerializeField] private GameObject claimButton;
    [SerializeField] private GameObject claimNoti;
    [SerializeField] private GameObject nextClaimNoti;
    [SerializeField] private GameObject backgroundOverlay;

    public DailyRewardData DailyRewardData;

    private System.Random rng = new System.Random();
    private bool isSelected;

    private void Start()
    {
        isSelected = false;
        claimNoti.SetActive(true);
        nextClaimNoti.SetActive(false);
        claimButton.SetActive(false);
        Shuffle();

        DOVirtual.DelayedCall(0.2f, () =>
        {
            for (int i = 0; i < rewardItems.Count; i++)
            {
                var item = rewardItems[i];
                float duration = 0.1f * i;
                item.transform.DOMove(targets[i].position, 0.3f).SetEase(Ease.OutBack).SetDelay(duration).SetLink(item.gameObject);
            }
        }).SetLink(gameObject);
    }

    private void Shuffle()
    {
        Shuffle(rewardItems);
        Shuffle(DailyRewardData.DailyRewards);
        for (int i = 0; i < rewardItems.Count; i++)
        {
            rewardItems[i].RewardData = DailyRewardData.DailyRewards[i];
            rewardItems[i].Selected += OnRewardSelected;
        }
    }

    private void OnRewardSelected(DailyRewardItem rewardItem)
    {
        if (isSelected) return;
        isSelected = true;
        PlayerData.Instance.DateReward = ServerTime.THIS.serverTime.ToString();
        var canvas = rewardItem.gameObject.AddComponent<Canvas>();
        backgroundOverlay.SetActive(true);
        canvas.overrideSorting = true;
        canvas.sortingLayerName = "Popups";
        claimNoti.SetActive(false);
        claimButton.SetActive(true);
        nextClaimNoti.SetActive(true);
        DOVirtual.DelayedCall(1f, () =>
        {
            var remainingItems = rewardItems.FindAll(item => item != rewardItem);
            remainingItems.ForEach((item => item.PlayFlipAnimation(false)));
        }).SetLink(gameObject);
    }

    public void Shuffle<T>(IList<T> list)  
    { 
        int n = list.Count;  
        while (n > 1) {  
            n--;  
            int k = rng.Next(n + 1);  
            T value = list[k];  
            list[k] = list[n];  
            list[n] = value;  
        }
    }
}
