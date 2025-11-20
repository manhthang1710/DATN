using System;
using POPBlocks.Scripts.GameGUI.Popups;
using POPBlocks.Scripts.Popups;
using POPBlocks.Scripts.Utils;
using TMPro;
using UnityEngine;

namespace POPBlocks.Scripts.GameGUI
{
    /// <summary>
    /// Daily reward popup
    /// </summary>
    public class DailyReward : Popup
    {
        public DayReward[] days;
        public GameObject claimButton;
        public GameObject notiText;
        public DailyRewardData dailyRewardData;
        private int currentDay;
        void OnEnable()
        {
            if (ServerTime.THIS.dateReceived)
                CheckDaily();
            else 
                ServerTime.OnDateReceived += CheckDaily;
        }

        private void CheckDay()
        {
            if (!ServerTime.THIS.dateReceived)
            {
                ServerTime.OnDateReceived += CheckDay;
            }
            
            var DateReward = PlayerPrefs.GetString("DateReward", default(DateTime).ToString());
            var dateTimeReward = DateTime.Parse(DateReward);
            DateTime testDate = ServerTime.THIS.serverTime;
            
            if (DateReward == "" || DateReward == default(DateTime).ToString())
                claimButton.SetActive(true);
            else
            {
                var timePassedDaily = testDate.Subtract(dateTimeReward).TotalDays;
                if (timePassedDaily >= 1)
                {
                    claimButton.SetActive(true);
                    notiText.SetActive(false);   
                }
                else
                {
                    claimButton.SetActive(false);
                    notiText.SetActive(true);
                }
            }
        }

        private void CheckDaily()
        {
            CheckDay();
            var previousDay = PlayerPrefs.GetInt("LatestDay", -1);
            var DateReward = PlayerPrefs.GetString("DateReward", ServerTime.THIS.serverTime.ToString());
            var timePassedDaily = (int) DateTime.Parse(DateReward).DayOfWeek;
            
            /*if (timePassedDaily > ((int) ServerTime.THIS.serverTime.DayOfWeek + 1) % 7 || previousDay == 6)
            {
                previousDay = -1;
            }*/
            
            if (previousDay == 6)
            {
                previousDay = -1;
            }

            for (var day = 0; day < days.Length; day++)
            {
                if (day <= previousDay)
                    days[day].SetPassedDay();
                if (day == previousDay + 1)
                {
                    days[day].SetToday();
                    currentDay = day;
                }

                if (day > previousDay + 1)
                    days[day].SetUnGot();
            }
        }

        public void Claim()
        {
            
        }

        private void OnDisable()
        {        
            ServerTime.OnDateReceived -= CheckDaily;
        }
    }
}
