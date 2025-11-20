

using UnityEngine;

namespace POPBlocks.Scripts
{
    public class DebugSettings : ScriptableObject
    {
        [Range(0, 100)] public float TimeScaleUI = 1;
        [Range(0, 100)] public float TimeScaleItems = 1;
        [Header("Auto test AI")] public bool AI;
        [Space(10)]
        
        [Header("Editor shortcuts")] public bool enableShortcuts = true;
        [Tooltip("press to win")] public KeyCode Win;
        [Tooltip("set moves to 1")] public KeyCode Lose;
        [Tooltip("restart the level")] public KeyCode Restart;
        [Tooltip("android's back button")] public KeyCode Back;
        [Tooltip("regenerate items")] public KeyCode Regen;
        [Tooltip("set moves to 1")] public KeyCode lastMove;
        
    }
}