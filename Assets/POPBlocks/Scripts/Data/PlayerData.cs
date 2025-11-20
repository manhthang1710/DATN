using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using POPBlocks.Scripts.Boosts;
using UnityEngine;

public class PlayerData
{
    public static readonly PlayerData Instance = new();
    
    public int PlayerID { get; set; }

    public int CurrentLevel
    {
        get => PlayerPrefs.GetInt(GameConstant.PLAYER_CURRENT_LEVEL_PLAYER_PREFABS_KEY, 1);
        set
        {
            PlayerPrefs.SetInt(GameConstant.PLAYER_CURRENT_LEVEL_PLAYER_PREFABS_KEY, value);
            CloudSaver.ScheduleSave();
        }
    }
    
    public int Coins
    {
        get => PlayerPrefs.GetInt(GameConstant.PLAYER_COINS_PLAYER_PREFABS_KEY, 0);
        set
        {
            PlayerPrefs.SetInt(GameConstant.PLAYER_COINS_PLAYER_PREFABS_KEY, value);
            CloudSaver.ScheduleSave();
        }
    }
    
    public int Life
    {
        get => PlayerPrefs.GetInt(GameConstant.PLAYER_LIFE_PLAYER_PREFABS_KEY, 0);
        set 
        {
            PlayerPrefs.SetInt(GameConstant.PLAYER_LIFE_PLAYER_PREFABS_KEY, value);
            CloudSaver.ScheduleSave();
        }
    }
    
    public int SpinCount
    {
        get => PlayerPrefs.GetInt(GameConstant.PLAYER_SPIN_LEVEL_COUNT_PLAYER_PREFABS_KEY, 0);
        set
        {
            PlayerPrefs.SetInt(GameConstant.PLAYER_SPIN_LEVEL_COUNT_PLAYER_PREFABS_KEY, value);
            CloudSaver.ScheduleSave();
        }
    }
    
    public int LevelChestCount
    {
        get => PlayerPrefs.GetInt(GameConstant.PLAYER_LEVEL_CHEST_COUNT_PLAYER_PREFABS_KEY, 0);
        set 
        {
            PlayerPrefs.SetInt(GameConstant.PLAYER_LEVEL_CHEST_COUNT_PLAYER_PREFABS_KEY, value);
            CloudSaver.ScheduleSave();
        }
    }
    
    public int StarChestCount
    {
        get => PlayerPrefs.GetInt(GameConstant.PLAYER_STAR_CHEST_COUNT_PLAYER_PREFABS_KEY, 0);
        set 
        {
            PlayerPrefs.SetInt(GameConstant.PLAYER_STAR_CHEST_COUNT_PLAYER_PREFABS_KEY, value);
            CloudSaver.ScheduleSave();
        }
    }
    
    public string DateOfExit
    {
        get => PlayerPrefs.GetString(GameConstant.PLAYER_DATE_OF_EXIT_PLAYER_PREFABS_KEY, default(DateTime).ToString());
        set 
        {
            PlayerPrefs.SetString(GameConstant.PLAYER_DATE_OF_EXIT_PLAYER_PREFABS_KEY, value);
            CloudSaver.ScheduleSave();
        }
    }
    
    public float ResetLifeTimer
    {
        get => PlayerPrefs.GetFloat(GameConstant.PLAYER_RESET_LIFE_TIMER_PLAYER_PREFABS_KEY, 0f);
        set => PlayerPrefs.SetFloat(GameConstant.PLAYER_RESET_LIFE_TIMER_PLAYER_PREFABS_KEY, value);
    }
    
    public string DateSpin
    {
        get => PlayerPrefs.GetString(GameConstant.PLAYER_DATE_SPIN_PLAYER_PREFABS_KEY, default(DateTime).ToString());
        set 
        {
            PlayerPrefs.SetString(GameConstant.PLAYER_DATE_SPIN_PLAYER_PREFABS_KEY, value);
            CloudSaver.ScheduleSave();
        }
    }
    
    public string DateReward
    {
        get => PlayerPrefs.GetString(GameConstant.PLAYER_DATE_REWARD_PLAYER_PREFABS_KEY, default(DateTime).ToString());
        set 
        {
            PlayerPrefs.SetString(GameConstant.PLAYER_DATE_REWARD_PLAYER_PREFABS_KEY, value);
            CloudSaver.ScheduleSave();
        }
    }
    
    public Dictionary<BoostType, int> BoosterData
    {
        get
        {
            var boosterDataString = PlayerPrefs.GetString(GameConstant.PLAYER_BOOSTER_DATA_PLAYER_PREFABS_KEY, "");
            var boostSettings = Resources.Load<BoostSettings>("Settings/BoostSettings").boosts;
            if (string.IsNullOrEmpty(boosterDataString))
            {
                // Initialize with default values if no data exists
                var boosterDic = new Dictionary<BoostType, int>();
                foreach (var boost in boostSettings)
                {
                    boosterDic[boost.boostType] = boost.startCount;
                }
                return boosterDic;
            }
            var boosterData = JsonConvert.DeserializeObject<Dictionary<BoostType, int>>(boosterDataString);
            return boosterData;
        }
        set
        {
            var boosterDataString = JsonConvert.SerializeObject(value);
            PlayerPrefs.SetString(GameConstant.PLAYER_BOOSTER_DATA_PLAYER_PREFABS_KEY, boosterDataString);
            CloudSaver.ScheduleSave();
        }
    }

    public void UpdateBooster(BoostType boostType, int count)
    {
        var boosterData = BoosterData;
        if (boosterData.ContainsKey(boostType))
        {
            boosterData[boostType] = count;
        }
        else
        {
            boosterData.Add(boostType, count);
        }
        BoosterData = boosterData;
        CloudSaver.ScheduleSave();
    }
    
    public void AddBooster(BoostType type, int count)
    {
        var boosterData = BoosterData;
        if (boosterData.ContainsKey(type))
        {
            boosterData[type] += count;
        }
        else
        {
            boosterData[type] = count;
        }
        BoosterData = boosterData;
        CloudSaver.ScheduleSave();
    }
    
    public void SpendBooster(BoostType type)
    {
        if (BoosterData.ContainsKey(type) && BoosterData[type] > 0)
        {
            BoosterData[type]--;
            PlayerPrefs.SetString(GameConstant.PLAYER_BOOSTER_DATA_PLAYER_PREFABS_KEY, JsonConvert.SerializeObject(BoosterData));
            CloudSaver.ScheduleSave();
        }
        else
        {
            Debug.LogWarning($"No booster of type {type} available to spend.");
        }
    }

    public int GetBoosterCount(BoostType type)
    {
        var boosterData = BoosterData;
        return boosterData.GetValueOrDefault(type, 0);
    }
}
