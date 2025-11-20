using POPBlocks.Scripts.Boosts;
using POPBlocks.Scripts.GameGUI.Popups;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BoosterShower : MonoBehaviour
{
    public Animator animator;
    public Image iconTransform;
    public TextMeshProUGUI boostDescription;
    public TextMeshProUGUI title;

    public void UpdateDetail(BoostParameters param, Transform icon, Vector3 scale)
    {
        iconTransform.sprite = icon.GetComponent<Image>().sprite;
        boostDescription.text = param.description;
        title.text = param.boostType.ToString();
    }

    public void Show()
    {
        animator.ResetTrigger("hide");
        animator.SetTrigger("show");
    }

    public void Hide()
    {
        animator.ResetTrigger("show");
        animator.SetTrigger("hide");
    }
}
