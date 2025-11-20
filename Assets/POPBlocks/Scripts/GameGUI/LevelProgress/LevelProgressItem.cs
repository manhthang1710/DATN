using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using POPBlocks.Scripts;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelProgressItem : MonoBehaviour
{
    [SerializeField] private List<GameObject> lockObjects;
    [SerializeField] private List<TextMeshProUGUI> stageTexts;
    [SerializeField] private List<TextMeshProUGUI> levelTexts;
    [SerializeField] private Image icon;
    
    private LevelProgress levelProgress;

    public LevelProgress LevelProgress
    {
        set
        {
            levelProgress = value;
            UpdateDisplay();
        }
        get => levelProgress;
    }
    
    private void UpdateDisplay()
    {
        for (int i = 0; i < stageTexts.Count; i++)
        {
            stageTexts[i].text = levelProgress.StageName;
            levelTexts[i].text = "Levels " + levelProgress.StartLevel + " - " + levelProgress.EndLevel;
        }
        icon.sprite = levelProgress.LevelIcon;
    }
    
    public void Lock()
    {
        lockObjects.ForEach(obj => obj.SetActive(true));
    }
    
    public void Unlock()
    {
        lockObjects.ForEach(obj => obj.SetActive(false));
    }
}
