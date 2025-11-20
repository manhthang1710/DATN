using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChestRewardItem : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI rewardText;
    [SerializeField] private TextMeshProUGUI rewardCountText;
    [SerializeField] private Image rewardIcon;
    [SerializeField] private GameObject effect;
    [SerializeField] private GameObject frontFace;
    [SerializeField] private GameObject backFace;
    [SerializeField] private AudioClip flySound;
    [SerializeField] private AudioClip openSound;
    [SerializeField] private AudioClip flipSound;
    [SerializeField] private AudioSource audioSource;
    
    public void SetReward(string reward, int count, Sprite icon)
    {
        rewardText.text = reward;
        rewardCountText.text = "+" + count;
        rewardIcon.sprite = icon;
    }

    public void PlayOpenAnimation(Transform target)
    {
        frontFace.SetActive(false);
        var currentPos = transform.localPosition;
        transform.localScale = Vector3.zero;
        transform.DOScale(new Vector3(-1.2f, 1.2f, 1f), 0.3f).SetEase(Ease.InOutSine).SetLink(gameObject);
        audioSource.clip = flySound;
        audioSource.Play();
        transform.DOLocalMoveY(currentPos.y + 700f, 0.3f).SetEase(Ease.Linear).SetLink(gameObject).OnComplete(() =>
        {
            transform.DOScale(new Vector3(0.6f, 1.2f, 1), 0.3f).SetEase(Ease.Linear).SetLink(gameObject).OnComplete(() =>
            {
                frontFace.SetActive(true);
                audioSource.clip = flipSound;
                audioSource.Play();
                backFace.SetActive(false);
                transform.DOScale(new Vector3(1.2f, 1.2f, 1), 0.15f).SetEase(Ease.Linear).SetLink(gameObject).OnComplete(() =>
                {
                    transform.DOScale(Vector3.one, 0.2f).SetEase(Ease.InOutSine).SetLink(gameObject);
                    transform.DOLocalMove(target.localPosition, 0.2f).SetEase(Ease.InExpo).SetLink(gameObject).OnComplete(() =>
                    {
                        audioSource.clip = openSound;
                        audioSource.Play();
                        effect.SetActive(true);
                        // Destroy(gameObject);
                    });
                });
            });
        });
    }
}
