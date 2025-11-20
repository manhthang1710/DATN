using System;
using GooglePlayGames;
using Unity.Services.Authentication;
using Unity.Services.CloudSave;
using Unity.Services.Core;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class LoginHandler : MonoBehaviour
{
    public Authenticator authenticator;
    public PlayerDataMigrator dataMigrator;
    
    public UnityEvent LoginSuccess;
    public UnityEvent LoginFailure;

    void Awake()
    {
        PlayGamesPlatform.Activate();
    }
    
    async void Start()
    {
        await UnityServices.InitializeAsync();
        
        bool signedIn = false;

#if UNITY_ANDROID && !UNITY_EDITOR
        try
        {
            await authenticator.LoginWithGooglePlayGames();
            signedIn = AuthenticationService.Instance.IsSignedIn;
        }
        catch
        {
            Debug.LogWarning("Google Play login failed or canceled.");
        }
#elif UNITY_IOS && !UNITY_EDITOR
        try
        {
            await authenticator.LoginWithAppleGameCenter();
            signedIn = AuthenticationService.Instance.IsSignedIn;
        }
        catch (OperationCanceledException)
        {
            Debug.LogWarning("Apple Game Center login canceled by user.");
        }
        catch
        {
            Debug.LogWarning("Apple Game Center login failed.");
        }
#elif UNITY_EDITOR
        try
        {
            await authenticator.SignInAnonymouslyAsync();
            signedIn = AuthenticationService.Instance.IsSignedIn;
            Debug.Log("Logged in as: " + AuthenticationService.Instance.PlayerId);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
#endif



        if (!signedIn)
        {
            Debug.LogWarning("Proceeding without login. Some features may be unavailable.");
            LoginSuccess?.Invoke();
            SceneManager.LoadScene("main");
            return;
        }
        
        LoginSuccess?.Invoke();

        Debug.Log($"Player ID: {AuthenticationService.Instance.PlayerId}");

        var cloudData = await CloudSaveService.Instance.Data.LoadAllAsync();
        bool hasCloudData = cloudData != null && cloudData.Count > 0;

        if (hasCloudData)
        {
            Debug.Log("Cloud data found. Checking timestamps...");

            string cloudTimeStr = cloudData.ContainsKey(GameConstant.PLAYER_CLOUD_LAST_UPDATE_PLAYER_PREFABS_KEY)
                ? cloudData[GameConstant.PLAYER_CLOUD_LAST_UPDATE_PLAYER_PREFABS_KEY]
                : null;

            string localTimeStr = PlayerPrefs.GetString(GameConstant.PLAYER_LOCAL_LAST_UPDATE_PLAYER_PREFABS_KEY, null);

            bool shouldOverrideCloud = false;

            if (!string.IsNullOrEmpty(localTimeStr))
            {
                DateTime localTime = DateTime.Parse(localTimeStr, null, System.Globalization.DateTimeStyles.RoundtripKind);
                DateTime cloudTime = !string.IsNullOrEmpty(cloudTimeStr)
                    ? DateTime.Parse(cloudTimeStr, null, System.Globalization.DateTimeStyles.RoundtripKind)
                    : DateTime.MinValue;

                if (localTime > cloudTime)
                {
                    shouldOverrideCloud = true;
                }
            }

            if (shouldOverrideCloud)
            {
                Debug.Log("📤 Local data is newer → Overriding cloud with local...");
                await dataMigrator.TryMigrateLocalDataIfNeeded(true); // Force save local to cloud
                await dataMigrator.SyncCloudToPlayerData();       // Load it back into runtime
            }
            else
            {
                Debug.Log("📥 Cloud data is newer or equal → Using cloud data...");
                await dataMigrator.SyncCloudToPlayerData();
            }

            SceneManager.LoadScene("main");
        }
        else
        {
            if (dataMigrator.HasLegacyData())
            {
                Debug.Log("Legacy local data found. Migrating to cloud...");
                await dataMigrator.TryMigrateLocalDataIfNeeded();

                await dataMigrator.SyncCloudToPlayerData();
                
                SceneManager.LoadScene("main");
            }
            else
            {
                Debug.Log("No cloud or legacy data found. Starting fresh...");
                SceneManager.LoadScene("main");
            }
        }

        Debug.Log("Login and data migration completed successfully.");
    }
}
