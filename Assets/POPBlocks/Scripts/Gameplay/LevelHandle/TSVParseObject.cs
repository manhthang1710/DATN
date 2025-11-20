

using System;

namespace POPBlocks.Scripts.Gameplay.LevelHandle
{
    public class TSVParseObject
    {
        public int id;
        public int score;
        public int stars;
        public int level;
        public int colors;
        public int moves;
        public bool fail;
        public int winChance;

        public void JsonLevelSettingsToInt(JsonLevelSettings levelSettings)
        {
            level = Int32.Parse(levelSettings.level);
            colors = Int32.Parse(levelSettings.colors);
            moves = Int32.Parse(levelSettings.moves);
        }
    }
}