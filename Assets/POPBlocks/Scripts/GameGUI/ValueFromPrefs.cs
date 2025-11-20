

using TMPro;
using UnityEngine;

namespace POPBlocks.Scripts.GameGUI
{
    public class ValueFromPrefs : MonoBehaviour
    {
        public string playerPrefKey;
        public string extraText;
        public void Start()
        {
            GetComponent<TextMeshProUGUI>().text = extraText + "" + PlayerPrefs.GetInt(playerPrefKey, 1).ToString();
        }
    }
}