using System.Collections;
using System.Collections.Generic;
using System.Linq;
using POPBlocks.Scripts;
using POPBlocks.Scripts.Boosts;
using POPBlocks.Scripts.GameGUI.Popups;
using UnityEngine;

public class FailLevel : Popup
{
    public void Restart()
    {
        var boostButtons = FindObjectsOfType<BoostButton>().Where(i => i.selected);
        foreach (var boostButton in boostButtons)
        {
            boostButton.Count--;
            for (int i = 0; i < boostButton.parameters.countItems; i++)
            {
                GameManager.Instance.boostTypes.Add(boostButton.boostType);
            }
        }
        LevelManager.Instance.RestartLevel();
    }
}
