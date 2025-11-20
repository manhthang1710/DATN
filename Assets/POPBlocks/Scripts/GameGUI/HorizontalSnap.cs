using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HorizontalSnap : MonoBehaviour
{
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private List<TabMenuContent> tabMenuContents;
    
    public float snapSpeed = 10f;
    private float[] positions;
    private int targetIndex = 1;
    private float dragStartPos;
    private bool isDragging;

    private TabMenuContent currentTab;
    void Start()
    {
        int itemCount = scrollRect.content.childCount;
        positions = new float[itemCount];
        for (int i = 0; i < itemCount; i++)
        {
            positions[i] = i * (1f / (itemCount - 1));
        }
        tabMenuContents[1].ActiveTab();
        scrollRect.horizontalNormalizedPosition = positions[1];
        
        tabMenuContents.ForEach(tab =>
        {
            tab.OnActiveTab += () =>
            {
                var index = tabMenuContents.IndexOf(tab);
                targetIndex = index;
                isDragging = false;
            };
        });
    }
    void Update()
    {
#if UNITY_EDITOR
        if(Input.GetMouseButtonDown(0))
        {
            OnBeginDrag();
        } else if (Input.GetMouseButtonUp(0))
        {
            OnEndDrag();
        }
#elif UNITY_ANDROID

        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
            {
                OnBeginDrag();
            }
            else if (touch.phase == TouchPhase.Ended)
            {
                OnEndDrag();
            }
        }
#endif
        
        if (!isDragging)
        {
            scrollRect.horizontalNormalizedPosition = Mathf.Lerp(
                scrollRect.horizontalNormalizedPosition,
                positions[targetIndex],
                Time.deltaTime * snapSpeed
            );
            if (Approximately(scrollRect.horizontalNormalizedPosition, positions[targetIndex]))
            {
                isDragging = true;
                DeActiveAllTabs();
                tabMenuContents[targetIndex].ActiveTab();
            }
        }
    }
    
    public void DeActiveAllTabs()
    {
        foreach (var tabMenuContent in tabMenuContents)
        {
            tabMenuContent.DeActiveTab();
        }
    }
    
    public void OnBeginDrag()
    {
        isDragging = true;
        dragStartPos = scrollRect.horizontalNormalizedPosition;
    }

    public void OnEndDrag()
    {
        isDragging = false;
        var dragEndPos = scrollRect.horizontalNormalizedPosition;
        var dragDistance = dragEndPos - dragStartPos;

        if (dragDistance < -0.1f && targetIndex > 0)
        {
            targetIndex--;
        }
        else if (dragDistance > 0.1f && targetIndex < positions.Length - 1)
        {
            targetIndex++;
        }
    }
    
    private bool Approximately(float a, float b, float tolerance = 0.3f)
    {
        return Mathf.Abs(a - b) < tolerance;
    }
}
