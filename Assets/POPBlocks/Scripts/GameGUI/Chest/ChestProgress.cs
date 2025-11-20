using System;
using DG.Tweening;
using Spine.Unity;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class ChestProgress : MonoBehaviour
{
    [SerializeField] private SkeletonGraphic chestSpine;
    [SerializeField] private Slider progressSlider;
    [SerializeField] private TextMeshProUGUI progressText;
    [SerializeField] private GameObject fullEffect;
    public ChestData ChestData;
    public bool IsFull;
    
    private int currentProgress;
    private Tween fullAnim;
    
    public UnityEvent IncreaseProgressEvent;
    public UnityEvent OnFulled;
    public UnityEvent Tapped;

    public void PlayAnimation()
    {
        IncreaseProgressEvent?.Invoke();
        currentProgress = PlayerPrefs.GetInt(ChestData.ChestKey, 0);
        currentProgress--;

        if (currentProgress >= ChestData.Target)
        {
            currentProgress = ChestData.Target;
            IsFull = true;
            OnFull();
            OnFulled?.Invoke();
        }
        UpdateDisplay();
    }

    public void OnTap()
    {
        Tapped?.Invoke();
    }
    
    public void OnCollect()
    {
        IsFull = false;
        currentProgress = 0;
        fullAnim?.Kill();
        PlayerPrefs.SetInt(ChestData.ChestKey, 0);
    }

    public void CheckData()
    {
        currentProgress = PlayerPrefs.GetInt(ChestData.ChestKey, 0);
        if (currentProgress >= ChestData.Target)
        {
            currentProgress = ChestData.Target;
            IsFull = true;
            OnFull();
            OnFulled?.Invoke();
        }
        UpdateDisplay();
    }

    public void IncreaseProgress()
    {
        currentProgress++;
        fullEffect.SetActive(false);
        fullAnim?.Kill();
        if (currentProgress >= ChestData.Target)
        {
            currentProgress = ChestData.Target;
            IsFull = true;
            OnFull();
            OnFulled?.Invoke();
        }
        PlayAnim();
        UpdateDisplay();
        SaveData();
    }

    private void PlayAnim()
    {
        transform.DOScale(Vector3.one * 1.05f, 0.2f).SetLoops(2, LoopType.Yoyo).SetLink(gameObject);
    }

    private void OnFull()
    {   
        fullEffect.SetActive(true);
        chestSpine.AnimationState.SetAnimation(0, "daiji", true);
        fullAnim = transform.DOScale(Vector3.one * 1.05f, 0.5f).SetLoops(-1, LoopType.Yoyo).SetLink(gameObject);
    }

    private void SaveData()
    {
        PlayerPrefs.SetInt(ChestData.ChestKey, currentProgress);    
        PlayerPrefs.SetInt("NeedCheck", 0);
        PlayerPrefs.Save();
    }
    
    public void UpdateDisplay()
    {
        if(IsFull) return;
        fullAnim?.Kill();
        fullEffect.SetActive(false);
        chestSpine.AnimationState.SetAnimation(0, "daiji1", true);
        progressSlider.maxValue = ChestData.Target;
        progressSlider.value = currentProgress;
        progressText.text = $"{ChestData.Prefix}{currentProgress}/{ChestData.Target}";
    }
}
