using System;
using UnityEngine;

namespace POPBlocks.MapScripts
{
    public class Levels : MonoBehaviour
    {
        public static event EventHandler<LevelReachedEventArgs> LevelSelected;
        public static event EventHandler<LevelReachedEventArgs> LevelReached;
        
        protected static void LevelSelected_(LevelsMap _instance, int number)
        {
            if (LevelSelected != null) LevelSelected(_instance, new LevelReachedEventArgs(number));
        }
        
        protected static void LevelReached_(LevelsMap _instance, int number)
        {
            if (LevelSelected != null) LevelReached(_instance, new LevelReachedEventArgs(number));
        }
        
        protected static void LevelCompleted_(LevelsMap _instance, int number)
        {
            if (LevelSelected != null) LevelReached(_instance, new LevelReachedEventArgs(number));
        }
        
    }
}