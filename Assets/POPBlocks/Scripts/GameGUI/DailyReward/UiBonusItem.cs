using DG.Tweening;
using TMPro;
using UnityEngine;

public class UiBonusItem : MonoBehaviour
{
    [SerializeField] private SpriteRenderer icon;
    [SerializeField] private TextMeshPro countText;
    [SerializeField] private ParticleSystem particle;

    public void SetItem(Sprite iconSprite, int count)
    {
        icon.sprite = iconSprite;
        countText.text = "x" + count;
    }

    public void PlayAnimation()
    {
        particle.Play();
        var position = transform.position + new Vector3(0, 0.5f, 0);
        transform.DOMove(position, 0.5f).SetDelay(0.6f).SetLink(gameObject);
    }

    public void OnComplete()
    {
        UIObjectPooler.Instance.ReturnToPool("UIBonusItem", gameObject);
    }
}
