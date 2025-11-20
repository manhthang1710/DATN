using System;
using UnityEngine;
using System.Collections;

public class CollectItemAnimation : MonoBehaviour
{
    public float moveSpeed = 150.0f;
    public float arcHeight = 2.0f;
    public AnimationCurve easeCurve;
    public SpriteRenderer spriteRenderer;

    private Vector3 startPos;
    private Vector3 controlPoint;
    private float duration;

    public void StartCollectAnimation(Vector3 target, Action callback = null)
    {
        startPos = transform.position;
        Vector3 endPos = target;
        duration = Vector3.Distance(startPos, endPos) / moveSpeed;
        controlPoint = (startPos + endPos) * 0.5f + Vector3.up * arcHeight;
        StartCoroutine(AnimateCollect(startPos, controlPoint, endPos, callback));
    }

    private void OnDisable()
    {
        StopAllCoroutines();
    }

    IEnumerator AnimateCollect(Vector3 p0, Vector3 p1, Vector3 p2, Action callback)
    {
        float t = 0;
        Vector3 originalScale = transform.localScale;

        while (t < 1f)
        {
            t += Time.deltaTime / duration;
            float easedT = easeCurve?.Evaluate(t) ?? EaseInOutQuad(t);
            Vector3 pos = Mathf.Pow(1 - easedT, 2) * p0 +
                          2 * (1 - easedT) * easedT * p1 +
                          Mathf.Pow(easedT, 2) * p2;

            transform.position = pos;

            float scaleFactor = 1 - 0.1f * (1 - Mathf.Abs(0.5f - t) * 2);
            transform.localScale = originalScale * scaleFactor;
            yield return null;
        }

        transform.position = p2;
        callback?.Invoke();
    }

    float EaseInOutQuad(float t)
    {
        return t < 0.5f ? 2f * t * t : -1f + (4f - 2f * t) * t;
    }
}