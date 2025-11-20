using DG.Tweening;
using POPBlocks.Scripts.Items;
using UnityEngine;
using UnityEngine.Events;

namespace POPBlocks.Scripts.Effects
{
    public class CircleWave : MonoBehaviour
    {
        private float scaleFactor = 1.6f;
        private float scaleDuration = .6f;
        private float moveDistance = .5f;
        private float moveDuration = 0.2f;
        public UnityAction OnComplete;

        private CircleCollider2D circleCollider;
        private Rigidbody2D rb;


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
                    OnComplete?.Invoke();
                });
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            var item = other.GetComponent<Item>();
            if (item)
            {
                MoveItemRadiallyFromCenterAndBack(other.transform);
            }
        }

        private void MoveItemRadiallyFromCenterAndBack(Transform itemTransform)
        {
            Vector3 originalPosition = itemTransform.localPosition;
            Vector3 direction = (itemTransform.position - transform.position).normalized;
            Vector3 targetPosition = originalPosition + direction * moveDistance;
            itemTransform.DOLocalMove(targetPosition, moveDuration).SetLink(itemTransform.gameObject)
                .OnComplete(() =>
                {
                    itemTransform.DOLocalMove(originalPosition, moveDuration).SetLink(itemTransform.gameObject);
                });
        }
    }
}