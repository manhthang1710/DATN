

using System;
using POPBlocks.Scripts.Scriptables;
using TMPro;
using UnityEngine;

namespace POPBlocks.Scripts.GameGUI
{
    [Serializable]
    public class ValueFromSettings : MonoBehaviour
    {
        public string settingsField;
        public string extraText;
        public void Start()
        {
            var settings = Resources.Load<GameSettings>("Settings/GameSettings");
            GetComponent<TextMeshProUGUI>().text = extraText + " " + settings.GetAttribute<int>(settingsField).ToString();
        }
    }
}