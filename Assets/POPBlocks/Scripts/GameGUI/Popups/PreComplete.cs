

using System.Collections;
using UnityEngine;

namespace POPBlocks.Scripts.GameGUI.Popups
{
    class PreComplete : Popup
    {
        public void OnFinished()
        {
            LevelManager.Instance.GameState = GameState.PreWinAnimation;
            Hide();
        }
    }
}