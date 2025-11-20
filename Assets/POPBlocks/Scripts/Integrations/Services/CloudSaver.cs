using System;
using System.Collections;
using UnityEngine;
using System.Collections.Generic;
using System.Globalization;
using Newtonsoft.Json;
using POPBlocks.Scripts;
using Unity.Services.Authentication;
using Unity.Services.CloudSave;

public class CloudSaver : MonoBehaviour
{
    private static CloudSaver _instance;
    private Coroutine _saveRoutine;
    
    void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    public static void ScheduleSave()
    {
        if (_instance == null)
        {
            var go = new GameObject("CloudSaveScheduler");
            _instance = go.AddComponent<CloudSaver>();
            DontDestroyOnLoad(go);
        }

        if (_instance._saveRoutine != null)
            _instance.StopCoroutine(_instance._saveRoutine);

        if (Application.internetReachability == NetworkReachability.NotReachable)
        {
            var time = ServerTime.THIS ? 
                ServerTime.THIS.serverTime.ToString() : 
                DateTime.Now.ToString(CultureInfo.InvariantCulture);
            PlayerPrefs.SetString(GameConstant.PLAYER_LOCAL_LAST_UPDATE_PLAYER_PREFABS_KEY, time);
            PlayerPrefs.Save();   
        }
        _instance._saveRoutine = _instance.StartCoroutine(_instance.SaveAllToCloud());
    }
    
    private void OnApplicationPause(bool pauseStatus)
    {
        if (AuthenticationService.Instance.IsSignedIn)
        {
            SaveData();
        }
    }

    private void OnApplicationQuit()
    {
        if (AuthenticationService.Instance.IsSignedIn)
        {
            SaveData();
        }
    }

    private void SaveData()
    {
        if (!AuthenticationService.Instance.IsSignedIn)
        {
            Debug.LogWarning("⛔ Cannot save: Not signed in.");
            return;
        }
        var time = ServerTime.THIS ? 
            ServerTime.THIS.serverTime.ToString() : 
            DateTime.Now.ToString(CultureInfo.InvariantCulture);
        var data = new Dictionary<string, object>
        {
            { GameConstant.PLAYER_COINS_PLAYER_PREFABS_KEY, PlayerData.Instance.Coins },
            { GameConstant.PLAYER_LIFE_PLAYER_PREFABS_KEY, PlayerData.Instance.Life },
            { GameConstant.PLAYER_SPIN_LEVEL_COUNT_PLAYER_PREFABS_KEY, PlayerData.Instance.SpinCount },
            { GameConstant.PLAYER_LEVEL_CHEST_COUNT_PLAYER_PREFABS_KEY, PlayerData.Instance.LevelChestCount },
            { GameConstant.PLAYER_STAR_CHEST_COUNT_PLAYER_PREFABS_KEY, PlayerData.Instance.StarChestCount },
            { GameConstant.PLAYER_CURRENT_LEVEL_PLAYER_PREFABS_KEY, PlayerData.Instance.CurrentLevel },
            { GameConstant.PLAYER_DATE_OF_EXIT_PLAYER_PREFABS_KEY, time },
            { GameConstant.PLAYER_DATE_SPIN_PLAYER_PREFABS_KEY, PlayerData.Instance.DateSpin },
            { GameConstant.PLAYER_DATE_REWARD_PLAYER_PREFABS_KEY, PlayerData.Instance.DateReward },
            { GameConstant.PLAYER_BOOSTER_DATA_PLAYER_PREFABS_KEY, JsonConvert.SerializeObject(PlayerData.Instance.BoosterData) },
            { GameConstant.PLAYER_CLOUD_LAST_UPDATE_PLAYER_PREFABS_KEY, time }
        };

        CloudSaveService.Instance.Data.ForceSaveAsync(data).ContinueWith(task =>
        {
            if (task.Exception != null)
            {
                Debug.LogWarning("❌ Cloud Save failed: " + task.Exception.Message);
            }
            else
            {
                Debug.Log("✅ Cloud Save success (scheduled).");
            }
        });
    }

    private IEnumerator SaveAllToCloud()
    {
        yield return new WaitForSeconds(2f); // Debounce 2s
        SaveData();
    }
}