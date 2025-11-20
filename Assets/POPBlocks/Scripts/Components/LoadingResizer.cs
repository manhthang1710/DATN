using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LoadingResizer : MonoBehaviour
{
    public Image loadingImage;

    private void Start()
    {
        ResizeLoadingBackground();
    }

    private void OnValidate()
    {
        ResizeLoadingBackground();
    }

    private void ResizeLoadingBackground()
    {
        var ratio = (float)Screen.height / (float)Screen.width;
        // for IPAD
        if (ratio < 1.45)
        {
            loadingImage.transform.localScale = new Vector3(1.7f, 1.7f, 1.7f);
        }
        else if (ratio > 2.4)
        {
            loadingImage.transform.localScale = new Vector3(1.3f, 1.3f, 1.3f);
        }
        else if (ratio > 1.5)
        {
            loadingImage.transform.localScale = new Vector3(1.4f, 1.4f, 1.4f);
        }else 
        {
            loadingImage.transform.localScale = new Vector3(1.1f, 1.1f, 1.1f);
        }
    }
}
