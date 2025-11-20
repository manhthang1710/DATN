using System;
using TMPro;
using UnityEngine;

public class DotNotification : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI notificationText;
    [SerializeField] private Animator animator;

    public bool UseAnimator = true;
    
    public void ShowNotification(string message)
    {
        notificationText.text = message;
    }

    private void Start()
    {
        animator.enabled = UseAnimator;
    }
}
