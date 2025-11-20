using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HammerBooster : MonoBehaviour
{
    [SerializeField] private Animator animator;

    public Action OnHit;
    public Action OnComplete;
    
    public void Hit()
    {
        OnHit?.Invoke();
    }
    public void Use()
    {
        animator.SetTrigger("Hit");
    }
    
    public void Prepare()
    {
        animator.SetTrigger("Idle");
    }
    
    public void Complete()
    {
        OnComplete?.Invoke();
    }
}
