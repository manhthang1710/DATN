using DG.Tweening;
using POPBlocks.Scripts.Scriptables;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingScreen : MonoBehaviour
{
    public Image loadingImage;

    void Start()
    {
        var gameSettings = Resources.Load<GameSettings>("Settings/GameSettings");
        var currentLevel = PlayerData.Instance.CurrentLevel;
        var firstLoaded = PlayerPrefs.GetInt("FirstLoaded", 0);
        if (firstLoaded == 1)
        {
            transform.GetComponent<CanvasGroup>().alpha = 1;
            gameObject.SetActive(false);
            return;
        }
        PlayerPrefs.SetInt("FirstLoaded", 1);
        DOVirtual.DelayedCall(1, () =>
        {
            if (currentLevel < gameSettings.afterLevel)
            {
                SceneManager.sceneLoaded -= (scene, mode) =>
                {
                    DoFade();
                };
                SceneManager.sceneLoaded += (scene, mode) =>
                {
                    DoFade();
                };
                SceneManager.LoadScene("game");
            }
            else
            {
                transform.GetComponent<CanvasGroup>().DOFade(0, 0.5f).OnComplete(() =>
                {
                    gameObject.SetActive(false);
                }).SetLink(gameObject);
            }
        });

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

    private void DoFade()
    {
        if(!this) return;
        var canvasGroup = transform.GetComponent<CanvasGroup>();
        if (canvasGroup)
        {
            canvasGroup.DOFade(0, 0.5f).OnComplete(() =>
            {
                gameObject.SetActive(false);
            }).SetLink(gameObject);
        }
    }
}
