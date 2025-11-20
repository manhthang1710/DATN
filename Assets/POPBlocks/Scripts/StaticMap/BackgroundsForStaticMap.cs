

using UnityEngine;
using UnityEngine.UI;

namespace POPBlocks.Scripts.MapScripts.StaticMap
{
    /// <summary>
    /// Background selector. Select different level background for every 20 levels
    /// </summary>
    public class BackgroundsForStaticMap : MonoBehaviour
    {
        public Sprite[] pictures;

        // Use this for initialization
        void OnEnable ()
        {
            if (LevelManager.Instance)
            {
                var backgroundSpriteNum = (int) (LevelManager.Instance.levelNum / 10f - 0.01f);
                if(pictures.Length > backgroundSpriteNum)
                    GetComponent<Image>().sprite = pictures[backgroundSpriteNum];
            } else if (GameManager.Instance)
            {
                var backgroundSpriteNum = (int) (PlayerData.Instance.CurrentLevel / 10f - 0.01f);
                if(pictures.Length > backgroundSpriteNum)
                    GetComponent<Image>().sprite = pictures[backgroundSpriteNum];
            }
        }
    }
}