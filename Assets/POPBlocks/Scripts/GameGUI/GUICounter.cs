using POPBlocks.Scripts.Scriptables;
using TMPro;
using UnityEngine;

namespace POPBlocks.Scripts.GameGUI
{
    public class GUICounter : MonoBehaviour
    {
        private int value;
        [Header("enter a name to save the value in player prefs")]
        public string saveName;
        [Header("field name from GameSettings for default value")]
        public string defaultField;
        public TextMeshProUGUI guiObject;

        public delegate void ChangeValue(int i);

        public event ChangeValue OnChangeValue;
        private void Awake()
        {
            if (guiObject == null)
                guiObject = GetComponent<TextMeshProUGUI>();
            if (saveName != "")
            {
                if (saveName == GameConstant.PLAYER_COINS_PLAYER_PREFABS_KEY)
                {
                    value = PlayerData.Instance.Coins;
                } else if (saveName == GameConstant.PLAYER_LIFE_PLAYER_PREFABS_KEY)
                {
                    value = PlayerData.Instance.Life;
                }
                else
                {
                    value = PlayerPrefs.GetInt(saveName);
                }
                UpdateGUI();
            }
            if (PlayerPrefs.GetInt("SessionCounter") < 1 && defaultField != "")
            {
                RestoreDefault();
            }
        }

        public void RestoreDefault()
        {
            var settings = Resources.Load<GameSettings>("Settings/GameSettings");
            SetValue(settings.GetAttribute<int>(defaultField));
        }

        public void SetValue(int v)
        {
            value = v;
            if (value < 0) value = 0;
            if(saveName != "")
            {
                if (saveName == GameConstant.PLAYER_COINS_PLAYER_PREFABS_KEY)
                {
                    PlayerData.Instance.Coins = value;
                }
                else if (saveName == GameConstant.PLAYER_LIFE_PLAYER_PREFABS_KEY)
                {
                    PlayerData.Instance.Life = value;
                }
                else
                {
                    PlayerPrefs.SetInt(saveName, value);
                }
            }
            UpdateGUI();
        }

        public void DecrementValue(int v)
        {
            SetValue(value-v);
            UpdateGUI();
        }

        public void IncrementValue(int v)
        {
            SetValue(value+v);
            UpdateGUI();
        }

        void UpdateGUI()
        {
            OnChangeValue?.Invoke(value);
            if (guiObject != null) guiObject.text = value.ToString();
        }

        public int GetValue() => value;
  
    }
}