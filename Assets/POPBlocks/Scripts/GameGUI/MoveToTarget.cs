using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using POPBlocks.Scripts;
using UnityEngine;
using UnityEngine.Events;

public class MoveToTarget : MonoBehaviour
{
    public Transform target;
    public UnityEvent OnComplete;

    public void Move()
    {
        transform.DOMove(target.position, 0.5f).SetLink(gameObject).OnComplete(() =>
        {
            OnComplete?.Invoke();
            SoundBase.Instance.PlayOneShot(SoundBase.Instance.starCollect);
        });
    }
}
