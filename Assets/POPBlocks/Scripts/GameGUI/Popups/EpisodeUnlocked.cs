using System;
using POPBlocks.Scripts;
using POPBlocks.Scripts.GameGUI.Popups;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EpisodeUnlocked : Popup
{
    public LevelProgressData levelProgress;
    [SerializeField] private TextMeshProUGUI episodeText;
    [SerializeField] private Image episodeImage;

    private void Start()
    {
        UpdateStageDisplay();
    }

    public void UpdateStageDisplay()
    {
        var currentLevel = PlayerData.Instance.CurrentLevel;
        var episode = levelProgress.LevelProgresses.Find(x => x.StartLevel <= currentLevel && x.EndLevel >= currentLevel);
        if (episode != null)
        {
            episodeText.text = $"{episode.StageName}";
            episodeImage.sprite = episode.LevelIcon;
        }
        else
        {
            episodeText.text = "Episode Unlocked";
            episodeImage.sprite = null; // or set a default image
        }
    }
}
