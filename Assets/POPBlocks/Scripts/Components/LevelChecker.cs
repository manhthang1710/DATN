using POPBlocks.Scripts.Scriptables;
using UnityEngine;
using UnityEngine.UI;

public class LevelChecker : MonoBehaviour
{
    public GameObject objectToCheck;

    void Start() 
    {
        var gameSettings = Resources.Load<GameSettings>("Settings/GameSettings");
        var currentLevel = PlayerData.Instance.CurrentLevel;
        if (currentLevel < gameSettings.afterLevel)
        {
            objectToCheck.SetActive(false);
        } else {
            objectToCheck.SetActive(true);
        }
    }
}
