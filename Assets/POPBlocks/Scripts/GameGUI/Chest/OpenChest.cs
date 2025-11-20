using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using POPBlocks.Scripts;
using POPBlocks.Scripts.Boosts;
using POPBlocks.Scripts.GameGUI.Popups;
using Spine.Unity;
using UnityEngine;
using UnityEngine.Events;

public class OpenChest : Popup
{
    [SerializeField] private SkeletonGraphic starChest;
    [SerializeField] private SkeletonGraphic levelChest;
    [SerializeField] private ParticleSystem dustEffect;
    [SerializeField] private ParticleSystem openEffect;
    [SerializeField] private Transform rewardItemParent;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private List<Transform> targets;
    [SerializeField] private List<ChestRewardItem> rewardItems;
    [SerializeField] private GameObject openButton;
    [SerializeField] private GameObject claimButton;

    private ChestData chestData;
    
    public UnityAction OnButtonOpenClicked;
    
    public ChestData ChestData
    {
        set
        {
            chestData = value;
            if (chestData.ChestType == ChestType.Star)
            {
                starChest.gameObject.SetActive(true);
                levelChest.gameObject.SetActive(false);
            }
            else
            {
                starChest.gameObject.SetActive(false);
                levelChest.gameObject.SetActive(true);
            }
        }
        
        get => chestData;
    }

    public void Open()
    {
        openButton.SetActive(false);
        DOVirtual.DelayedCall(0.3f, () =>
        {
            openEffect.Play();
        }).SetLink(gameObject);
        if (chestData.ChestType == ChestType.Star)
        {
            StartCoroutine(OpenStarChest());
        }
        else
        {
            StartCoroutine(OpenLevelChest());
        }
        
        OnButtonOpenClicked.Invoke();
    }

    private IEnumerator OpenStarChest()
    {
        var rewards = RandomReward(chestData.Rewards, 3);
        for (int i = 0; i < rewards.Count; i++)
        {
            var reward = rewards[i];
            yield return new WaitForSeconds(0.5f);
            starChest.AnimationState.SetAnimation(0, "chuci", false);
            yield return new WaitForSeconds(0.2f);
            var rewardItem = rewardItems[i];
            rewardItem.gameObject.SetActive(true);
            var target = targets[i];
            rewardItem.PlayOpenAnimation(target);
            if(i == rewards.Count - 1)
            {
                claimButton.SetActive(true);
            }

            if (reward.BoostType == BoostType.None)
            {
                rewardItem.SetReward("Coin", reward.Count, reward.Icon);
                GameManager.Instance.coins.IncrementValue(reward.Count);
                var increaseCoin = PlayerPrefs.GetInt("IncreaseCoin", 0);
                increaseCoin += reward.Count;
                PlayerPrefs.SetInt("IncreaseCoin", increaseCoin);
            }
            else
            {
                rewardItem.SetReward(reward.BoostType.ToString(), reward.Count, reward.Icon);
                var increaseBooster = PlayerPrefs.GetInt("IncreaseBooster" + reward.BoostType, 0);
                increaseBooster += reward.Count;
                PlayerPrefs.SetInt("IncreaseBooster" + reward.BoostType, increaseBooster);
                PlayerData.Instance.AddBooster(reward.BoostType , reward.Count);
                PlayerPrefs.Save();
            }
        }
    }
    
    private IEnumerator OpenLevelChest()
    {
        var rewards = RandomReward(chestData.Rewards, 3);
        for (int i = 0; i < rewards.Count; i++)
        {
            var reward = rewards[i];
            yield return new WaitForSeconds(0.5f);
            levelChest.AnimationState.SetAnimation(0, "chuci", false);
            yield return new WaitForSeconds(0.2f);
            var rewardItem = rewardItems[i];
            rewardItem.gameObject.SetActive(true);
            var target = targets[i];
            rewardItem.PlayOpenAnimation(target);
            if(i == rewards.Count - 1)
            {
                claimButton.SetActive(true);
            }

            if (reward.BoostType == BoostType.None)
            {
                rewardItem.SetReward("Coin", reward.Count, reward.Icon);
                GameManager.Instance.coins.IncrementValue(reward.Count);
                var increaseCoin = PlayerPrefs.GetInt("IncreaseCoin", 0);
                increaseCoin += reward.Count;
                PlayerPrefs.SetInt("IncreaseCoin", increaseCoin);
            }
            else
            {
                var increaseBooster = PlayerPrefs.GetInt("IncreaseBooster" + reward.BoostType, 0);
                increaseBooster += reward.Count;
                PlayerPrefs.SetInt("IncreaseBooster" + reward.BoostType, increaseBooster);
                rewardItem.SetReward(reward.BoostType.ToString(), reward.Count, reward.Icon);
                PlayerData.Instance.AddBooster(reward.BoostType , reward.Count);
                PlayerPrefs.Save();
            }
        }
    }
    
    private List<Reward> RandomReward(List<Reward> rewards, int count)
    {
        var result = new List<Reward>();
        for (int i = 0; i < count; i++)
        {
            var randomIndex = UnityEngine.Random.Range(0, rewards.Count);
            result.Add(rewards[randomIndex]);
        }

        return result;
    }

    private void Start()
    {
        starChest.AnimationState.Complete += (trackIndex) =>
        {
            if (starChest.AnimationState.GetCurrent(0).Animation.Name == "chuxian")
            {
                starChest.AnimationState.SetAnimation(0, "daiji", true);
            }
        };
        levelChest.AnimationState.Complete += (trackIndex) =>
        {
            if(levelChest.AnimationState.GetCurrent(0).Animation.Name == "chuxian") {
                levelChest.AnimationState.SetAnimation(0, "daiji", true);
            }
        };
        openButton.SetActive(true);
        claimButton.SetActive(false);
    }

    public void PlayChestAnimation()
    {
        if (chestData.ChestType == ChestType.Star)
        {
            starChest.AnimationState.SetAnimation(0, "chuxian", false);
        }
        else
        {
            levelChest.AnimationState.SetAnimation(0, "chuxian", false);
        }
        DOVirtual.DelayedCall(0.35f, () =>
        {
            dustEffect.Play();
        }).SetLink(gameObject);
    }
}
