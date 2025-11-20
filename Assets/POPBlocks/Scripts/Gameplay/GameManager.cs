using System;
using System.Collections.Generic;
using DG.Tweening;
using POPBlocks.Scripts.Boosts;
using POPBlocks.Scripts.GameGUI;
using POPBlocks.Scripts.GameGUI.Popups;
using POPBlocks.Scripts.LevelHandle;
using POPBlocks.Scripts.Scriptables;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace POPBlocks.Scripts
{
    /// <summary>
    /// basic game functions and variables called from main and game scenes
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        //coins GUI element
        public GUICounter coins;
        //lives GUI element
        public GUICounter lives;
        //instance
        public static GameManager Instance;
        //boosts using in main scene and game scene
        public List<BoostType> boostTypes = new List<BoostType>();
        public List<BoostType> boostTypesGame = new List<BoostType>();
        //date of exit from the game for cheat protection purpose
        public static string DateOfExit { get; set; }
        //time is rest for refill life
        public float RestLifeTimer;
        //level num should be restarted
        public int restartedLevel;
        public bool win;
        public bool openNextLevel;
        private int totalLevels;
        [HideInInspector]public GameSettings gameSettings;

        private void Awake()
        {
            if (Instance == null)
            {
                Application.targetFrameRate = 120;
                DOTween.Init();
                DOTween.SetTweensCapacity(500, 125);
                PlayerPrefs.SetInt("FirstLoaded", 0);
                PlayerPrefs.SetInt("NeedCheck", 0);
                PlayerPrefs.SetInt("FirstLoaded", 0);
                PlayerPrefs.SetInt("IncreaseCoin", 0);
                Instance = this;
            }
            else if(Instance != this)
                Destroy(gameObject);
            DontDestroyOnLoad(this);
            DateOfExit = PlayerData.Instance.DateOfExit;
            RestLifeTimer = PlayerData.Instance.ResetLifeTimer;
            if (DateOfExit == "" || DateOfExit == default(DateTime).ToString())
                DateOfExit = ServerTime.THIS.serverTime.ToString();
            if (totalLevels == 0)
                totalLevels = Resources.LoadAll<Level>("Levels").Length;
            if (SceneManager.GetActiveScene().name == "main")
            {
                PlayerPrefs.SetInt("OpenLevelTest", 0);
                PlayerPrefs.Save();
            }
            gameSettings = Resources.Load<GameSettings>("Settings/GameSettings");
        }

        private void OnEnable()
        {
            if (!ServerTime.THIS.dateReceived)
            {
                ServerTime.OnDateReceived += CheckSpendLife;
            }
        }
        
        private void OnDisable()
        {
            ServerTime.OnDateReceived -= CheckSpendLife;
        }

        void CheckSpendLife()
        {
            var dropLevel = PlayerPrefs.GetInt("DropLevel", 0);
            if (dropLevel == 1)
            {
                SpendLife(1, false);
                PlayerPrefs.SetInt("DropLevel", 0);
            }
        }

        /// <summary>
        /// Purchasing initiated
        /// </summary>
        /// <param name="cost">coins to spend</param>
        /// <returns>true if coins is enough</returns>
        public bool Purchasing(int cost)
        {
            if (GetCoins() >= cost)
            {
                coins.DecrementValue(cost);
                return true;
            }
            PopupManager.Instance.shop.Show();
            return false;
        }

        /// <summary>
        /// Consuming life
        /// </summary>
        /// <param name="lifeCost">life to consume</param>
        /// <param name="checkLife"></param>
        /// <returns>true if lives is enough</returns>
        public bool SpendLife(int lifeCost, bool checkLife)
        {
            if (GetLife() >= lifeCost)
            {
                lives.DecrementValue(lifeCost);
                return true;
            }
            if (!checkLife) return true;
            PopupManager.Instance.life_shop.Show();
            return false;
        }
        
        /// <summary>
        /// Check lives is more than 0
        /// </summary>
        /// <returns>true if lives > 0 </returns>
        public bool CheckLife()
        {
            if (GetLife() > 0)
                return true;
            PopupManager.Instance.life_shop.Show();
            return false;
        }

        /// <summary>
        /// Getting coins amount from variable or from PlayerPrefs
        /// </summary>
        /// <returns>amount of coins</returns>
        private int GetCoins()
        {
            return coins != null ? coins.GetValue() : PlayerData.Instance.Coins;
        }
        
        /// <summary>
        /// Getting lives amount from variable or from PlayerPrefs
        /// </summary>
        /// <returns>amount of lives</returns>
        private int GetLife()
        {
            return lives != null ? lives.GetValue() : PlayerData.Instance.Life;
        }
        
        /// <summary>
        /// Called on hiding the game on a device
        /// </summary>
        /// <param name="pauseStatus">true if the game was hide</param>
        void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
            {
                if (RestLifeTimer > 0)
                {
                    PlayerData.Instance.ResetLifeTimer = RestLifeTimer;
                }

                DateOfExit = ServerTime.THIS.serverTime.ToString();
                PlayerData.Instance.DateOfExit = ServerTime.THIS.serverTime.ToString();
            }
        }
        
        /// <summary>
        /// Called on game quit
        /// </summary>
        void OnApplicationQuit()
        {
            if (RestLifeTimer > 0)
            {
                PlayerData.Instance.ResetLifeTimer = RestLifeTimer;
            }
            PlayerData.Instance.DateOfExit = ServerTime.THIS.serverTime.ToString();

            PlayerPrefs.SetInt("FirstLoaded", 0);
            PlayerPrefs.SetInt("NeedCheck", 0);
            PlayerPrefs.SetInt("FirstLoaded", 0);
            PlayerPrefs.SetInt("IncreaseCoin", 0);
            PlayerPrefs.Save();
        }

        public bool IsLifeFull()
        {
            return lives.GetValue() == gameSettings.CapOfLife;
        }

    }
}