using POPBlocks.Scripts;
using POPBlocks.Scripts.GameGUI.Popups;
using UnityEngine;
using UnityEngine.UI;

public class LevelProgressPage : MonoBehaviour
{
    public ScrollRect scrollView;
    private float[] pos;
    private LevelProgressItem[] items;
    public LevelProgressData levelProgressData;
    private int currentPage;

    private void Start()
    {
        scrollView.verticalNormalizedPosition = 0;
        items = GetComponentsInChildren<LevelProgressItem>();
        pos = new float[items.Length];
        UpdateLevelProgressItems();
    }

    private void UpdateLevelProgressItems()
    {
        float distance = 1f / (pos.Length - 1f);
        for (int i = 0; i < pos.Length; i++)
        {
            pos[i] = distance * i;
        }
        for (int i = 0; i < items.Length; i++)
        {
            if(i == items.Length - 1) return;
            items[i].LevelProgress = levelProgressData.LevelProgresses[i];
            var currentLevel = PlayerData.Instance.CurrentLevel;
            if (currentLevel >= levelProgressData.LevelProgresses[i].StartLevel)
            {
                items[i].Unlock();
            }
            else
            {
                items[i].Lock();
            }
            if(currentLevel >= levelProgressData.LevelProgresses[i].StartLevel && currentLevel <= levelProgressData.LevelProgresses[i].EndLevel)
            {
                scrollView.verticalNormalizedPosition = pos[i];
                currentPage = i;
            }
        }
        
        var currentStage = PlayerPrefs.GetInt("currentStage", 0);
        if(currentPage != currentStage)
        {
            PopupManager.Instance.episodeUnlocked.Show();
            PlayerPrefs.SetInt("currentStage", currentPage);
        }
    }

    private void Update()
    {
        float distance = 1f / (pos.Length - 1f);

        for (int i = 0; i < pos.Length; i++)
        {
            if(scrollView.verticalNormalizedPosition < pos[i] + (distance / 2) && scrollView.verticalNormalizedPosition > pos[i] - (distance / 2))
            {
                items[i].transform.localScale = Vector2.Lerp(items[i].transform.localScale, new Vector2(1.2f, 1.2f), 0.1f);
                for (int j = 0; j < pos.Length; j++)
                {
                    if (j != i)
                    {
                        items[j].transform.localScale = Vector2.Lerp(items[j].transform.localScale, new Vector2(1f, 1f), 0.1f);
                    }
                }
            }
        }
    }
}
