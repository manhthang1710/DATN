using POPBlocks.Scripts.GameGUI.Popups;
using TMPro;
using UnityEngine;

public class ChestPopup : Popup
{
    [SerializeField] private GameObject levelChest;
    [SerializeField] private GameObject starChest;
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    
    public void SetChest(bool isLevelChest, string title, string description)
    {
        levelChest.SetActive(isLevelChest);
        starChest.SetActive(!isLevelChest);
        titleText.text = title;
        descriptionText.text = description;
    }
}
