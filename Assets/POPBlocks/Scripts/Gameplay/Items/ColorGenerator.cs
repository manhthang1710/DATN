

using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace POPBlocks.Scripts
{
    /// <summary>
    /// Color generator, checks available colors
    /// </summary>
    public static class ColorGenerator
    {
        public static int GenColor(int maxColors, int[] exceptColors, bool onlyNONEType = false)
        {
            List<int> remainColors = new List<int>();

            int randColor = 0;
            do
            {
                randColor = Random.Range(0, maxColors);
            
            } while (exceptColors.Contains(randColor) && exceptColors.Count() < maxColors-1 );
            if (remainColors.Count > 0)
                randColor = remainColors[Random.Range(0, remainColors.Count)];
            if (exceptColors.Contains( randColor))
                randColor = (int) Mathf.Repeat( randColor++, maxColors);
            return randColor;
        }
    }
}