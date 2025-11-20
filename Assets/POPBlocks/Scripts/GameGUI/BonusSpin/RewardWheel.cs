

using System;
using POPBlocks.Scripts.Boosts;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace POPBlocks.Scripts.GameGUI.BonusSpin
{
    /// <summary>
    /// Reward on the wheel
    /// </summary>
    public class RewardWheel : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI countText;
        public BoostType type;
        public int count;
        public string description;
        public int descriptionLocalizationRefrence;
        public Image iconSprite;
        public string GetDescription()
        {
            return description;
        }

        private void Start()
        {
            countText.text = "x" + count;
        }
    }
}
