using UnityEngine;

namespace POPBlocks.MapScripts
{
    public class PlayerPrefsMapProgressManager
    {
        private int currentLevel;
        private int tempsaveCounter;

        public int CurrentLevel
        {
            get
            {
                if (currentLevel == 0) currentLevel = GetLastLevel();
                return currentLevel;
            }
            set
            {
                currentLevel = value;
            }
        }

        public int GetLastLevel()
        {
            return 1;
        }
    }
}