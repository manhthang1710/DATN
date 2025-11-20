using System;
using DG.Tweening;
using POPBlocks.Scripts;
using POPBlocks.Scripts.Boosts;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class DailyRewardItem : MonoBehaviour
{
    [SerializeField]
    private Animator animator;

    [SerializeField] private GameObject front;
    [SerializeField] private GameObject back;
    [SerializeField] private Image rewardIcon;
    [SerializeField] private TextMeshProUGUI rewardCount;
    [SerializeField] private GameObject glow;
    [SerializeField] private GameObject effect;
    private Reward reward;

    public Reward RewardData
    {
        set
        {
            reward = value;
            rewardIcon.sprite = reward.Icon;
            rewardCount.text = "+" +reward.Count;
        }

        get => reward;
    }
    public Action<DailyRewardItem> Selected;

    private void Start()
    {
        if (Random.value < 0.33f)
        {
            // animator.SetTrigger("Reward1");
        }
        else if (Random.value < 0.66f)
        {
            animator.SetTrigger("PlayRareIdleAnimation1");
        }
        else
        {
            animator.SetTrigger("PlayRareIdleAnimation2");
        }
    }

    public void Select()
    {
        Selected?.Invoke(this);
        if (reward.BoostType == BoostType.None)
        {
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
            PlayerData.Instance.AddBooster(reward.BoostType, reward.Count);
            PlayerPrefs.Save();
        }
        PlayFlipAnimation();
    }

    public void PlayFlipAnimation(bool isShowEffect = true)
    {
        front.SetActive(false);
        back.SetActive(true);
        transform.DOScale(new Vector3(0.5f, 1f, 1), 0.3f).SetEase(Ease.Linear).SetLink(gameObject).OnComplete(() =>
        {
            front.SetActive(true);
            back.SetActive(false);
            transform.DOScale(new Vector3(1.2f, 1.2f, 1), 0.15f).SetEase(Ease.Linear).SetLink(gameObject).OnComplete(() =>
            {
                transform.DOScale(new Vector3(1f, 1f, 1), 0.2f).SetEase(Ease.InOutSine).SetLink(gameObject);
                if (isShowEffect)
                {
                    glow.SetActive(true);
                    effect.SetActive(true);
                }
            });
        });
    }
}
