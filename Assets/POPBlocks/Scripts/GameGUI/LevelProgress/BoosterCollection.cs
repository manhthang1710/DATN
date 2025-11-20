using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using POPBlocks.Scripts.Boosts;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class BoosterCollection : MonoBehaviour
{
    [SerializeField] private Image boosterImage;
    [SerializeField] private TextMeshProUGUI countText;
    [SerializeField] private List<BoosterData> boosterData;

    public void StartSpawn(Transform target, Action complete)
    {
        transform.DOScale(Vector3.one, 0.5f).SetLink(gameObject);
        boosterImage.DOFade(1, 0.5f).SetLink(gameObject);
        transform.DOLocalMoveY(100, 0.5f).SetLink(gameObject);
        var randomX = Random.Range(-100, 100);
        transform.DOLocalMoveX(randomX, 0.5f).SetLink(gameObject).OnComplete(() =>
        {
            transform.DOMove(target.transform.position, 0.5f).SetLink(gameObject).SetEase(Ease.InQuint).OnComplete(() =>
            {
                complete?.Invoke();
            });
        });
    }
    
    public void SetData(int count, BoostType type)
    {
        if(countText == null) return;
        boosterImage.sprite = boosterData.Find(x => x.Type == type).Icon;
        countText.text = "x" + count;
    }
}

[Serializable]
public class BoosterData
{
    public BoostType Type;
    public Sprite Icon;
}
