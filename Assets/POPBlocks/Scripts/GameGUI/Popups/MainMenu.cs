
using TMPro;
using UnityEngine;

namespace POPBlocks.Scripts.GameGUI.Popups
{
    public class MainMenu : MonoBehaviour
    {
        [SerializeField] TextMeshProUGUI levelText;

        private void Start()
        {
            UpdateButtonText();
        }

        public void UpdateButtonText()
        {
            levelText.text = "Level " + PlayerData.Instance.CurrentLevel;
        }

        public void StartGame()
        {
            var isLifeAvailable = GameManager.Instance.CheckLife();
            if (isLifeAvailable)
            {
                PopupManager.Instance.play1.Show();
            }
        }
    }
}