

using POPBlocks.Scripts.Utils;
using TMPro;
using UnityEngine;

namespace POPBlocks.Scripts.LevelHandle
{
    public class LevelGridObject : MonoBehaviour
    {
        public int num;
        public GameObject lockObj;
        public TextMeshProUGUI[] textMeshProUguis;
        public GameObject[] stars;
        public LevelGridManager levelGridManager;

        private void Start()
        {
            textMeshProUguis.ForEachY(i => i.text = num.ToString());
            for (int i = 0; i < 3; i++)
            {
                stars[i].SetActive(false);
            }

            // var starsAmount = GameManager.Instance._mapProgressManager.LoadLevelStarsCount(num);
            // for (int i = 0; i < starsAmount; i++)
            // {
            //     stars[i].SetActive(true);
            // }      
        }
        
        public void Lock()
        {
            lockObj.SetActive(true);
        }

        public void Unlock()
        {
            lockObj.SetActive(false);
        }

        public void OpenLevel()
        {
            levelGridManager.OpenLevel(num);
        }
    }
}