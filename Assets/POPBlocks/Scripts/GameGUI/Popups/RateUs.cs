using System.Collections;
using Google.Play.Review;
using POPBlocks.Scripts.GameGUI.Popups;
using UnityEngine;

public class RateUs : Popup
{
    private ReviewManager reviewManager;
    private void Start()
    {
        reviewManager = new ReviewManager();
    }

    public void Rate()
    {
        if (reviewManager != null)
        {
            StartCoroutine(RequestReview());
        }
        else
        {
            Debug.LogError("ReviewManager is not initialized.");
            Hide();
        }
    }
    

    private IEnumerator RequestReview()
    {
        var requestFlowOperation = reviewManager.RequestReviewFlow();
        yield return requestFlowOperation;
        
        if (requestFlowOperation.Error == ReviewErrorCode.NoError)
        {
            var reviewInfo = requestFlowOperation.GetResult();
            var launchFlowOperation = reviewManager.LaunchReviewFlow(reviewInfo);
            yield return launchFlowOperation;
            
            if (launchFlowOperation.Error == ReviewErrorCode.NoError)
            {
                // Review flow launched successfully
                Debug.Log("Review flow launched successfully.");
                Hide();
            }
            else
            {
                // Handle error
                Debug.LogError("Failed to launch review flow: " + launchFlowOperation.Error);
                Hide();
            }
        }
        else
        {
            // Handle error
            Debug.LogError("Failed to request review flow: " + requestFlowOperation.Error);
            Hide();
        }
    }
    
    
}
