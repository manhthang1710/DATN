using System;
using System.Threading.Tasks;
using GooglePlayGames;
using GooglePlayGames.BasicApi;
using Unity.Services.Authentication;
using Unity.Services.Core;
using UnityEngine;
using UnityEngine.Events;

public class Authenticator : MonoBehaviour
{
#region android
#if UNITY_ANDROID
    private string _token;
    private string _error;

    public async Task LoginWithGooglePlayGames()
    {
        try
        {
            await LoginGooglePlayGames();
            await SignInWithGooglePlayGamesAsync(_token);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
    
    public Task LoginGooglePlayGames()
    {
        var tcs = new TaskCompletionSource<object>();
        PlayGamesPlatform.Instance.Authenticate((success) =>
        {
            if (success == SignInStatus.Success)
            {
                Debug.Log("Login with Google Play games successful.");
                PlayGamesPlatform.Instance.RequestServerSideAccess(true, code =>
                {
                    Debug.Log("Authorization code: " + code);
                    _token = code;
                    // This token serves as an example to be used for SignInWithGooglePlayGames
                    tcs.SetResult(null);
                });
            }
            else
            {
                _error = "Failed to retrieve Google play games authorization code";
                Debug.Log("Login Unsuccessful");
                tcs.SetException(new Exception("Failed"));
            }
        });
        return tcs.Task;
    }


    public async Task SignInWithGooglePlayGamesAsync(string authCode)
    {
        try
        {
            await AuthenticationService.Instance.SignInWithGooglePlayGamesAsync(authCode);
            Debug.Log($"PlayerID: {AuthenticationService.Instance.PlayerId}"); //Display the Unity Authentication PlayerID
            Debug.Log("SignIn is successful.");
        }
        catch (AuthenticationException ex)
        {
            // Compare error code to AuthenticationErrorCodes
            // Notify the player with the proper error message
            _error = ex.Message;
            Debug.LogException(ex);
        }
        catch (RequestFailedException ex)
        {
            // Compare error code to CommonErrorCodes
            // Notify the player with the proper error message
            _error = ex.Message;
            Debug.LogException(ex);
        }
    }
#endif

#endregion

#region iOS
#if UNITY_IOS
    string Signature;
    string TeamPlayerID;
    string Salt;
    string PublicKeyUrl;
    string Timestamp;
    
    public async Task LoginWithAppleGameCenter()
    {
        try
        {
            bool authenticated = await LoginAppleGameCenter();
            if (!authenticated)
            {
                Debug.LogWarning("Apple Game Center login canceled by user.");
                throw new OperationCanceledException("User canceled Apple Game Center login.");
            }
            await SignInWithAppleGameCenterAsync(Signature, TeamPlayerID, PublicKeyUrl, Salt, ulong.Parse(Timestamp));
        }
        catch (OperationCanceledException)
        {
            // Handle cancellation (e.g., fallback to anonymous or allow play)
            Debug.LogWarning("Apple Game Center login was canceled.");
            throw;
        }
        catch (Exception e)
        {
            Debug.LogError($"Error during Apple Game Center login: {e.Message}");
            throw;
        }
    }
    
    async Task SignInWithAppleGameCenterAsync(string signature, string teamPlayerId, string   publicKeyURL, string salt, ulong timestamp)
    {
        try
        {
            await AuthenticationService.Instance.SignInWithAppleGameCenterAsync(signature, teamPlayerId, publicKeyURL, salt, timestamp);
            Debug.Log("SignIn is successful.");
        }
        catch (AuthenticationException ex)
        {
            // Compare error code to AuthenticationErrorCodes
            // Notify the player with the proper error message
            Debug.LogException(ex);
        }
        catch (RequestFailedException ex)
        {
            // Compare error code to CommonErrorCodes
            // Notify the player with the proper error message
            Debug.LogException(ex);
        }
    }

    private async Task<bool> LoginAppleGameCenter()
    {
        if (!GKLocalPlayer.Local.IsAuthenticated)
        {
            try
            {
                // Perform the authentication.
                var player = await GKLocalPlayer.Authenticate();
                Debug.Log($"GameKit Authentication: player {player}");
                if (player == null)
                {
                    Debug.LogError("GameKit Authentication: player is null");
                    return false;
                }

                // Grab the display name.
                var localPlayer = GKLocalPlayer.Local;
                Debug.Log($"Local Player: {localPlayer.DisplayName}");

                // Fetch the items.
                var fetchItemsResponse =  await GKLocalPlayer.Local.FetchItems();

                Signature = Convert.ToBase64String(fetchItemsResponse.GetSignature());
                TeamPlayerID = localPlayer.TeamPlayerId;
                Debug.Log($"Team Player ID: {TeamPlayerID}");

                Salt = Convert.ToBase64String(fetchItemsResponse.GetSalt());
                PublicKeyUrl = fetchItemsResponse.PublicKeyUrl;
                Timestamp = fetchItemsResponse.Timestamp.ToString();

                Debug.Log($"GameKit Authentication: signature => {Signature}");
                Debug.Log($"GameKit Authentication: publickeyurl => {PublicKeyUrl}");
                Debug.Log($"GameKit Authentication: salt => {Salt}");
                Debug.Log($"GameKit Authentication: Timestamp => {Timestamp}");
                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"GameKit Authentication failed: {e.Message}");
                return false;
            }
        }
        else
        {
            Debug.Log("AppleGameCenter player already logged in.");
            return true;
        }
    }

#endif
#endregion

    public Task SignInAnonymouslyAsync()
    {
        var tcs = new TaskCompletionSource<object>();
        AuthenticationService.Instance.SignInAnonymouslyAsync().ContinueWith(task =>
        {
            if (task.IsCompletedSuccessfully)
            {
                Debug.Log($"PlayerID: {AuthenticationService.Instance.PlayerId}"); //Display the Unity Authentication PlayerID
                Debug.Log("SignIn is successful.");
                tcs.SetResult(null);
            }
            else
            {
                _error = task.Exception?.Message ?? "Unknown error during anonymous sign-in";
                Debug.LogError(_error);
                tcs.SetException(task.Exception ?? new Exception(_error));
            }
        });
        return tcs.Task;
    }
}
