using System;
using UnityEngine;
using UnityEngine.Events;

public class TabMenuContent : MonoBehaviour
{
    [SerializeField] private TabMenu tabMenu;

    public UnityAction OnActiveTab;
    public UnityAction OnDeActiveTab;

    private void Start()
    {
        tabMenu.TabActiveAction += OnTabActive;
    }
    
    public void OnTabActive(bool isActive)
    {
        if (isActive)
        {
            OnActiveTab?.Invoke();
        }
        else
        {
            OnDeActiveTab?.Invoke();
        }
    }

    public void ActiveTab()
    {
        tabMenu.ActiveTab();
    }
    
    public void DeActiveTab()
    {
        tabMenu.DeActiveTab();
    }
}
