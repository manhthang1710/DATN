using POPBlocks.Scripts.GameGUI.Popups;
using TMPro;
using UnityEngine;

namespace POPBlocks.Scripts.Boosts
{
    public class BoostShop : Popup
    {
        public Transform iconTransform;
        public TextMeshProUGUI cost;
        public TextMeshProUGUI boostDescription;
        public TextMeshProUGUI title;
        private BoostParameters parameters;

        public void SetBoost(BoostParameters param, Transform icon, Vector3 scale)
        {
            parameters = param;
            var g = Instantiate(icon.gameObject, iconTransform);
            g.transform.localScale = scale;
            cost.text = parameters.cost.ToString();
            boostDescription.text = parameters.description;
            title.text = parameters.boostType.ToString();
        }
        public void BuyBoost()
        {
            if (GameManager.Instance.Purchasing(parameters.cost))
            {
                SoundBase.Instance.PlayOneShot(SoundBase.Instance.cash);
                PlayerData.Instance.AddBooster(parameters.boostType , parameters.purchasingAmount);
                PlayerPrefs.Save();
                Hide();
            }
        }
    }
}