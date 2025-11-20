

using TMPro;
using UnityEngine;

namespace POPBlocks.Scripts
{
    public class LevelCounter : MonoBehaviour
    {
        public string extraText;

        private void Start()
        {
            GetComponent<TextMeshProUGUI>().text = extraText + (LevelManager.Instance == null ? PlayerData.Instance.CurrentLevel : LevelManager.Instance.levelNum);

        }
    }
}