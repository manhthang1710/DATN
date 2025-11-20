

using System;
using POPBlocks.Scripts.Scriptables;
using TMPro;
using UnityEngine;

namespace POPBlocks.Scripts.GameGUI
{
    /// <summary>
    /// Life time counter on the map
    /// </summary>
    public class LifeTimer : MonoBehaviour
    {
        static float TimeLeft;
        float TotalTimeForRestLife = 30f * 60;  //8 minutes for restore life
        bool startTimer;
        DateTime templateTime;

        private GameSettings gameSettings;
        public string value;

        // Use this for initialization
        void Start()
        {
            gameSettings = Resources.Load<GameSettings>("Settings/GameSettings");
            TotalTimeForRestLife = gameSettings.TotalTimeForRestLifeHours * 60 * 60 + gameSettings.TotalTimeForRestLifeMin * 60 + gameSettings.TotalTimeForRestLifeSec;
        }

        private bool CheckPassedTime()
        {
            if (GameManager.DateOfExit == "" || GameManager.DateOfExit == default(DateTime).ToString())
                GameManager.DateOfExit = ServerTime.THIS.serverTime.ToString();

            var dateOfExit = DateTime.Parse(GameManager.DateOfExit);
            if (ServerTime.THIS.serverTime.Subtract(dateOfExit).TotalSeconds > TotalTimeForRestLife * (gameSettings.CapOfLife - GameManager.Instance.lives.GetValue()))
            {
                GameManager.Instance.lives.RestoreDefault();
                GameManager.Instance.RestLifeTimer = 0;
                return false;
            }

            TimeCount((float)ServerTime.THIS.serverTime.Subtract(dateOfExit).TotalSeconds);
            return true;
        }

        void TimeCount(float tick)
        {
            if (GameManager.Instance.RestLifeTimer <= 0)
                ResetTimer();

            GameManager.Instance.RestLifeTimer -= tick;
            if (GameManager.Instance.RestLifeTimer <= 1 && GameManager.Instance.lives.GetValue() < gameSettings.CapOfLife)
            {
                GameManager.Instance.lives.IncrementValue(1);
                ResetTimer();
            }
        }

        void ResetTimer()
        {
            GameManager.Instance.RestLifeTimer = TotalTimeForRestLife;
        }

        // Update is called once per frame
        void Update()
        {
            if (!startTimer && ServerTime.THIS.dateReceived && ServerTime.THIS.serverTime.Subtract(ServerTime.THIS.serverTime).Days == 0)
            {
                if (GameManager.Instance.lives.GetValue() < gameSettings.CapOfLife)
                {
                    if (CheckPassedTime())
                        startTimer = true;
                }
            }

            if (startTimer)
                TimeCount(Time.deltaTime);

            {
                if (GameManager.Instance.lives.GetValue() < gameSettings.CapOfLife)
                {
                    if (gameSettings.TotalTimeForRestLifeHours > 0)
                    {
                        var hours = Mathf.FloorToInt(GameManager.Instance.RestLifeTimer / 3600);
                        var minutes = Mathf.FloorToInt((GameManager.Instance.RestLifeTimer - hours * 3600) / 60);
                        var seconds = Mathf.FloorToInt((GameManager.Instance.RestLifeTimer - hours * 3600) - minutes * 60);

                        value = $"{hours:00}:{minutes:00}:{seconds:00}";
                    }
                    else
                    {
                        var minutes = Mathf.FloorToInt(GameManager.Instance.RestLifeTimer / 60F);
                        var seconds = Mathf.FloorToInt(GameManager.Instance.RestLifeTimer - minutes * 60);

                        value = $"{minutes:00}:{seconds:00}";

                    }
                }
                else
                {
                    value = "Full";
                }
            }
        }

        void OnApplicationPause(bool pauseStatus)
        {
            if (!pauseStatus)
            {
                startTimer = false;
            }
        }
        

        void OnEnable()
        {
            startTimer = false;
        }

        private void OnDisable()
        {
            GameManager.DateOfExit = ServerTime.THIS.serverTime.ToString();
            PlayerData.Instance.DateOfExit = GameManager.DateOfExit.ToString();
        }
    }
}
