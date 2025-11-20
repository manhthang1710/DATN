using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class TabMenu : MonoBehaviour
{
    [SerializeField] private GameObject activeGO;
    [SerializeField] private GameObject iconGO;
    public UnityAction<bool> TabActiveAction;
    
    public void ActiveTab()
    {
        iconGO.transform.localScale = Vector3.one * 1.2f;
        activeGO.SetActive(true);
        TabActiveAction?.Invoke(true);
    }
    
    public void DeActiveTab()
    {
        iconGO.transform.localScale = Vector3.one;
        activeGO.SetActive(false);
        TabActiveAction?.Invoke(false);
    }
}
