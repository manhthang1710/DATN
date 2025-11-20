using System;
using TMPro;
using UnityEngine;

namespace POPBlocks.Scripts.GameGUI
{
    public class GUICounterReceiver : MonoBehaviour
    {
        public string nameGUICounter;
        
        private GUICounter guiCounter;
        private void OnEnable()
        {
            UpdateValue();
        }

        public void UpdateValue()
        {
            guiCounter = ((GUICounter)FindObjectOfType(Type.GetType(nameGUICounter)));
            var guiObject = GetComponent<TextMeshProUGUI>();
            guiCounter.guiObject = guiObject;
            guiObject.text = guiCounter.GetValue().ToString();
            guiCounter.OnChangeValue += UpdateText;
        }

        private void UpdateText(int i)
        {
            var guiObject = GetComponent<TextMeshProUGUI>();
            guiObject.text = i.ToString();
        }

        private void OnDisable()
        {
            if (guiCounter != null)
            {
                guiCounter.OnChangeValue -= UpdateText;
            }
        }
    }
}