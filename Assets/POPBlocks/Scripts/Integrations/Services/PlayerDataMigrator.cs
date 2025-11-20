using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using Unity.Services.CloudSave;
using System.Threading.Tasks;
using Newtonsoft.Json;
using POPBlocks.Scripts;
using POPBlocks.Scripts.Boosts;

public class PlayerDataMigrator : MonoBehaviour
{
    public bool HasLegacyData()
    {
        return PlayerPrefs.HasKey(GameConstant.PLAYER_COINS_PLAYER_PREFABS_KEY)
               || PlayerPrefs.HasKey(GameConstant.PLAYER_CURRENT_LEVEL_PLAYER_PREFABS_KEY)
               || PlayerPrefs.HasKey(GameConstant.PLAYER_BOOSTER_DATA_PLAYER_PREFABS_KEY)
               || PlayerPrefs.HasKey(GameConstant.PLAYER_LIFE_PLAYER_PREFABS_KEY)
               || PlayerPrefs.HasKey(GameConstant.PLAYER_DATE_OF_EXIT_PLAYER_PREFABS_KEY)
               || PlayerPrefs.HasKey(GameConstant.PLAYER_SPIN_LEVEL_COUNT_PLAYER_PREFABS_KEY)
               || PlayerPrefs.HasKey(GameConstant.PLAYER_LEVEL_CHEST_COUNT_PLAYER_PREFABS_KEY)
               || PlayerPrefs.HasKey(GameConstant.PLAYER_STAR_CHEST_COUNT_PLAYER_PREFABS_KEY)
               || PlayerPrefs.HasKey(GameConstant.PLAYER_DATE_SPIN_PLAYER_PREFABS_KEY)
               || PlayerPrefs.HasKey(GameConstant.PLAYER_DATE_REWARD_PLAYER_PREFABS_KEY);
    }
    
    public async Task TryMigrateLocalDataIfNeeded(bool force = false)
    {
        var cloudData = await CloudSaveService.Instance.Data.LoadAllAsync();
        bool hasCloudData = cloudData != null && cloudData.Count > 0;

        if (hasCloudData && !force)
        {
            Debug.Log("Cloud data exists. No migration needed.");
            return;
        }
        if (!HasLegacyData())
        {
            Debug.Log("No legacy local data found. Migration not needed.");
            return;
        }

        Debug.Log("Legacy local data found. Starting migration to Cloud Save...");
        var time = ServerTime.THIS ? 
            ServerTime.THIS.serverTime.ToString() : 
            DateTime.Now.ToString(CultureInfo.InvariantCulture);
        var data = new Dictionary<string, object>
        {
            { GameConstant.PLAYER_COINS_PLAYER_PREFABS_KEY, PlayerData.Instance.Coins },
            { GameConstant.PLAYER_CURRENT_LEVEL_PLAYER_PREFABS_KEY, PlayerData.Instance.CurrentLevel },
            { GameConstant.PLAYER_LIFE_PLAYER_PREFABS_KEY, PlayerData.Instance.Life },
            { GameConstant.PLAYER_SPIN_LEVEL_COUNT_PLAYER_PREFABS_KEY, PlayerData.Instance.SpinCount },
            { GameConstant.PLAYER_LEVEL_CHEST_COUNT_PLAYER_PREFABS_KEY, PlayerData.Instance.LevelChestCount },
            { GameConstant.PLAYER_STAR_CHEST_COUNT_PLAYER_PREFABS_KEY, PlayerData.Instance.StarChestCount },
            { GameConstant.PLAYER_DATE_OF_EXIT_PLAYER_PREFABS_KEY, PlayerData.Instance.DateOfExit },
            { GameConstant.PLAYER_DATE_SPIN_PLAYER_PREFABS_KEY, PlayerData.Instance.DateSpin },
            { GameConstant.PLAYER_DATE_REWARD_PLAYER_PREFABS_KEY, PlayerData.Instance.DateReward },
            { GameConstant.PLAYER_BOOSTER_DATA_PLAYER_PREFABS_KEY, JsonConvert.SerializeObject(PlayerData.Instance.BoosterData) },
            { GameConstant.PLAYER_CLOUD_LAST_UPDATE_PLAYER_PREFABS_KEY, time }
        };
        

        await CloudSaveService.Instance.Data.ForceSaveAsync(data);
        Debug.Log("✅ Migrate local data to Cloud Save completed successfully.");
    }

    public async Task SyncCloudToPlayerData()
    {
        var data = await CloudSaveService.Instance.Data.LoadAllAsync();

        if (data == null || data.Count == 0)
        {
            Debug.Log("No cloud data found to sync.");
            return;
        }

        Debug.Log("Syncing cloud data to PlayerPrefs...");

        // Int values
        PlayerData.Instance.Coins = GetInt(data, GameConstant.PLAYER_COINS_PLAYER_PREFABS_KEY, 0);
        PlayerData.Instance.CurrentLevel = GetInt(data, GameConstant.PLAYER_CURRENT_LEVEL_PLAYER_PREFABS_KEY, 1);
        PlayerData.Instance.Life = GetInt(data, GameConstant.PLAYER_LIFE_PLAYER_PREFABS_KEY, 0);
        PlayerData.Instance.SpinCount = GetInt(data, GameConstant.PLAYER_SPIN_LEVEL_COUNT_PLAYER_PREFABS_KEY, 0);
        PlayerData.Instance.LevelChestCount = GetInt(data, GameConstant.PLAYER_LEVEL_CHEST_COUNT_PLAYER_PREFABS_KEY, 0);
        PlayerData.Instance.StarChestCount = GetInt(data, GameConstant.PLAYER_STAR_CHEST_COUNT_PLAYER_PREFABS_KEY, 0);

        // String dates
        PlayerData.Instance.DateOfExit = GetString(data, GameConstant.PLAYER_DATE_OF_EXIT_PLAYER_PREFABS_KEY, default(DateTime).ToString(CultureInfo.InvariantCulture));
        PlayerData.Instance.DateSpin = GetString(data, GameConstant.PLAYER_DATE_SPIN_PLAYER_PREFABS_KEY, default(DateTime).ToString(CultureInfo.InvariantCulture));
        PlayerData.Instance.DateReward = GetString(data, GameConstant.PLAYER_DATE_REWARD_PLAYER_PREFABS_KEY, default(DateTime).ToString(CultureInfo.InvariantCulture));
        
        // Booster Data (JSON string → Dictionary)
        if (data.TryGetValue(GameConstant.PLAYER_BOOSTER_DATA_PLAYER_PREFABS_KEY, out var boosterJson))
        {
            var boosterDict = JsonConvert.DeserializeObject<Dictionary<BoostType, int>>(boosterJson);
            PlayerData.Instance.BoosterData = boosterDict;
        }

        Debug.Log("Cloud data synced to PlayerPrefs.");
    }

    private int GetInt(Dictionary<string, string> data, string key, int defaultValue)
    {
        return data.TryGetValue(key, out var valStr) && int.TryParse(valStr, out var result) ? result : defaultValue;
    }

    private float GetFloat(Dictionary<string, string> data, string key, float defaultValue)
    {
        return data.TryGetValue(key, out var valStr) && float.TryParse(valStr, out var result) ? result : defaultValue;
    }

    private string GetString(Dictionary<string, string> data, string key, string defaultValue)
    {
        return data.TryGetValue(key, out var valStr) ? valStr : defaultValue;
    }
}
