using System.Collections.Generic;
using DG.Tweening;
using POPBlocks.Scripts.Items;
using UnityEngine;
using UnityEngine.Events;

public class DoubleDiscoExplosion : MonoBehaviour
{
    private float scaleFactor = 2f;
    private float scaleDuration = .6f;
    private float moveDistance = .5f;
    private float moveDuration = 0.2f;
    public UnityAction OnComplete;

    private CircleCollider2D circleCollider;
    private Rigidbody2D rb;
    public List<int> items;
    
    private void Awake()
    {
        circleCollider = gameObject.GetComponent<CircleCollider2D>();
        circleCollider.isTrigger = true;
        rb = gameObject.GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;
    }

    public void Start()
    {
        transform.localScale = Vector3.one;
        transform.DOScale(Vector3.one * scaleFactor, scaleDuration).SetLink(gameObject)
            .OnUpdate(() =>
            {
                circleCollider.radius += Time.deltaTime * 10;
            }).OnComplete(() =>
            {
                Destroy(gameObject);
            });
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        var item = other.GetComponent<Item>();
        if (item)
        {
            Explosion(item);
        }
    }

    private void Explosion(Item item)
    {
        if (IsItemCollided(item)) return;
        if(item.overlapItem != null) item.overlapItem.DestroyItemStart(false, 0);
        else item.DestroyItemStart(false, 0, noEffect: false, effectName: "", destroyAround: false);
        
        items.Add(item.GetHashCode());
    }
    
    private bool IsItemCollided(Item item)
    {
        return items.Contains(item.GetHashCode());
    }
}
