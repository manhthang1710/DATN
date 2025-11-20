

using System;
using System.Linq;
using POPBlocks.Scripts.GameGUI.BonusSpin;
using POPBlocks.Scripts.Utils;
using UnityEngine;

namespace POPBlocks.Scripts.GameGUI.Popups
{
    public class RewardPopup : Popup
    {
        public RewardDescription[] rewardIcons;
        public Transform iconPivot;
        public void SetReward(RewardTypes rewardTypes)
        {
            rewardIcons.ForEachY(i => i.gameObject.SetActive(false));
            var rewardDescription = rewardIcons.First(i => i.rewardType == rewardTypes);
            rewardDescription.gameObject.SetActive(true);
        }
        public void SetReward(RewardWheel rewardWheel)
        {
            rewardIcons.ForEachY(i => i.gameObject.SetActive(false));
            var icon = Instantiate(rewardWheel, iconPivot.position, Quaternion.identity, transform);
            icon.transform.localScale *= 3;
            var rewardDescription = rewardWheel.description;
        }
    }

    [Serializable]
    public class RewardDescription
    {
        public RewardTypes rewardType;
        public GameObject gameObject;
        public string description;
    }
}