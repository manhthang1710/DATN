

using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace POPBlocks.Scripts.GameGUI
{
    /// <summary>
    /// Class for any day reward
    /// </summary>
    public class DayReward : MonoBehaviour
    {
        [SerializeField] private GameObject today;
        [SerializeField] private GameObject baseGot;
        [SerializeField] private GameObject baseUnGot;
        [SerializeField] private TextMeshProUGUI dayText;

        // public DailyRewardT DailyReward;

        public int day;

        private void Start()
        {
            dayText.text = "Day " + day;
        }

        public void SetPassedDay()
        {
            baseGot.SetActive(true);
            baseUnGot.SetActive(false);
            today.SetActive(false);
        }
        
        public void SetToday()
        {
            today.SetActive(true);
            baseGot.SetActive(false);
            baseUnGot.SetActive(false);
        }
        
        public void SetUnGot()
        {
            baseGot.SetActive(false);
            baseUnGot.SetActive(true);
            today.SetActive(false);
        }
    }
}