using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using POPBlocks.Scripts;
using UnityEngine;

public class LevelStar : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private MoveToTarget moveToTarget;
    [SerializeField] private Transform startTransform;
    [SerializeField] private GameObject starEffect;

    public void Show()
    {
        animator.SetBool("Show", true);
    }
    
    public void Hide()
    {
        animator.SetBool("Show", false);
    }

    public void PlayAnim()
    {
        starEffect.SetActive(false);
        transform.position = startTransform.position;
        DOVirtual.DelayedCall(1f, () =>
        {
            starEffect.SetActive(true);
            Show();
            SoundBase.Instance.PlayOneShot(SoundBase.Instance.starSpawn);
            if (animator)
            {
                DOVirtual.DelayedCall(1f, () =>
                {
                    moveToTarget.Move();
                    Hide();
                }).SetLink(gameObject);
            }
        }).SetLink(gameObject);
    }
}
