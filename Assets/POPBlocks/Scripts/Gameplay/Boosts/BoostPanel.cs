

using System.Linq;
using POPBlocks.Scripts.Utils;
using UnityEngine;

namespace POPBlocks.Scripts.Boosts
{
    public class BoostPanel : MonoBehaviour
    {
        public BoostButton[] buttons;

        public void Selected()
        {
            buttons.Where(i=>!i.selected).ForEachY(i => i.Lock());
        }
        
        public void UnSelected()
        {
            buttons.ForEachY(i => i.Unlock());
        }
    }
}