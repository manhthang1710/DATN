using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using Action = System.Action;

public class CoinCollection : MonoBehaviour
{
    [SerializeField] private Image coinImage;

    public void StartSpawn(Transform target, Action complete)
    {
        transform.DOScale(Vector3.one, 0.5f).SetLink(gameObject);
        coinImage.DOFade(1, 0.5f).SetLink(gameObject);
        transform.DOLocalMoveY(-100, 0.5f).SetLink(gameObject);
        var randomX = Random.Range(-100, 100);
        transform.DOLocalMoveX(randomX, 0.5f).SetLink(gameObject).OnComplete(() =>
        {
            transform.DOMove(target.transform.position, 1f).SetLink(gameObject).SetEase(Ease.InQuint).OnComplete(() =>
            {
                complete?.Invoke();
            });
        });
    }
}
