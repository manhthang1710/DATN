using System.Collections;
using System.Collections.Generic;
using POPBlocks.Scripts.Items.BonusItems;
using UnityEngine;
using UnityEngine.Events;

public class BoxingGloveBooster : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private ParticleSystem trailEffect;
    public RocketTrigger rocketTrigger;
    
    public UnityEvent OnPushOutEnd;

    public void PushIn()
    {
        animator.enabled = true;
        trailEffect.gameObject.SetActive(true);
        trailEffect.Play();
        animator.Play("BoxingGloveInAnimation");
    }
    
    public void PushOut()
    {
        animator.enabled = true;
        trailEffect.gameObject.SetActive(false);
        animator.Play("BoxingGloveOutAnimation");
    }

    public void Stop()
    {
        animator.enabled = false;
    }
    
    public void OnPushInAnimationEnd()
    {
        OnPushOutEnd?.Invoke();
    }
}
