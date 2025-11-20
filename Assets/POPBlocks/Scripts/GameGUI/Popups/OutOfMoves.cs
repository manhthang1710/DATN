

using POPBlocks.Scripts.Scriptables;
using UnityEngine;

namespace POPBlocks.Scripts.GameGUI.Popups
{
    public class OutOfMoves: Popup
    {
        public GUICounter coinsPriceGUI;
        private GameSettings gameSettings;

        private void Start()
        {
            gameSettings = Resources.Load<GameSettings>("Settings/GameSettings");
            coinsPriceGUI.SetValue(gameSettings.continuePrice);
        }

        public void BuyContinue()
        {
            if (GameManager.Instance.Purchasing(gameSettings.continuePrice))
            {
                Continue();
            }

        }

        private void Continue()
        {
            LevelManager.Instance.moves.IncrementValue(gameSettings.movesContinue);
            LevelManager.Instance.GameState = GameState.Playing;
            Hide();
        }

        public void CancelContinue()
        {
            
            OnHide += () =>LevelManager.Instance.GameState = GameState.GameOver;
            Hide();
        }
        
        public void OnRewarded()
        {
            Continue();
        }

        public override void BackButton()
        {
            CancelContinue();
            base.BackButton();
        }
    }
}