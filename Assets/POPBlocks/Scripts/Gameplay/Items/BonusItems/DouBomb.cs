using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class DouBomb : MonoBehaviour
{
    [SerializeField] private ParticleSystem explosion;
    
    public UnityEvent Exploded;

    public void Explode()
    {
        explosion.Play();
        StartCoroutine(DestroyAfter(explosion.main.duration));
    }
    
    private IEnumerator DestroyAfter(float time)
    {
        yield return new WaitForSeconds(time);
        Exploded?.Invoke();
    }
}
