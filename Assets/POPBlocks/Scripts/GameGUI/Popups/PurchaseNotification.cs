using POPBlocks.Scripts.GameGUI.Popups;
using TMPro;
using UnityEngine;

public class PurchaseNotification : Popup
{
    [SerializeField]
    private TextMeshProUGUI titleText;
    [SerializeField] 
    private TextMeshProUGUI notificationText;
    
    public void SetNotification(string title, string message)
    {
        if (titleText != null)
        {
            titleText.text = title;
        }
        
        if (notificationText != null)
        {
            notificationText.text = message;
        }
    }
}
